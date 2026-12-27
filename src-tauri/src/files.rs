use crate::model::*;
use quick_xml::{
    events::{BytesText, Event},
    Writer,
};
use roxmltree::Node;
use serde::Serialize;
use std::collections::BTreeMap;
use uuid::Uuid;

fn child<'a, 'b>(node: Node<'a, 'b>, name: &str) -> Option<Node<'a, 'b>> {
    node.children().find(|n| n.has_tag_name(name))
}

fn field(node: Node, name: &str) -> String {
    child(node, name)
        .and_then(|n| n.text())
        .unwrap_or_default()
        .trim()
        .to_owned()
}

fn parse_xml(text: &str) -> Result<Vec<Profile>> {
    let doc = roxmltree::Document::parse(text).map_err(|e| e.to_string())?;
    let root = doc.root_element();
    let list = child(root, "Profiles")
        .filter(|_| root.has_tag_name("ProfileStore"))
        .ok_or("Ожидался файл проекта Lite.GL (.mgc)")?;
    let mut profiles = Vec::new();
    for p in list.children().filter(|n| n.has_tag_name("Profile")) {
        let mut loci = Vec::new();
        for l in child(p, "Locuses")
            .into_iter()
            .flat_map(|n| n.children())
            .filter(|n| n.has_tag_name("Locus"))
        {
            let alleles = child(l, "Allelies")
                .into_iter()
                .flat_map(|n| n.children())
                .filter(|n| n.has_tag_name("Allele"))
                .map(|a| field(a, "Name"))
                .collect();
            loci.push(Locus {
                name: field(l, "Name"),
                alleles,
                run: field(l, "Run"),
                panel: field(l, "Panel"),
            });
        }
        let mut id = field(p, "Id");
        if id.is_empty() {
            id = Uuid::new_v4().to_string()
        }
        profiles.push(Profile {
            id,
            name: field(p, "Name"),
            kind: field(p, "TypeId").parse().unwrap_or(0),
            loci,
        });
    }
    Ok(profiles)
}

fn columns(line: &str, separator: char) -> Result<Vec<String>> {
    let mut result = Vec::new();
    let mut value = String::new();
    let mut quoted = false;
    let mut chars = line.chars().peekable();
    while let Some(c) = chars.next() {
        if c == '"' {
            if quoted && chars.peek() == Some(&'"') {
                chars.next();
                value.push('"')
            } else {
                quoted = !quoted
            }
        } else if c == separator && !quoted {
            result.push(value.trim().to_owned());
            value.clear();
        } else {
            value.push(c)
        }
    }
    if quoted {
        return Err("Незакрытые кавычки в строке".into());
    }
    result.push(value.trim().to_owned());
    Ok(result)
}

fn parse_table(text: &str) -> Result<Vec<Profile>> {
    let mut lines = text.lines().filter(|s| !s.trim().is_empty());
    let mut panel = "";
    let first = lines
        .find(|line| {
            if let Some((_, name)) = line.split_once("Panel: ") {
                panel = name.trim();
            }
            line.contains("Sample Name") && line.contains("Marker")
        })
        .ok_or("Нет заголовка Sample Name / Marker")?;
    let sep = if first.contains('\t') {
        '\t'
    } else if first.contains(';') {
        ';'
    } else {
        ','
    };
    let header = columns(first, sep)?;
    let index = |name: &str| header.iter().position(|v| v.eq_ignore_ascii_case(name));
    let sample = index("Sample Name").ok_or("Нет столбца Sample Name")?;
    let marker = index("Marker").ok_or("Нет столбца Marker")?;
    let alleles: Vec<_> = header
        .iter()
        .enumerate()
        .filter(|(_, name)| {
            let name = name.to_lowercase();
            name.strip_prefix("allele ")
                .or_else(|| name.strip_prefix("allele#"))
                .is_some_and(|s| s.parse::<u32>().is_ok())
        })
        .map(|(i, _)| i)
        .collect();
    if alleles.is_empty() {
        return Err("Нет столбцов Allele 1, Allele 2 …".into());
    }
    let mut profiles: Vec<Profile> = Vec::new();
    for line in lines {
        let row = columns(line, sep)?;
        let get = |idx: usize| row.get(idx).cloned().unwrap_or_default();
        let name = get(sample);
        let locus = get(marker);
        if name.is_empty() || locus.is_empty() {
            continue;
        }
        let mut values: Vec<String> = alleles
            .iter()
            .map(|&i| get(i))
            .filter(|a| !a.is_empty())
            .collect();
        let mut seen = std::collections::HashSet::new();
        values.retain(|a| seen.insert(a.clone()));
        if values.is_empty() {
            continue;
        }
        let position = profiles
            .iter()
            .position(|p| p.name == name)
            .unwrap_or_else(|| {
                profiles.push(Profile {
                    id: Uuid::new_v4().to_string(),
                    name,
                    kind: 0,
                    loci: vec![],
                });
                profiles.len() - 1
            });
        let profile = &mut profiles[position];
        if let Some(existing) = profile
            .loci
            .iter_mut()
            .find(|l| l.name.eq_ignore_ascii_case(&locus))
        {
            if !same_genotype(&existing.alleles, &values) {
                return Err(format!(
                    "{} / {locus}: разные генотипы в одном файле. Разделите измерения по файлам.",
                    profile.name
                ));
            }
        } else {
            profile.loci.push(Locus {
                name: locus,
                alleles: values,
                run: index("Run Name").map(get).unwrap_or_default(),
                panel: index("Panel").map(get).unwrap_or_else(|| panel.to_string()),
            });
        }
    }
    Ok(profiles)
}

fn same_genotype(first: &[String], second: &[String]) -> bool {
    first.len() == second.len() && first.iter().all(|a| second.contains(a))
}

#[derive(Serialize)]
pub struct LocusPreview {
    name: String,
    existing: Option<Locus>,
    choices: Vec<Locus>,
}

pub fn preview_loci(
    pop: &Population,
    current: &[Locus],
    sources: &[Profile],
) -> Result<Vec<LocusPreview>> {
    let canonical = |name: &str| {
        pop.marker(name)
            .map_or_else(|| name.to_owned(), |m| m.name.clone())
    };
    let mut filled = BTreeMap::new();
    for locus in current.iter().filter(|l| !l.alleles.is_empty()) {
        let name = canonical(&locus.name);
        if filled.insert(name.to_lowercase(), locus).is_some() {
            return Err(format!("В профиле повторяется локус {name}"));
        }
    }
    let mut groups = BTreeMap::new();
    for profile in sources {
        profile.validate()?;
        for locus in profile.loci.iter().filter(|l| !l.alleles.is_empty()) {
            let name = canonical(&locus.name);
            let key = name.to_lowercase();
            let group = groups.entry(key.clone()).or_insert_with(|| LocusPreview {
                name: name.clone(),
                existing: filled.get(&key).map(|l| (*l).clone()),
                choices: Vec::new(),
            });
            if !group
                .choices
                .iter()
                .any(|other| same_genotype(&other.alleles, &locus.alleles))
            {
                group.choices.push(Locus {
                    name,
                    ..locus.clone()
                });
            }
        }
    }
    if groups.is_empty() {
        return Err("В выбранных профилях нет заполненных локусов".into());
    }
    Ok(groups.into_values().collect())
}

#[tauri::command]
pub fn parse_profiles(bytes: Vec<u8>) -> Result<Vec<Profile>> {
    let text = if bytes.starts_with(&[0xff, 0xfe]) {
        encoding_rs::UTF_16LE.decode(&bytes).0
    } else if bytes.starts_with(&[0xfe, 0xff]) {
        encoding_rs::UTF_16BE.decode(&bytes).0
    } else {
        match std::str::from_utf8(&bytes) {
            Ok(v) => std::borrow::Cow::Borrowed(v),
            Err(_) => encoding_rs::WINDOWS_1251.decode(&bytes).0,
        }
    };
    let text = text.trim_start_matches('\u{feff}').trim_start();
    let profiles = if text.starts_with('<') {
        parse_xml(text)?
    } else {
        parse_table(text)?
    };
    if profiles.is_empty() {
        return Err("В файле нет профилей".into());
    }
    for p in &profiles {
        p.validate()?
    }
    Ok(profiles)
}

pub fn project_xml(profiles: &[Profile], population: &Population, name: &str) -> Result<String> {
    let mut xml = Writer::new_with_indent(Vec::new(), b' ', 2);
    macro_rules! field {
        ($tag:expr,$value:expr) => {
            xml.create_element($tag)
                .write_text_content(BytesText::new(&$value.to_string()))
                .map_err(|e| e.to_string())?;
        };
    }
    macro_rules! tag {
        ($tag:expr,$open:expr) => {
            xml.write_event(if $open {
                Event::Start(quick_xml::events::BytesStart::new($tag))
            } else {
                Event::End(quick_xml::events::BytesEnd::new($tag))
            })
            .map_err(|e| e.to_string())?;
        };
    }
    tag!("ProfileStore", true);
    field!("Name", name);
    tag!("Profiles", true);
    for p in profiles {
        p.validate()?;
        tag!("Profile", true);
        field!("Id", p.id);
        field!("Name", p.name);
        field!("TypeId", p.kind);
        tag!("Locuses", true);
        for l in &p.loci {
            let marker = population.marker(&l.name);
            let id = marker.map_or(0, |m| m.id);
            tag!("Locus", true);
            field!("Id", id);
            field!("Name", marker.map_or(l.name.as_str(), |m| m.name.as_str()));
            field!("Ord", marker.map_or(0, |m| m.order));
            field!("AllowCalc", marker.is_some_and(|m| m.enabled));
            field!("MinFreq", marker.map_or(0., |m| m.minimum));
            tag!("Allelies", true);
            for a in &l.alleles {
                let f = marker.and_then(|m| m.alleles.get(a));
                tag!("Allele", true);
                field!("Id", f.map_or(0, |f| f.id));
                field!("Name", a);
                field!("Freq", f.map_or(0., |f| f.value));
                field!("LocusId", id);
                field!("Ord", a.parse::<f64>().unwrap_or_default());
                field!("Unknown", f.is_none());
                tag!("Allele", false);
            }
            tag!("Allelies", false);
            field!("Run", l.run);
            field!("Panel", l.panel);
            tag!("Locus", false);
        }
        tag!("Locuses", false);
        tag!("Profile", false);
    }
    tag!("Profiles", false);
    tag!("ProfileStore", false);
    String::from_utf8(xml.into_inner()).map_err(|e| e.to_string())
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn preview_multiple_panels() {
        let mut pop = catalog().unwrap().remove(0);
        let sources = [
            include_bytes!("../../doc/Для калькулятора/Несколько наборов для одних и тех же следов/GF Genotypes Table.txt").as_slice(),
            include_bytes!("../../doc/Для калькулятора/Несколько наборов для одних и тех же следов/HD Genotypes Table.txt").as_slice(),
            include_bytes!("../../doc/Для калькулятора/Несколько наборов для одних и тех же следов/CS7 Genotypes Table.txt").as_slice(),
        ].map(|bytes| parse_profiles(bytes.to_vec()).unwrap().into_iter()
            .find(|p| p.name == "Pos_K").unwrap());
        let preview = preview_loci(&pop, &[], &sources).unwrap();
        assert_eq!(preview.len(), 41);
        let conflicts = preview
            .iter()
            .filter(|row| row.choices.len() > 1)
            .map(|row| row.name.as_str())
            .collect::<Vec<_>>();
        assert_eq!(conflicts, ["D12S391", "D18S51", "SE33"]);
        let marker = pop.loci.iter_mut().find(|m| m.name == "D12S391").unwrap();
        marker.aliases.push("Alias".into());
        let mut existing = preview
            .iter()
            .find(|row| row.name == "D12S391")
            .unwrap()
            .choices[1]
            .clone();
        existing.name = "Alias".into();
        let preview = preview_loci(&pop, std::slice::from_ref(&existing), &sources).unwrap();
        let row = preview.iter().find(|row| row.name == "D12S391").unwrap();
        assert_eq!(row.existing.as_ref(), Some(&existing));
        let mut merged = sources[0].clone();
        merged.loci = preview
            .into_iter()
            .map(|row| row.existing.unwrap_or_else(|| row.choices[0].clone()))
            .collect();
        let xml = project_xml(&[merged.clone()], &pop, "Проверка").unwrap();
        let loaded = parse_profiles(xml.into_bytes()).unwrap().remove(0);
        let saved = loaded.locus("D12S391").unwrap();
        assert_eq!(saved.alleles, existing.alleles);
        assert_eq!(saved.panel, existing.panel);
        assert_eq!(saved.run, existing.run);
        assert_eq!(loaded.loci.len(), 41);
        assert!(loaded
            .loci
            .iter()
            .all(|l| !l.panel.is_empty() && !l.run.is_empty()));
    }

    #[test]
    fn marker_reports_and_repeated_samples() {
        let files = [
            (
                include_bytes!("../../doc/gmaker/Пробеги из GeneMarker HID/Fusion_04.05.txt")
                    .as_slice(),
                26,
                624,
            ),
            (
                include_bytes!("../../doc/gmaker/Пробеги из GeneMarker HID/Fusion_21.05.txt")
                    .as_slice(),
                11,
                264,
            ),
            (
                include_bytes!(
                    "../../doc/gmaker/Пробеги из GeneMarker HID/412-CS7_AlleleReport.txt"
                )
                .as_slice(),
                2,
                14,
            ),
        ];
        let csv = [
            include_bytes!("../../doc/gmaker/Пробеги из GeneMarker HID/Fusion_04.05.csv")
                .as_slice(),
            include_bytes!("../../doc/gmaker/Пробеги из GeneMarker HID/Fusion_21.05.csv")
                .as_slice(),
            include_bytes!("../../doc/gmaker/Пробеги из GeneMarker HID/412-CS7_AlleleReport.csv")
                .as_slice(),
        ];
        for ((txt, count, loci), csv) in files.into_iter().zip(csv) {
            let a = parse_profiles(txt.to_vec()).unwrap();
            let b = parse_profiles(csv.to_vec()).unwrap();
            assert_eq!(a.len(), count);
            assert_eq!(b.len(), count);
            assert_eq!(a.iter().map(|p| p.loci.len()).sum::<usize>(), loci);
            for (p, q) in a.iter().zip(b) {
                assert_eq!(p.name, q.name);
                assert_eq!(p.loci, q.loci);
                assert!(p.loci.iter().all(|l| !l.panel.is_empty()));
            }
        }
        let repeated = parse_profiles(
            include_bytes!("../../doc/Для калькулятора/GE-329 Genotypes Table.txt").to_vec(),
        )
        .unwrap();
        assert_eq!(repeated.len(), 32);
        assert_eq!(repeated.iter().map(|p| p.loci.len()).sum::<usize>(), 856);
    }

    #[test]
    fn repeated_markers_do_not_create_mixtures() {
        let table =
            "Sample Name\tMarker\tAllele 1\tAllele 2\nA\tD12S391\t18\t19\nA\tD12S391\t19\t18\n";
        assert_eq!(parse_table(table).unwrap()[0].loci.len(), 1);
        let conflict = format!("{table}A\tD12S391\t18\t24\n");
        assert!(parse_table(&conflict).is_err());
    }
}
