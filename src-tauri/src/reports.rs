use crate::model::*;
use quick_xml::escape::escape;
use std::io::{Cursor, Write};
use zip::{write::SimpleFileOptions, ZipWriter};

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

fn document(rows: &[Vec<String>]) -> String {
    let mut body = String::new();
    for (i, row) in rows.iter().enumerate() {
        body.push_str("<w:tr>");
        for value in row {
            let style = if i == 0 { "<w:b/>" } else { "" };
            body.push_str(&format!(r#"<w:tc><w:p><w:r><w:rPr>{style}<w:sz w:val="18"/></w:rPr><w:t xml:space="preserve">{}</w:t></w:r></w:p></w:tc>"#,xml(value)));
        }
        body.push_str("</w:tr>");
    }
    format!(
        r#"<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body><w:tbl><w:tblPr><w:tblW w:w="5000" w:type="pct"/><w:tblBorders><w:insideH w:val="single" w:sz="4" w:color="B0C7CA"/><w:insideV w:val="single" w:sz="4" w:color="B0C7CA"/></w:tblBorders></w:tblPr>{body}</w:tbl><w:sectPr><w:pgSz w:w="16838" w:h="11906" w:orient="landscape"/><w:pgMar w:top="720" w:right="720" w:bottom="720" w:left="720"/></w:sectPr></w:body></w:document>"#
    )
}

#[tauri::command]
pub fn office_report(format: String, rows: Vec<Vec<String>>) -> Result<Vec<u8>> {
    if rows.is_empty() {
        return Err("Нет данных для отчёта".into());
    }
    let mut zip = ZipWriter::new(Cursor::new(Vec::new()));
    let mut write = |path: &str, content: &str| -> Result<()> {
        zip.start_file(path, SimpleFileOptions::default())
            .map_err(|e| e.to_string())?;
        zip.write_all(content.as_bytes()).map_err(|e| e.to_string())
    };
    let (path, types) = match format.as_str() {
        "docx" => {
            write("word/document.xml", &document(&rows))?;
            (
                "word/document.xml",
                r#"<Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>"#,
            )
        }
        "xlsx" => {
            write("xl/worksheets/sheet1.xml", &worksheet(&rows))?;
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
pub fn gene_mapper(profiles: Vec<Profile>) -> Result<String> {
    let count = profiles
        .iter()
        .flat_map(|p| &p.loci)
        .map(|l| l.alleles.len())
        .max()
        .unwrap_or(0)
        .max(5);
    let mut result = String::from("Sample Name\tRun Name\tPanel\tMarker\tDye");
    for i in 1..=count {
        result.push_str(&format!("\tAllele {i}"))
    }
    result.push_str("\r\n");
    for p in &profiles {
        p.validate()?;
        for l in &p.loci {
            let mut cells = vec![&p.name, &l.run, &l.panel, &l.name];
            let blank = String::new();
            cells.push(&blank);
            cells.extend(l.alleles.iter());
            cells.resize(5 + count, &blank);
            let values = cells
                .iter()
                .map(|s| format!("\"{}\"", s.replace('"', "\"\"")))
                .collect::<Vec<_>>();
            result.push_str(&values.join("\t"));
            result.push_str("\r\n");
        }
    }
    Ok(result)
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::io::Read;
    #[test]
    fn reports_are_valid_xml() {
        for format in ["docx", "xlsx"] {
            let data = office_report(
                format.to_string(),
                vec![vec!["Локус & <Профиль>".into(), "10".into()]],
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
    fn mapper_roundtrip() {
        let profiles = crate::files::parse_profiles(
            include_bytes!("../../LiteGLTests/Blend/GE-291 Genotypes Table.txt").to_vec(),
        )
        .unwrap();
        let other =
            crate::files::parse_profiles(gene_mapper(profiles.clone()).unwrap().into_bytes())
                .unwrap();
        for (a, b) in profiles.iter().zip(other) {
            assert_eq!(a.name, b.name);
            assert_eq!(a.loci, b.loci);
        }
    }
}
