use crate::access::{Role, Session};
use crate::model::*;
use rusqlite::{params, Connection};
use tauri::{AppHandle, Manager, State};

pub fn database(app: &AppHandle) -> Result<Connection> {
    let dir = app.path().app_data_dir().map_err(|e| e.to_string())?;
    std::fs::create_dir_all(&dir).map_err(|e| e.to_string())?;
    let db = Connection::open(dir.join("profiles.sqlite")).map_err(|e| e.to_string())?;
    db.execute_batch("CREATE TABLE IF NOT EXISTS profiles(id TEXT PRIMARY KEY, name TEXT NOT NULL, data TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS preferences(key TEXT PRIMARY KEY, value TEXT NOT NULL);")
        .map_err(|e|e.to_string())?;
    Ok(db)
}

#[tauri::command]
pub fn library(app: AppHandle) -> Result<Vec<Profile>> {
    let db = database(&app)?;
    profiles(&db)
}

pub fn profiles(db: &Connection) -> Result<Vec<Profile>> {
    let mut query = db
        .prepare("SELECT data FROM profiles ORDER BY name")
        .map_err(|e| e.to_string())?;
    let rows = query
        .query_map([], |r| r.get::<_, String>(0))
        .map_err(|e| e.to_string())?;
    rows.map(|row| {
        serde_json::from_str(&row.map_err(|e| e.to_string())?).map_err(|e| e.to_string())
    })
    .collect()
}

#[tauri::command]
pub fn store_expert(app: AppHandle, session: State<Session>, profile: Profile) -> Result<()> {
    store_experts(app, session, vec![profile])
}

#[tauri::command]
pub fn store_experts(
    app: AppHandle,
    session: State<Session>,
    profiles: Vec<Profile>,
) -> Result<()> {
    let mut db = database(&app)?;
    let tx = db.transaction().map_err(|e| e.to_string())?;
    session.require(&tx, Role::Moderator)?;
    save_profiles(&tx, profiles)?;
    tx.commit().map_err(|e| e.to_string())
}

#[tauri::command]
pub fn import_experts(
    app: AppHandle,
    session: State<Session>,
    profiles: Vec<Profile>,
) -> Result<()> {
    let mut db = database(&app)?;
    let tx = db
        .transaction_with_behavior(rusqlite::TransactionBehavior::Immediate)
        .map_err(|e| e.to_string())?;
    session.require(&tx, Role::Moderator)?;
    insert_imported(&tx, profiles)?;
    tx.commit().map_err(|e| e.to_string())
}

fn insert_imported(db: &Connection, mut incoming: Vec<Profile>) -> Result<()> {
    let mut names = std::collections::HashSet::new();
    let mut ids = std::collections::HashSet::new();
    for profile in profiles(db)? {
        names.insert(profile.name);
        ids.insert(profile.id);
    }
    for profile in &mut incoming {
        let base = profile.name.clone();
        let mut index = 1;
        while !names.insert(profile.name.clone()) {
            profile.name = format!("{base}_{index}");
            index += 1;
        }
        while !ids.insert(profile.id.clone()) {
            profile.id = uuid::Uuid::new_v4().to_string();
        }
        if profile.kind != 2 {
            profile.kind = 1;
        }
    }
    save_profiles(db, incoming)
}

pub fn save_profiles(tx: &Connection, profiles: Vec<Profile>) -> Result<()> {
    for profile in profiles {
        profile.validate()?;
        let data = serde_json::to_string(&profile).map_err(|e| e.to_string())?;
        tx.execute(
            "INSERT INTO profiles VALUES (?1,?2,?3)
        ON CONFLICT(id) DO UPDATE SET name=excluded.name,data=excluded.data",
            params![profile.id, profile.name, data],
        )
        .map_err(|e| e.to_string())?;
    }
    Ok(())
}

#[tauri::command]
pub fn remove_expert(app: AppHandle, session: State<Session>, id: String) -> Result<()> {
    let db = database(&app)?;
    session.require(&db, Role::Moderator)?;
    db.execute("DELETE FROM profiles WHERE id=?", [id])
        .map_err(|e| e.to_string())?;
    Ok(())
}

#[test]
fn import_exp_duplicate_names() {
    let db = Connection::open_in_memory().unwrap();
    db.execute_batch("CREATE TABLE profiles(id TEXT PRIMARY KEY, name TEXT, data TEXT)")
        .unwrap();
    let original = crate::files::parse_profiles(
        include_bytes!("../../doc/Для калькулятора/exp_26.08.2022.exp").to_vec(),
    )
    .unwrap()
    .remove(0);
    save_profiles(&db, vec![original.clone()]).unwrap();
    let mut control = original.clone();
    control.kind = 2;
    insert_imported(&db, vec![original.clone(), control]).unwrap();
    let saved = profiles(&db).unwrap();
    assert_eq!(saved.len(), 3);
    assert_eq!(saved[0], original);
    assert_eq!(saved[1].name, format!("{}_1", original.name));
    assert_eq!(saved[2].name, format!("{}_2", original.name));
    assert_eq!(saved[2].kind, 2);
}
