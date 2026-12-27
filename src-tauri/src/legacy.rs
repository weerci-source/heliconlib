use crate::{
    access::{Role, Session},
    library,
    model::*,
    populations, Catalog,
};
use rusqlite::Connection;
use serde::Serialize;
use std::collections::BTreeMap;
use tauri::{
    ipc::{InvokeBody, Request},
    AppHandle, State,
};

struct Legacy {
    profiles: Vec<Profile>,
    populations: Vec<Population>,
}

#[derive(Serialize)]
pub struct Summary {
    profiles: usize,
    populations: Vec<String>,
}

fn has_column(db: &Connection, table: &str, column: &str) -> rusqlite::Result<bool> {
    db.query_row(
        "SELECT EXISTS(SELECT 1 FROM pragma_table_info(?1) WHERE name=?2 COLLATE NOCASE)",
        [table, column],
        |row| row.get(0),
    )
}

fn read_profiles(db: &Connection, early: bool) -> rusqlite::Result<Vec<Profile>> {
    let sql = if early {
        "SELECT l.name,a.name FROM ProfileAllele pa
        LEFT JOIN Allele a ON a.Id=pa.AlleleId LEFT JOIN Locus l ON l.Id=a.LocusId
        WHERE pa.ProfileId=? ORDER BY l.Ord,a.Id"
    } else {
        "SELECT l.name,a.name FROM profileallele pa
        LEFT JOIN allele a ON a.id=pa.allele_id LEFT JOIN locus l ON l.id=a.locus_id
        WHERE pa.profile_id=? ORDER BY l.ord,a.id"
    };
    let mut alleles = db.prepare(sql)?;
    let mut profiles = db.prepare("SELECT id,name,TypeId FROM profile ORDER BY id")?;
    let rows = profiles.query_map([], |row| {
        let mut profile = Profile {
            id: uuid::Uuid::new_v4().to_string(),
            name: row.get(1)?,
            kind: row.get(2)?,
            loci: Vec::new(),
        };
        let mut entries = alleles.query([row.get::<_, rusqlite::types::Value>(0)?])?;
        while let Some(entry) = entries.next()? {
            let name: String = entry.get(0)?;
            if let Some(locus) = profile.loci.last_mut().filter(|l| l.name == name) {
                locus.alleles.push(entry.get(1)?);
            } else {
                profile.loci.push(Locus {
                    name,
                    alleles: vec![entry.get(1)?],
                    run: String::new(),
                    panel: String::new(),
                });
            }
        }
        Ok(profile)
    })?;
    rows.collect()
}

fn single_population(db: &Connection, early: bool) -> rusqlite::Result<Population> {
    let sql = if early {
        "SELECT id,name,ord,IsCalc,NULL,NULL FROM locus ORDER BY ord"
    } else if has_column(db, "locus", "min_freq")? {
        "SELECT id,name,ord,is_calc,min_freq,mutant FROM locus ORDER BY ord"
    } else {
        "SELECT id,name,ord,is_calc,NULL,NULL FROM locus ORDER BY ord"
    };
    let mut markers = db.prepare(sql)?;
    let mut frequencies = db.prepare(if early {
        "SELECT name,id,freq FROM allele WHERE LocusId=?"
    } else {
        "SELECT name,id,freq FROM allele WHERE locus_id=?"
    })?;
    let loci = markers
        .query_map([], |row| {
            let id = row.get(0)?;
            let alleles = frequencies
                .query_map([id], |a| {
                    Ok((
                        a.get(0)?,
                        Frequency {
                            id: a.get(1)?,
                            value: a.get(2)?,
                        },
                    ))
                })?
                .collect::<rusqlite::Result<BTreeMap<_, _>>>()?;
            Ok(Marker {
                id,
                name: row.get(1)?,
                order: row.get(2)?,
                enabled: row.get(3)?,
                minimum: row.get::<_, Option<f64>>(4)?.unwrap_or(0.0003),
                mutation: row.get::<_, Option<f64>>(5)?.unwrap_or(0.001),
                aliases: Vec::new(),
                alleles,
            })
        })?
        .collect::<rusqlite::Result<_>>()?;
    Ok(Population {
        id: 1,
        name: "Импорт Lite.GL".into(),
        loci,
    })
}

fn read_data(db: &Connection) -> rusqlite::Result<Legacy> {
    let early = has_column(db, "profileallele", "ProfileId")?;
    let profiles = read_profiles(db, early)?;
    let mut populations = if has_column(db, "population", "id")? {
        read_catalog(db)?
    } else {
        vec![single_population(db, early)?]
    };
    if has_column(db, "synonym", "locus_id")? {
        let mut synonyms = db.prepare(
            "SELECT name FROM synonym WHERE locus_id=? AND name COLLATE NOCASE
            NOT IN (SELECT name FROM locus) ORDER BY id",
        )?;
        for marker in populations.iter_mut().flat_map(|p| &mut p.loci) {
            marker.aliases = synonyms
                .query_map([marker.id], |r| r.get(0))?
                .collect::<rusqlite::Result<_>>()?;
        }
    }
    Ok(Legacy {
        profiles,
        populations,
    })
}

impl Legacy {
    fn parse(bytes: &[u8]) -> Result<Self> {
        if !bytes.starts_with(b"SQLite format 3\0") {
            return Err("Выберите незашифрованную базу SQLite старой версии Lite.GL".into());
        }
        let db = open_snapshot(bytes)?;
        db.execute_batch("PRAGMA trusted_schema=OFF; PRAGMA query_only=ON;")
            .map_err(|e| e.to_string())?;
        let check: String = db
            .query_row("PRAGMA quick_check(1)", [], |r| r.get(0))
            .map_err(|e| format!("Ошибка проверки базы SQLite: {e}"))?;
        if check != "ok" {
            return Err(format!("База повреждена: {check}"));
        }
        let data = read_data(&db).map_err(|e| format!("Не удалось прочитать базу Lite.GL: {e}"))?;
        for profile in &data.profiles {
            profile.validate()?;
        }
        populations::validate_catalog(&data.populations)?;
        Ok(data)
    }

    fn summary(&self) -> Summary {
        Summary {
            profiles: self.profiles.len(),
            populations: self.populations.iter().map(|p| p.name.clone()).collect(),
        }
    }

    fn prepare(&mut self, db: &Connection, catalog: &[Population]) -> Result<Vec<Population>> {
        let mut existing = library::profiles(db)?;
        self.profiles.retain_mut(|p| {
            let base = p.name.clone();
            let mut index = 2;
            while let Some(old) = existing.iter().find(|old| old.name == p.name) {
                if old.kind == p.kind && old.loci == p.loci {
                    return false;
                }
                p.name = format!("{base} ({index})");
                index += 1;
            }
            existing.push(p.clone());
            true
        });
        let mut combined = catalog.to_vec();
        self.populations.retain_mut(|pop| {
            let base = pop.name.clone();
            let mut index = 2;
            while let Some(old) = combined
                .iter()
                .find(|p| p.name.trim().to_lowercase() == pop.name.trim().to_lowercase())
            {
                if old.loci == pop.loci {
                    return false;
                }
                pop.name = format!("{base} ({index})");
                index += 1;
            }
            true
        });
        for pop in &mut self.populations {
            pop.id = combined
                .iter()
                .map(|p| p.id)
                .max()
                .unwrap_or(0)
                .checked_add(1)
                .ok_or("Слишком большой идентификатор популяции")?;
            combined.push(pop.clone());
        }
        populations::validate_catalog(&combined)?;
        Ok(combined)
    }

    fn merge(mut self, db: &mut Connection, catalog: &mut Vec<Population>) -> Result<Summary> {
        let tx = db.transaction().map_err(|e| e.to_string())?;
        let combined = self.prepare(&tx, catalog)?;
        let summary = self.summary();
        library::save_profiles(&tx, self.profiles)?;
        let json = serde_json::to_string(&combined).map_err(|e| e.to_string())?;
        tx.execute(
            "INSERT OR REPLACE INTO preferences VALUES ('catalog',?)",
            [json],
        )
        .map_err(|e| e.to_string())?;
        tx.commit().map_err(|e| e.to_string())?;
        *catalog = combined;
        Ok(summary)
    }
}

fn receive(request: Request<'_>, app: &AppHandle, session: &Session) -> Result<Legacy> {
    session.require(&library::database(app)?, Role::Admin)?;
    match request.body() {
        InvokeBody::Raw(bytes) => Legacy::parse(bytes),
        _ => Err("Ожидался файл базы данных".into()),
    }
}

#[tauri::command]
pub fn inspect_legacy(
    request: Request<'_>,
    app: AppHandle,
    session: State<Session>,
    data: State<Catalog>,
) -> Result<Summary> {
    let mut legacy = receive(request, &app, &session)?;
    let catalog = data.read().map_err(|e| e.to_string())?;
    legacy.prepare(&library::database(&app)?, &catalog)?;
    Ok(legacy.summary())
}

#[tauri::command]
pub fn import_legacy(
    request: Request<'_>,
    app: AppHandle,
    session: State<Session>,
    data: State<Catalog>,
) -> Result<Summary> {
    let legacy = receive(request, &app, &session)?;
    let mut catalog = data.write().map_err(|e| e.to_string())?;
    legacy.merge(&mut library::database(&app)?, &mut catalog)
}

#[test]
fn legacy_schemas() {
    let root = std::path::Path::new(env!("CARGO_MANIFEST_DIR"))
        .parent()
        .unwrap();
    for (file, profiles, populations) in [
        ("LiteGL/megac.db", 5, 1),
        ("dbsql/nulversion", 5, 1),
        ("dbsql/firstversion", 3, 1),
        ("dbsql/with report/ld", 5, 1),
        ("dbsql/with right freq/ld", 0, 1),
        ("dbsql/ld", 0, 2),
    ] {
        let bytes = std::fs::read(root.join(file)).unwrap();
        let data = Legacy::parse(&bytes).unwrap_or_else(|e| panic!("{file}: {e}"));
        assert_eq!(data.profiles.len(), profiles, "{file}");
        assert_eq!(data.populations.len(), populations, "{file}");
        assert!(data
            .populations
            .iter()
            .all(|p| p.loci.iter().any(|m| !m.alleles.is_empty())));
    }
    assert!(Legacy::parse(b"invalid").is_err());
}

#[test]
fn import_is_atomic_and_repeatable() {
    let bytes = include_bytes!("../../LiteGL/megac.db");
    let mut db = Connection::open_in_memory().unwrap();
    db.execute_batch(
        "CREATE TABLE profiles(id TEXT PRIMARY KEY, name TEXT, data TEXT);
        CREATE TABLE preferences(key TEXT PRIMARY KEY,value TEXT);
        CREATE TRIGGER stop BEFORE INSERT ON preferences BEGIN SELECT RAISE(ABORT,'test'); END;",
    )
    .unwrap();
    let mut catalog = catalog().unwrap();
    let original = catalog.clone();
    let mut existing = Legacy::parse(bytes).unwrap().profiles.remove(0);
    existing.kind = 1;
    library::save_profiles(&db, vec![existing.clone()]).unwrap();
    assert!(Legacy::parse(bytes)
        .unwrap()
        .merge(&mut db, &mut catalog)
        .is_err());
    assert!(catalog == original);
    assert_eq!(library::profiles(&db).unwrap(), vec![existing.clone()]);
    db.execute_batch("DROP TRIGGER stop").unwrap();
    let added = Legacy::parse(bytes)
        .unwrap()
        .merge(&mut db, &mut catalog)
        .unwrap();
    assert_eq!(added.profiles, 5);
    assert_eq!(catalog.len(), original.len() + 1);
    let saved = library::profiles(&db).unwrap();
    assert!(saved.contains(&existing));
    assert!(saved
        .iter()
        .any(|p| p.name == format!("{} (2)", existing.name)));
    let repeated = Legacy::parse(bytes)
        .unwrap()
        .merge(&mut db, &mut catalog)
        .unwrap();
    assert_eq!(repeated.profiles, 0);
    assert!(repeated.populations.is_empty());
    assert_eq!(library::profiles(&db).unwrap(), saved);
}
