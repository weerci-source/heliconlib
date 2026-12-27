use crate::{model::*, Catalog};
use quick_xml::escape::escape;
use std::{
    collections::HashMap,
    io::{Cursor, Read, Write},
};
use tauri::State;
use zip::{write::SimpleFileOptions, ZipArchive, ZipWriter};

fn fill_sheet(sheet: &str, mut values: HashMap<String, String>) -> Result<String> {
    let doc = roxmltree::Document::parse(sheet).map_err(|e| e.to_string())?;
    let mut output = String::new();
    let mut pos = 0;
    for cell in doc.descendants().filter(|n| n.has_tag_name("c")) {
        let Some(address) = cell.attribute("r") else {
            continue;
        };
        let Some(value) = values.remove(address) else {
            continue;
        };
        let range = cell.range();
        output.push_str(&sheet[pos..range.start]);
        output.push_str(&format!(
            r#"<c r="{address}" s="{}" t="inlineStr"><is><t xml:space="preserve">{}</t></is></c>"#,
            cell.attribute("s").unwrap_or("0"),
            escape(&value)
        ));
        pos = range.end;
    }
    if !values.is_empty() {
        return Err("В шаблоне отсутствуют ячейки для профиля".into());
    }
    output.push_str(&sheet[pos..]);
    Ok(output)
}

fn card(profile: &Profile, pop: &Population, kind: &str) -> Result<Vec<u8>> {
    profile.validate()?;
    let template: &[u8] = match kind {
        "ИКЛ" => include_bytes!("../../report/IKL.xlsm"),
        "ДНК" => include_bytes!("../../report/DNA.xlsm"),
        "ИК2" => include_bytes!("../../report/IK2.xlsm"),
        _ => return Err("Неизвестный тип карточки".into()),
    };
    let db = source_database()?;
    let range = |key: &str| -> Result<Vec<String>> {
        let name = format!("RANGE_{key}{}", if kind == "ИК2" { "_IK2" } else { "" });
        let cells: String = db
            .query_row("SELECT txtblob FROM setting WHERE name=?", [name], |r| {
                r.get(0)
            })
            .map_err(|e| e.to_string())?;
        Ok(cells.split(',').map(|s| s.to_uppercase()).collect())
    };
    let names = range("PROFLE")?;
    let panels = range("LOCUSES")?;
    let alleles = range("ALLELE")?;
    let slots = if kind == "ИК2" { 6 } else { 2 };
    let mut loci = profile.loci.iter().collect::<Vec<_>>();
    loci.sort_by_key(|l| pop.marker(&l.name).map_or(i32::MAX, |m| m.order));
    if loci.len() > names.len() || loci.len() > panels.len() || slots * loci.len() > alleles.len() {
        return Err("В шаблоне недостаточно места для всех локусов".into());
    }
    let mut values = HashMap::new();
    for (i, l) in loci.iter().enumerate() {
        if l.alleles.len() > slots {
            return Err(format!(
                "{}: в карточке {kind} доступно до {slots} аллелей на локус",
                l.name
            ));
        }
        values.insert(names[i].clone(), l.name.clone());
        values.insert(panels[i].clone(), l.panel.clone());
        let mut genotype = l.alleles.clone();
        genotype.sort_by(|a, b| {
            a.parse::<f64>()
                .unwrap_or_default()
                .total_cmp(&b.parse::<f64>().unwrap_or_default())
        });
        if slots == 2 && genotype.len() == 1 {
            genotype.push(genotype[0].clone())
        }
        for j in 0..slots {
            values.insert(
                alleles[i * slots + j].clone(),
                genotype.get(j).cloned().unwrap_or_default(),
            );
        }
    }
    let mut source = ZipArchive::new(Cursor::new(template)).map_err(|e| e.to_string())?;
    let mut output = ZipWriter::new(Cursor::new(Vec::new()));
    for i in 0..source.len() {
        let mut part = source.by_index(i).map_err(|e| e.to_string())?;
        if part.name() == "xl/worksheets/sheet1.xml" {
            let mut xml = String::new();
            part.read_to_string(&mut xml).map_err(|e| e.to_string())?;
            output
                .start_file(part.name(), SimpleFileOptions::default())
                .map_err(|e| e.to_string())?;
            output
                .write_all(fill_sheet(&xml, values.clone())?.as_bytes())
                .map_err(|e| e.to_string())?;
        } else {
            output.raw_copy_file(part).map_err(|e| e.to_string())?;
        }
    }
    Ok(output.finish().map_err(|e| e.to_string())?.into_inner())
}

#[tauri::command]
pub fn export_cards(
    data: State<Catalog>,
    pop: i32,
    profiles: Vec<Profile>,
    kind: String,
) -> Result<Vec<u8>> {
    let catalog = data.read().map_err(|e| e.to_string())?;
    let population = crate::population(&catalog, pop)?;
    let mut output = ZipWriter::new(Cursor::new(Vec::new()));
    for (i, p) in profiles.iter().enumerate() {
        let name = p
            .name
            .replace(['/', '\\', ':', '*', '?', '"', '<', '>', '|'], "_");
        output
            .start_file(
                format!("{}-{kind}-{name}.xlsm", i + 1),
                SimpleFileOptions::default(),
            )
            .map_err(|e| e.to_string())?;
        output
            .write_all(&card(p, population, &kind)?)
            .map_err(|e| e.to_string())?;
    }
    Ok(output.finish().map_err(|e| e.to_string())?.into_inner())
}

#[test]
fn original_templates() {
    let pop = catalog().unwrap().remove(0);
    let p = crate::files::parse_profiles(
        include_bytes!("../tests/fixtures/Relative/1-2-3_детей_и_1_предполагаемый_родитель.mgc")
            .to_vec(),
    )
    .unwrap()
    .remove(0);
    for kind in ["ИКЛ", "ДНК", "ИК2"] {
        let bytes = card(&p, &pop, kind).unwrap();
        let mut archive = ZipArchive::new(Cursor::new(bytes)).unwrap();
        let mut xml = String::new();
        archive
            .by_name("xl/worksheets/sheet1.xml")
            .unwrap()
            .read_to_string(&mut xml)
            .unwrap();
        let doc = roxmltree::Document::parse(&xml).unwrap();
        let cell = |address: &str| {
            doc.descendants()
                .find(|n| n.attribute("r") == Some(address))
                .unwrap()
                .descendants()
                .find_map(|n| n.text())
                .unwrap()
        };
        if kind == "ИК2" {
            assert_eq!(cell("B31"), "CSF1PO");
            assert_eq!(cell("A33"), "8")
        } else {
            assert_eq!(cell("B25"), "CSF1PO");
            assert_eq!(cell("A27"), "8");
            assert_eq!(cell("C27"), "8")
        }
    }
}
