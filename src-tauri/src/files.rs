use crate::model::*;
use quick_xml::{
    events::{BytesText, Event},
    Writer,
};
use roxmltree::Node;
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
            for value in values {
                if !existing.alleles.contains(&value) {
                    existing.alleles.push(value)
                }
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
