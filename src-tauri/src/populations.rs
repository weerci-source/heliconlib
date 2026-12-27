use crate::{library::database, model::*, Catalog};
use quick_xml::escape::escape;
use rusqlite::OptionalExtension;
use std::collections::{BTreeMap, HashSet};
use tauri::{AppHandle, State};

pub fn load(app: &AppHandle) -> Result<Vec<Population>> {
    let saved: Option<String> = database(app)?
        .query_row(
            "SELECT value FROM preferences WHERE key='catalog'",
            [],
            |row| row.get(0),
        )
        .optional()
        .map_err(|e| e.to_string())?;
    match saved {
        Some(json) => serde_json::from_str(&json).map_err(|e| e.to_string()),
        None => catalog(),
    }
}

fn validate(pop: &Population) -> Result<()> {
    if pop.name.trim().is_empty() || pop.loci.is_empty() {
        return Err("Укажите название популяции и хотя бы один локус".into());
    }
    let mut names = HashSet::new();
    for m in &pop.loci {
        for name in std::iter::once(&m.name).chain(m.aliases.iter()) {
            if name.trim().is_empty() || !names.insert(name.trim().to_lowercase()) {
                return Err(format!("Пустое или повторное название локуса: {name}"));
            }
        }
        let valid = |p: f64| (0.0..=1.0).contains(&p);
        if !valid(m.minimum)
            || !valid(m.mutation)
            || m.alleles
                .iter()
                .any(|(name, f)| name.trim().is_empty() || !valid(f.value))
        {
            return Err(format!("Проверьте аллели и частоты локуса {}", m.name));
        }
    }
    Ok(())
}

#[tauri::command]
pub fn save_catalog(
    app: AppHandle,
    session: State<crate::access::Session>,
    data: State<Catalog>,
    populations: Vec<Population>,
) -> Result<()> {
    validate_catalog(&populations)?;
    let json = serde_json::to_string(&populations).map_err(|e| e.to_string())?;
    let mut lock = data.write().map_err(|e| e.to_string())?;
    let db = database(&app)?;
    session.require(&db, crate::access::Role::Moderator)?;
    db.execute(
        "INSERT OR REPLACE INTO preferences VALUES ('catalog',?)",
        [json],
    )
    .map_err(|e| e.to_string())?;
    *lock = populations;
    Ok(())
}

pub fn validate_catalog(populations: &[Population]) -> Result<()> {
    if populations.is_empty() {
        return Err("Сохраните хотя бы одну популяцию".into());
    }
    let mut ids = HashSet::new();
    let mut names = HashSet::new();
    for p in populations {
        validate(p)?;
        if !ids.insert(p.id) || !names.insert(p.name.trim().to_lowercase()) {
            return Err("Популяция уже существует".into());
        }
    }
    Ok(())
}

#[tauri::command]
pub fn read_population(text: String) -> Result<Population> {
    let doc = roxmltree::Document::parse(&text).map_err(|e| e.to_string())?;
    let root = doc.root_element();
    if !root.has_tag_name("PopulationStore") {
        return Err("Ожидался файл популяции .ppl".into());
    }
    fn field<'a>(node: roxmltree::Node<'a, '_>, name: &str) -> &'a str {
        node.children()
            .find(|n| n.has_tag_name(name))
            .and_then(|n| n.text())
            .unwrap_or_default()
            .trim()
    }
    let mut pop = Population {
        id: 0,
        name: field(root, "Name").into(),
        loci: vec![],
    };
    for l in root.descendants().filter(|n| n.has_tag_name("Locus")) {
        let mut alleles = BTreeMap::new();
        for a in l.descendants().filter(|n| n.has_tag_name("Allele")) {
            let value = field(a, "Freq")
                .parse()
                .map_err(|_| "Неверная частота аллеля")?;
            let id = field(a, "Id").parse().unwrap_or(alleles.len() as i32 + 1);
            if alleles
                .insert(field(a, "Name").into(), Frequency { id, value })
                .is_some()
            {
                return Err("Повторный аллель".into());
            }
        }
        pop.loci.push(Marker {
            name: field(l, "Name").into(),
            id: field(l, "Id").parse().unwrap_or(pop.loci.len() as i32 + 1),
            order: pop.loci.len() as i32 + 1,
            enabled: matches!(field(l, "AllowCalc"), "true" | "1"),
            minimum: field(l, "MinFreq")
                .parse()
                .map_err(|_| "Неверная минимальная частота")?,
            mutation: field(l, "Mutant").parse().unwrap_or(0.),
            alleles,
            aliases: l
                .children()
                .filter(|n| n.has_tag_name("Alias"))
                .filter_map(|n| n.text().map(String::from))
                .collect(),
        });
    }
    validate(&pop)?;
    Ok(pop)
}

#[tauri::command]
pub fn write_population(pop: Population) -> Result<String> {
    validate(&pop)?;
    let mut xml = format!(
        "<PopulationStore><Name>{}</Name><Locuses>",
        escape(&pop.name)
    );
    for m in pop.loci {
        xml.push_str(&format!("<Locus><Id>{}</Id><Name>{}</Name><Ord>{}</Ord><AllowCalc>{}</AllowCalc><MinFreq>{}</MinFreq><Mutant>{}</Mutant><Allelies>",m.id,escape(&m.name),m.order,m.enabled,m.minimum,m.mutation));
        for (name, f) in m.alleles {
            xml.push_str(&format!(
                "<Allele><Id>{}</Id><Name>{}</Name><Freq>{}</Freq><LocusId>{}</LocusId></Allele>",
                f.id,
                escape(&name),
                f.value,
                m.id
            ));
        }
        xml.push_str("</Allelies>");
        for name in m.aliases {
            xml.push_str(&format!("<Alias>{}</Alias>", escape(&name)))
        }
        xml.push_str("</Locus>");
    }
    xml.push_str("</Locuses></PopulationStore>");
    Ok(xml)
}

#[test]
fn population_roundtrip() {
    let mut pop = catalog().unwrap().remove(0);
    pop.loci[0].aliases.push("Example".into());
    let restored = read_population(write_population(pop.clone()).unwrap()).unwrap();
    assert_eq!(restored.loci.len(), pop.loci.len());
    assert_eq!(restored.marker("Example").unwrap().name, pop.loci[0].name);
    assert_eq!(restored.loci[0].alleles.len(), pop.loci[0].alleles.len());
}
