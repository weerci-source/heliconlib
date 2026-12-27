use rusqlite::{Connection, OpenFlags};
use serde::{Deserialize, Serialize};
use std::collections::BTreeMap;
use std::io::Write;

pub type Result<T> = std::result::Result<T, String>;

#[derive(Serialize, Deserialize, Clone, Debug, PartialEq)]
pub struct Profile {
    pub id: String,
    pub name: String,
    pub kind: i32,
    pub loci: Vec<Locus>,
}

#[derive(Serialize, Deserialize, Clone, Debug, PartialEq)]
pub struct Locus {
    pub name: String,
    pub alleles: Vec<String>,
    pub run: String,
    pub panel: String,
}

#[derive(Serialize, Deserialize, Clone, PartialEq)]
pub struct Population {
    pub id: i32,
    pub name: String,
    pub loci: Vec<Marker>,
}

#[derive(Serialize, Deserialize, Clone, PartialEq)]
pub struct Marker {
    #[serde(default)]
    pub aliases: Vec<String>,
    pub name: String,
    pub id: i32,
    pub order: i32,
    pub enabled: bool,
    pub minimum: f64,
    pub mutation: f64,
    pub alleles: BTreeMap<String, Frequency>,
}

#[derive(Serialize, Deserialize, Clone, PartialEq)]
pub struct Frequency {
    pub id: i32,
    pub value: f64,
}

pub fn catalog() -> Result<Vec<Population>> {
    let db = source_database()?;
    read_catalog(&db).map_err(|e| e.to_string())
}

pub fn source_database() -> Result<Connection> {
    open_snapshot(include_bytes!("../data/catalog.sqlite"))
}

pub fn open_snapshot(bytes: &[u8]) -> Result<Connection> {
    let mut file = tempfile::NamedTempFile::new().map_err(|e| e.to_string())?;
    file.write_all(bytes).map_err(|e| e.to_string())?;
    Connection::open_with_flags(file.path(), OpenFlags::SQLITE_OPEN_READ_ONLY)
        .map_err(|e| e.to_string())
}

pub fn read_catalog(db: &Connection) -> rusqlite::Result<Vec<Population>> {
    let average: f64 = db.query_row(
        "SELECT avg(mutant) FROM pop_locus WHERE mutant != 1",
        [],
        |row| row.get(0),
    )?;
    let mut populations = db.prepare("SELECT id,name FROM population ORDER BY id")?;
    let mut markers = db.prepare(
        "SELECT l.name,l.id,l.ord,p.is_calc,p.min_freq,p.mutant
        FROM locus l JOIN pop_locus p ON p.locus_id=l.id WHERE p.pop_id=? ORDER BY l.ord",
    )?;
    let mut frequencies = db.prepare(
        "SELECT name,allele_id,freq FROM pop_allele_view
        WHERE pop_id=? AND locus_id=?",
    )?;
    let rows = populations.query_map([], |row| {
        let id = row.get(0)?;
        let mut loci = markers
            .query_map([id], |m| {
                Ok(Marker {
                    aliases: Vec::new(),
                    name: m.get(0)?,
                    id: m.get(1)?,
                    order: m.get(2)?,
                    enabled: m.get(3)?,
                    minimum: m.get(4)?,
                    mutation: match m.get::<_, Option<f64>>(5)? {
                        Some(1.0) => average,
                        value => value.unwrap_or_default(),
                    },
                    alleles: BTreeMap::new(),
                })
            })?
            .collect::<rusqlite::Result<Vec<_>>>()?;
        for locus in &mut loci {
            locus.alleles = frequencies
                .query_map([id, locus.id], |a| {
                    Ok((
                        a.get(0)?,
                        Frequency {
                            id: a.get(1)?,
                            value: a.get(2)?,
                        },
                    ))
                })?
                .collect::<rusqlite::Result<_>>()?;
        }
        Ok(Population {
            id,
            name: row.get(1)?,
            loci,
        })
    })?;
    rows.collect()
}

impl Population {
    pub fn marker(&self, name: &str) -> Option<&Marker> {
        self.loci.iter().find(|m| {
            m.name.eq_ignore_ascii_case(name)
                || m.aliases.iter().any(|a| a.eq_ignore_ascii_case(name))
        })
    }
}

impl Marker {
    pub fn in_profile<'a>(&self, profile: &'a Profile) -> Option<&'a Locus> {
        profile
            .locus(&self.name)
            .or_else(|| self.aliases.iter().find_map(|name| profile.locus(name)))
    }
}

impl Profile {
    pub fn locus(&self, name: &str) -> Option<&Locus> {
        self.loci.iter().find(|m| m.name.eq_ignore_ascii_case(name))
    }
    pub fn validate(&self) -> Result<()> {
        if self.name.trim().is_empty() || self.loci.is_empty() {
            return Err("Укажите название профиля и хотя бы один локус".into());
        }
        let mut names = std::collections::HashSet::new();
        for locus in &self.loci {
            if locus.name.trim().is_empty() || !names.insert(locus.name.to_lowercase()) {
                return Err(format!(
                    "Повторный или пустой локус в профиле {}",
                    self.name
                ));
            }
            if locus.alleles.iter().any(|a| a.trim().is_empty()) {
                return Err(format!("Пустой аллель: {}", locus.name));
            }
            if locus
                .alleles
                .iter()
                .collect::<std::collections::HashSet<_>>()
                .len()
                != locus.alleles.len()
            {
                return Err(format!("Повторный аллель: {}", locus.name));
            }
        }
        Ok(())
    }
}
