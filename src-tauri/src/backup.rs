use crate::{library, model::*, populations, reports, Catalog};
use rusqlite::Connection;
use serde::{Deserialize, Serialize};
use std::collections::HashSet;
use tauri::{AppHandle, State};

#[derive(Serialize, Deserialize)]
#[serde(deny_unknown_fields)]
pub struct Settings {
    population: i32,
    minimum: bool,
    mutations: usize,
    sidebar: bool,
    #[serde(default)]
    heading: String,
    #[serde(default)]
    signature: String,
}

#[derive(Serialize, Deserialize)]
#[serde(deny_unknown_fields)]
struct Backup {
    format: String,
    profiles: Vec<Profile>,
    populations: Vec<Population>,
    settings: Settings,
    #[serde(default, skip_serializing_if = "Option::is_none")]
    word_template: Option<Vec<u8>>,
}

impl Backup {
    fn validate(&self) -> Result<()> {
        if self.format != "Lite.GL/1" {
            return Err("Неизвестный формат резервной копии".into());
        }
        populations::validate_catalog(&self.populations)?;
        if let Some(template) = &self.word_template {
            reports::validate_word_template(template)?;
        }
        if self.settings.mutations > 39
            || !self
                .populations
                .iter()
                .any(|p| p.id == self.settings.population)
        {
            return Err("Некорректные параметры расчёта".into());
        }
        let mut ids = HashSet::new();
        for p in &self.profiles {
            p.validate()?;
            if p.id.is_empty() || !ids.insert(&p.id) {
                return Err("Пустой или повторный идентификатор профиля".into());
            }
        }
        Ok(())
    }
    fn parse(text: &str) -> Result<Self> {
        let backup: Self =
            serde_json::from_str(text).map_err(|e| format!("Ошибка чтения копии: {e}"))?;
        backup.validate()?;
        Ok(backup)
    }
    fn apply(self, db: &mut Connection, catalog: &mut Vec<Population>) -> Result<Settings> {
        let json = serde_json::to_string(&self.populations).map_err(|e| e.to_string())?;
        let tx = db.transaction().map_err(|e| e.to_string())?;
        tx.execute("DELETE FROM profiles", [])
            .map_err(|e| e.to_string())?;
        library::save_profiles(&tx, self.profiles)?;
        reports::save_word_template(&tx, self.word_template.as_deref())?;
        tx.execute(
            "INSERT OR REPLACE INTO preferences VALUES ('catalog',?)",
            [json],
        )
        .map_err(|e| e.to_string())?;
        tx.commit().map_err(|e| e.to_string())?;
        *catalog = self.populations;
        Ok(self.settings)
    }
}

#[tauri::command]
pub fn make_backup(
    app: AppHandle,
    session: State<crate::access::Session>,
    data: State<Catalog>,
    settings: Settings,
) -> Result<String> {
    let db = library::database(&app)?;
    session.require(&db, crate::access::Role::Admin)?;
    let catalog = data.read().map_err(|e| e.to_string())?;
    let backup = Backup {
        format: "Lite.GL/1".into(),
        profiles: library::profiles(&db)?,
        word_template: reports::word_template(&db)?,
        populations: catalog.clone(),
        settings,
    };
    backup.validate()?;
    serde_json::to_string(&backup).map_err(|e| e.to_string())
}

#[tauri::command]
pub fn check_backup(text: String) -> Result<(usize, usize)> {
    let backup = Backup::parse(&text)?;
    Ok((backup.profiles.len(), backup.populations.len()))
}

#[tauri::command]
pub fn restore_backup(
    app: AppHandle,
    session: State<crate::access::Session>,
    data: State<Catalog>,
    text: String,
) -> Result<Settings> {
    session.require(&library::database(&app)?, crate::access::Role::Admin)?;
    let backup = Backup::parse(&text)?;
    let mut catalog = data.write().map_err(|e| e.to_string())?;
    backup.apply(&mut library::database(&app)?, &mut catalog)
}

#[test]
fn backup_roundtrip_and_rollback() {
    let mut db = Connection::open_in_memory().unwrap();
    db.execute_batch("CREATE TABLE profiles(id TEXT PRIMARY KEY, name TEXT, data TEXT); CREATE TABLE preferences(key TEXT PRIMARY KEY,value TEXT); INSERT INTO preferences VALUES('admin','local');").unwrap();
    let mut catalog = crate::model::catalog().unwrap();
    let profiles = crate::files::parse_profiles(
        include_bytes!("../tests/fixtures/Blend/GE-291 Genotypes Table.txt").to_vec(),
    )
    .unwrap();
    let mut backup = Backup {
        format: "Lite.GL/1".into(),
        profiles: profiles.clone(),
        populations: catalog.clone(),
        word_template: None,
        settings: Settings {
            population: 1,
            minimum: true,
            mutations: 2,
            sidebar: true,
            heading: String::new(),
            signature: String::new(),
        },
    };
    let old_text = serde_json::to_string(&backup).unwrap();
    assert!(Backup::parse(&old_text).unwrap().word_template.is_none());
    backup.word_template = Some(vec![1, 2, 3]);
    assert!(Backup::parse(&serde_json::to_string(&backup).unwrap()).is_err());
    let template = reports::tests::sample_template();
    backup.word_template = Some(template.clone());
    let text = serde_json::to_string(&backup).unwrap();
    assert!(Backup::parse(&text[..text.len() / 2]).is_err());
    Backup::parse(&text)
        .unwrap()
        .apply(&mut db, &mut catalog)
        .unwrap();
    assert_eq!(library::profiles(&db).unwrap().len(), profiles.len());
    assert_eq!(reports::word_template(&db).unwrap(), Some(template));
    let saved: String = db
        .query_row("SELECT value FROM preferences WHERE key='admin'", [], |r| {
            r.get(0)
        })
        .unwrap();
    assert_eq!(saved, "local");
    db.execute_batch(
        "CREATE TRIGGER stop BEFORE INSERT ON profiles BEGIN SELECT RAISE(ABORT,'test'); END;",
    )
    .unwrap();
    assert!(Backup::parse(&text)
        .unwrap()
        .apply(&mut db, &mut catalog)
        .is_err());
    assert_eq!(library::profiles(&db).unwrap().len(), profiles.len());
}
