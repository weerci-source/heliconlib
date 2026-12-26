use crate::model::*;
use rusqlite::{params, Connection};
use tauri::{AppHandle, Manager};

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
pub fn store_expert(app: AppHandle, profile: Profile) -> Result<()> {
    store_experts(app, vec![profile])
}

#[tauri::command]
pub fn store_experts(app: AppHandle, profiles: Vec<Profile>) -> Result<()> {
    let mut db = database(&app)?;
    let tx = db.transaction().map_err(|e| e.to_string())?;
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
    tx.commit().map_err(|e| e.to_string())
}

#[tauri::command]
pub fn remove_expert(app: AppHandle, id: String) -> Result<()> {
    database(&app)?
        .execute("DELETE FROM profiles WHERE id=?", [id])
        .map_err(|e| e.to_string())?;
    Ok(())
}
