use crate::{
    access::{Role, Session},
    library::database,
    model::*,
};
use quick_xml::escape::escape;
use rusqlite::{Connection, OptionalExtension};
use std::io::{Cursor, Read, Write};
use tauri::{AppHandle, State};
use zip::{write::SimpleFileOptions, ZipArchive, ZipWriter};

const WORD_NAMESPACE: &str = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
const WORD_DOCUMENT: &str = "word/document.xml";
const MAX_TEMPLATE: usize = 10 * 1024 * 1024;

fn xml(value: &str) -> String {
    escape(value)
        .chars()
        .filter(|c| !c.is_control() || matches!(c, '\n' | '\t' | '\r'))
        .collect()
}

fn worksheet(rows: &[Vec<String>]) -> String {
    let mut body = String::new();
    for (i, row) in rows.iter().enumerate() {
        body.push_str(&format!("<row r=\"{}\">", i + 1));
        for value in row {
            body.push_str(&format!(
                r#"<c t="inlineStr"><is><t xml:space="preserve">{}</t></is></c>"#,
                xml(value)
            ));
        }
        body.push_str("</row>");
    }
    format!(
        r#"<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><cols><col min="1" max="256" width="25" customWidth="1"/></cols><sheetData>{body}</sheetData></worksheet>"#
    )
}

fn table(rows: &[Vec<String>]) -> String {
    let mut body = String::new();
    let columns = rows.iter().map(Vec::len).max().unwrap_or(1);
    for (i, row) in rows.iter().enumerate() {
        body.push_str("<w:tr>");
        for value in row {
            let style = if i == 0 { "<w:b/>" } else { "" };
            let span = if row.len() == 1 { columns } else { 1 };
            body.push_str(&format!(r#"<w:tc><w:tcPr><w:gridSpan w:val="{span}"/></w:tcPr><w:p><w:r><w:rPr>{style}<w:sz w:val="18"/></w:rPr><w:t xml:space="preserve">{}</w:t></w:r></w:p></w:tc>"#,xml(value)));
        }
        body.push_str("</w:tr>");
    }
    format!(
        r#"<w:tbl xmlns:w="{WORD_NAMESPACE}"><w:tblPr><w:tblW w:w="5000" w:type="pct"/><w:tblBorders><w:insideH w:val="single" w:sz="4" w:color="B0C7CA"/><w:insideV w:val="single" w:sz="4" w:color="B0C7CA"/></w:tblBorders></w:tblPr>{body}</w:tbl>"#
    )
}

fn document(rows: &[Vec<String>]) -> String {
    format!(
        r#"<w:document xmlns:w="{WORD_NAMESPACE}"><w:body>{}<w:sectPr><w:pgSz w:w="16838" w:h="11906" w:orient="landscape"/><w:pgMar w:top="720" w:right="720" w:bottom="720" w:left="720"/></w:sectPr></w:body></w:document>"#,
        table(rows)
    )
}

fn read_part(archive: &mut ZipArchive<Cursor<&[u8]>>, path: &str) -> Result<String> {
    let part = archive.by_name(path).map_err(|e| e.to_string())?;
    let mut text = String::new();
    part.take(MAX_TEMPLATE as u64 + 1)
        .read_to_string(&mut text)
        .map_err(|e| e.to_string())?;
    if text.len() > MAX_TEMPLATE {
        return Err("Слишком большой XML в шаблоне Word".into());
    }
    Ok(text)
}

fn marker_range(xml: &str) -> Result<std::ops::Range<usize>> {
    let doc = roxmltree::Document::parse(xml).map_err(|e| e.to_string())?;
    let body = doc
        .root_element()
        .children()
        .find(|n| n.has_tag_name((WORD_NAMESPACE, "body")))
        .ok_or("В шаблоне отсутствует текст документа")?;
    let mut markers = body.children().filter(|n| {
        if !n.has_tag_name((WORD_NAMESPACE, "p")) {
            return false;
        }
        // Word may split the marker across several runs.
        let text: String = n
            .descendants()
            .filter(|t| t.has_tag_name((WORD_NAMESPACE, "t")))
            .filter_map(|t| t.text())
            .collect();
        text.trim() == "{{TABLE}}"
            && !n.descendants().any(|t| {
                matches!(
                    t.tag_name().name(),
                    "sectPr" | "drawing" | "object" | "br" | "fldChar"
                )
            })
    });
    let marker = markers
        .next()
        .ok_or("Поместите {{TABLE}} в отдельный абзац основного текста документа")?;
    if markers.next().is_some() {
        return Err("В шаблоне должен быть один абзац {{TABLE}}".into());
    }
    Ok(marker.range())
}

fn read_word_template(
    template: &[u8],
) -> Result<(ZipArchive<Cursor<&[u8]>>, String, std::ops::Range<usize>)> {
    if template.len() > MAX_TEMPLATE {
        return Err("Размер шаблона Word превышает 10 МБ".into());
    }
    let mut archive = ZipArchive::new(Cursor::new(template)).map_err(|e| e.to_string())?;
    let content = read_part(&mut archive, "[Content_Types].xml")?;
    let types = roxmltree::Document::parse(&content).map_err(|e| e.to_string())?;
    if !types.root_element().children().any(|n| {
        n.attribute("PartName") == Some("/word/document.xml")
            && n.attribute("ContentType") == Some("application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml")
    }) || archive.index_for_name("_rels/.rels").is_none() {
        return Err("Выберите документ Word в формате DOCX".into());
    }
    let xml = read_part(&mut archive, WORD_DOCUMENT)?;
    let marker = marker_range(&xml)?;
    Ok((archive, xml, marker))
}

fn word_report(template: &[u8], rows: &[Vec<String>]) -> Result<Vec<u8>> {
    let (mut archive, mut xml, marker) = read_word_template(template)?;
    xml.replace_range(marker, &table(rows));
    let mut zip = ZipWriter::new(Cursor::new(Vec::new()));
    for index in 0..archive.len() {
        let part = archive.by_index(index).map_err(|e| e.to_string())?;
        if part.name() == WORD_DOCUMENT {
            zip.start_file(WORD_DOCUMENT, SimpleFileOptions::default())
                .map_err(|e| e.to_string())?;
            zip.write_all(xml.as_bytes()).map_err(|e| e.to_string())?;
        } else {
            zip.raw_copy_file(part).map_err(|e| e.to_string())?;
        }
    }
    Ok(zip.finish().map_err(|e| e.to_string())?.into_inner())
}

pub fn word_template(db: &Connection) -> Result<Option<Vec<u8>>> {
    db.query_row(
        "SELECT value FROM preferences WHERE key='word_template'",
        [],
        |r| r.get(0),
    )
    .optional()
    .map_err(|e| e.to_string())
}

pub fn validate_word_template(bytes: &[u8]) -> Result<()> {
    read_word_template(bytes).map(|_| ())
}

pub fn save_word_template(db: &Connection, template: Option<&[u8]>) -> Result<()> {
    if let Some(bytes) = template {
        validate_word_template(bytes)?;
        db.execute(
            "INSERT OR REPLACE INTO preferences VALUES ('word_template',?)",
            [bytes],
        )
        .map_err(|e| e.to_string())?;
    } else {
        db.execute("DELETE FROM preferences WHERE key='word_template'", [])
            .map_err(|e| e.to_string())?;
    }
    Ok(())
}

#[tauri::command]
pub fn has_word_template(app: AppHandle) -> Result<bool> {
    database(&app)?
        .query_row(
            "SELECT EXISTS(SELECT 1 FROM preferences WHERE key='word_template')",
            [],
            |r| r.get(0),
        )
        .map_err(|e| e.to_string())
}

#[tauri::command]
pub fn set_word_template(
    app: AppHandle,
    session: State<Session>,
    template: Option<Vec<u8>>,
) -> Result<()> {
    let mut db = database(&app)?;
    let tx = db.transaction().map_err(|e| e.to_string())?;
    session.require(&tx, Role::Admin)?;
    save_word_template(&tx, template.as_deref())?;
    tx.commit().map_err(|e| e.to_string())
}

#[tauri::command]
pub fn office_report(app: AppHandle, format: String, rows: Vec<Vec<String>>) -> Result<Vec<u8>> {
    let template = if format == "docx" {
        word_template(&database(&app)?)?
    } else {
        None
    };
    generate_report(&format, &rows, template.as_deref())
}

fn generate_report(format: &str, rows: &[Vec<String>], template: Option<&[u8]>) -> Result<Vec<u8>> {
    if rows.is_empty() {
        return Err("Нет данных для отчёта".into());
    }
    let mut zip = ZipWriter::new(Cursor::new(Vec::new()));
    let mut write = |path: &str, content: &str| -> Result<()> {
        zip.start_file(path, SimpleFileOptions::default())
            .map_err(|e| e.to_string())?;
        zip.write_all(content.as_bytes()).map_err(|e| e.to_string())
    };
    let (path, types) = match format {
        "docx" => {
            if let Some(template) = template {
                return word_report(template, rows);
            }
            write(WORD_DOCUMENT, &document(rows))?;
            (
                "word/document.xml",
                r#"<Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>"#,
            )
        }
        "xlsx" => {
            write("xl/worksheets/sheet1.xml", &worksheet(rows))?;
            write(
                "xl/workbook.xml",
                r#"<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Lite.GL" sheetId="1" r:id="rId1"/></sheets></workbook>"#,
            )?;
            write(
                "xl/_rels/workbook.xml.rels",
                r#"<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>"#,
            )?;
            (
                "xl/workbook.xml",
                r#"<Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>"#,
            )
        }
        _ => return Err("Неизвестный формат отчёта".into()),
    };
    write(
        "[Content_Types].xml",
        &format!(
            r#"<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/>{types}</Types>"#
        ),
    )?;
    write(
        "_rels/.rels",
        &format!(
            r#"<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="{path}"/></Relationships>"#
        ),
    )?;
    Ok(zip.finish().map_err(|e| e.to_string())?.into_inner())
}

#[tauri::command]
pub fn gene_mapper(profiles: Vec<Profile>, full: Option<bool>) -> Result<String> {
    let full = full.unwrap_or_default();
    let count = profiles
        .iter()
        .flat_map(|p| &p.loci)
        .map(|l| l.alleles.len())
        .max()
        .unwrap_or(0)
        .max(if full { 6 } else { 5 });
    let mut header = vec!["Sample Name", "Run Name", "Panel", "Marker", "Dye"]
        .into_iter()
        .map(String::from)
        .collect::<Vec<_>>();
    if full {
        let columns: String = source_database()?
            .query_row(
                "SELECT listposition FROM filestruct WHERE name='gm'",
                [],
                |row| row.get(0),
            )
            .map_err(|e| e.to_string())?;
        header = columns.split(',').map(String::from).collect();
        if count > 6 {
            let position = header
                .iter()
                .position(|name| name == "Allele#1")
                .unwrap_or(header.len());
            header.splice(
                position..position,
                (7..=count).map(|i| format!("Allele {i}")),
            );
        }
    } else {
        header.extend((1..=count).map(|i| format!("Allele {i}")));
    }
    let mut result = header.join("\t");
    result.push_str("\r\n");
    let mut names = std::collections::HashSet::new();
    for p in &profiles {
        p.validate()?;
        if !names.insert(&p.name) {
            return Err(format!("У нескольких профилей одинаковое название «{}». Выберите один или переименуйте профили.", p.name));
        }
        for l in &p.loci {
            let values = header
                .iter()
                .map(|column| {
                    let value = match column.as_str() {
                        "Sample Name" => &p.name,
                        "Run Name" => &l.run,
                        "Panel" => &l.panel,
                        "Marker" => &l.name,
                        name => name
                            .strip_prefix("Allele ")
                            .and_then(|i| i.parse::<usize>().ok())
                            .and_then(|i| i.checked_sub(1))
                            .and_then(|i| l.alleles.get(i))
                            .map_or("", String::as_str),
                    };
                    if value.contains(['\n', '\r']) {
                        return Err("Поле GeneMapper содержит перенос строки".to_string());
                    }
                    Ok(if value.contains(['\t', '"']) {
                        format!("\"{}\"", value.replace('"', "\"\""))
                    } else {
                        value.to_owned()
                    })
                })
                .collect::<Result<Vec<_>>>()?;
            result.push_str(&values.join("\t"));
            result.push_str("\r\n");
        }
    }
    Ok(result)
}

#[cfg(test)]
pub(crate) mod tests {
    use super::*;

    pub fn sample_template() -> Vec<u8> {
        let mut zip = ZipWriter::new(Cursor::new(Vec::new()));
        for (path, content) in [
            (
                "[Content_Types].xml",
                r#"<Types><Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/></Types>"#,
            ),
            ("_rels/.rels", "<Relationships/>"),
            ("word/header1.xml", "<header>Лаборатория</header>"),
            (
                WORD_DOCUMENT,
                r#"<document xmlns="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><body><p><r><t>Заключение</t></r></p><p><r><t>{{TA</t></r><r><t>BLE}}</t></r></p><p><r><t>Подпись</t></r></p></body></document>"#,
            ),
        ] {
            zip.start_file(path, SimpleFileOptions::default()).unwrap();
            zip.write_all(content.as_bytes()).unwrap();
        }
        zip.finish().unwrap().into_inner()
    }

    #[test]
    fn word_template_roundtrip() {
        let bytes = sample_template();
        let db = Connection::open_in_memory().unwrap();
        db.execute(
            "CREATE TABLE preferences(key TEXT PRIMARY KEY, value TEXT)",
            [],
        )
        .unwrap();
        save_word_template(&db, Some(&bytes)).unwrap();
        assert!(save_word_template(&db, Some(b"invalid")).is_err());
        let template = word_template(&db).unwrap().unwrap();
        let report = generate_report("docx", &[vec!["A & B".into()]], Some(&template)).unwrap();
        let mut archive = ZipArchive::new(Cursor::new(report.as_slice())).unwrap();
        let xml = read_part(&mut archive, WORD_DOCUMENT).unwrap();
        assert!(marker_range(&xml).is_err());
        let parsed = roxmltree::Document::parse(&xml).unwrap();
        let text: Vec<_> = parsed
            .descendants()
            .filter(|n| n.is_text())
            .filter_map(|n| n.text())
            .collect();
        assert_eq!(text, ["Заключение", "A & B", "Подпись"]);
        assert_eq!(
            read_part(&mut archive, "word/header1.xml").unwrap(),
            "<header>Лаборатория</header>"
        );
        save_word_template(&db, None).unwrap();
        assert!(word_template(&db).unwrap().is_none());
    }

    #[test]
    fn reject_ambiguous_template_markers() {
        let paragraph = "<p><r><t>{{TABLE}}</t></r></p>";
        let xml = format!(
            r#"<document xmlns="{WORD_NAMESPACE}"><body>{paragraph}{paragraph}</body></document>"#
        );
        assert!(marker_range(&xml).is_err());
        assert!(marker_range(&xml.replace("{{TABLE}}", "Текст {{TABLE}}")).is_err());
    }

    #[test]
    fn reports_are_valid_xml() {
        for format in ["docx", "xlsx"] {
            let data = generate_report(
                format,
                &[vec!["Локус & <Профиль>".into(), "10".into()]],
                None,
            )
            .unwrap();
            let mut archive = zip::ZipArchive::new(Cursor::new(data)).unwrap();
            for index in 0..archive.len() {
                let mut content = String::new();
                archive
                    .by_index(index)
                    .unwrap()
                    .read_to_string(&mut content)
                    .unwrap();
                roxmltree::Document::parse(&content).unwrap();
            }
        }
    }
    #[test]
    fn full_mapper_roundtrip() {
        let profiles = crate::files::parse_profiles(
            include_bytes!("../../doc/Для калькулятора/With OL and Spike and 6 alleleys.txt")
                .to_vec(),
        )
        .unwrap();
        let selected = vec![profiles[0].clone()];
        assert!(selected[0].loci.iter().any(|l| l.alleles.len() == 6));
        let table = gene_mapper(selected.clone(), Some(true)).unwrap();
        let header: String = source_database()
            .unwrap()
            .query_row(
                "SELECT listposition FROM filestruct WHERE name='gm'",
                [],
                |row| row.get(0),
            )
            .unwrap();
        assert_eq!(table.lines().next().unwrap(), header.replace(',', "\t"));
        let restored = crate::files::parse_profiles(table.into_bytes()).unwrap();
        assert_eq!(restored.len(), 1);
        assert_eq!(restored[0].name, selected[0].name);
        assert_eq!(restored[0].loci, selected[0].loci);
        assert!(gene_mapper(vec![selected[0].clone(), selected[0].clone()], Some(true)).is_err());
    }

    #[test]
    fn mapper_roundtrip() {
        let profiles = crate::files::parse_profiles(
            include_bytes!("../tests/fixtures/Blend/GE-291 Genotypes Table.txt").to_vec(),
        )
        .unwrap();
        let other =
            crate::files::parse_profiles(gene_mapper(profiles.clone(), None).unwrap().into_bytes())
                .unwrap();
        for (a, b) in profiles.iter().zip(other) {
            assert_eq!(a.name, b.name);
            assert_eq!(a.loci, b.loci);
        }
    }
}
