use crate::{library::database, model::Result};
use ring::{
    pbkdf2,
    rand::{SecureRandom, SystemRandom},
};
use rusqlite::{params, Connection, OptionalExtension};
use serde::{Deserialize, Serialize};
use std::{
    num::NonZeroU32,
    sync::Mutex,
    time::{Duration, Instant},
};
use tauri::{AppHandle, State};

#[derive(Deserialize, Serialize, Clone, Copy, PartialEq, Debug)]
#[serde(rename_all = "lowercase")]
pub enum Role {
    Admin,
    Moderator,
}

#[derive(Default)]
pub struct Session(Mutex<Option<(Role, Instant)>>);

const DURATION: Duration = Duration::from_secs(15 * 60);
const ITERATIONS: NonZeroU32 = NonZeroU32::new(600_000).unwrap();

fn key(role: Role) -> &'static str {
    match role {
        Role::Admin => "admin",
        Role::Moderator => "moderator",
    }
}

fn credentials(db: &Connection, role: Role) -> Result<Option<Vec<u8>>> {
    db.query_row(
        "SELECT value FROM preferences WHERE key=?",
        [key(role)],
        |r| r.get(0),
    )
    .optional()
    .map_err(|e| e.to_string())
}

fn password_record(password: &str) -> Result<Vec<u8>> {
    if password.chars().count() < 6 {
        return Err("Пароль должен содержать минимум 6 символов".into());
    }
    let mut salt = [0u8; 16];
    SystemRandom::new()
        .fill(&mut salt)
        .map_err(|_| "Ошибка генерации соли")?;
    let mut hash = [0u8; 32];
    pbkdf2::derive(
        pbkdf2::PBKDF2_HMAC_SHA256,
        ITERATIONS,
        &salt,
        password.as_bytes(),
        &mut hash,
    );
    Ok([salt.as_slice(), &hash].concat())
}

fn verify(record: &[u8], password: &str) -> Result<()> {
    if record.len() != 48
        || pbkdf2::verify(
            pbkdf2::PBKDF2_HMAC_SHA256,
            ITERATIONS,
            &record[..16],
            password.as_bytes(),
            &record[16..],
        )
        .is_err()
    {
        return Err("Неверный пароль".into());
    }
    Ok(())
}

impl Session {
    fn current(&self) -> Result<Option<Role>> {
        let mut session = self.0.lock().map_err(|e| e.to_string())?;
        if session
            .as_ref()
            .is_some_and(|(_, time)| time.elapsed() >= DURATION)
        {
            *session = None
        }
        Ok(session.map(|(role, _)| role))
    }
    pub fn require(&self, db: &Connection, role: Role) -> Result<()> {
        if credentials(db, Role::Admin)?.is_none() {
            return Ok(());
        }
        match self.current()? {
            Some(Role::Admin) => Ok(()),
            Some(Role::Moderator) if role == Role::Moderator => Ok(()),
            _ => Err("Требуется вход с соответствующими правами".into()),
        }
    }
}

#[derive(Serialize)]
pub struct Status {
    configured: bool,
    role: Option<Role>,
    moderator: bool,
}

#[tauri::command]
pub fn access_status(app: AppHandle, session: State<Session>) -> Result<Status> {
    let db = database(&app)?;
    Ok(Status {
        configured: credentials(&db, Role::Admin)?.is_some(),
        role: session.current()?,
        moderator: credentials(&db, Role::Moderator)?.is_some(),
    })
}

#[tauri::command]
pub fn login(app: AppHandle, session: State<Session>, role: Role, password: String) -> Result<()> {
    let record = credentials(&database(&app)?, role)?.ok_or("Пароль не задан")?;
    verify(&record, &password)?;
    *session.0.lock().map_err(|e| e.to_string())? = Some((role, Instant::now()));
    Ok(())
}

#[tauri::command]
pub fn logout(session: State<Session>) -> Result<()> {
    *session.0.lock().map_err(|e| e.to_string())? = None;
    Ok(())
}

#[tauri::command]
pub fn set_password(
    app: AppHandle,
    session: State<Session>,
    role: Role,
    password: String,
) -> Result<()> {
    let mut db = database(&app)?;
    let tx = db.transaction().map_err(|e| e.to_string())?;
    session.require(&tx, Role::Admin)?;
    if role == Role::Moderator && credentials(&tx, Role::Admin)?.is_none() {
        return Err("Сначала задайте пароль администратора".into());
    }
    let record = password_record(&password)?;
    tx.execute(
        "INSERT OR REPLACE INTO preferences VALUES (?,?)",
        params![key(role), record],
    )
    .map_err(|e| e.to_string())?;
    tx.commit().map_err(|e| e.to_string())?;
    if role == Role::Admin {
        *session.0.lock().map_err(|e| e.to_string())? = Some((role, Instant::now()))
    }
    Ok(())
}

#[test]
fn password_and_roles() {
    let db = Connection::open_in_memory().unwrap();
    db.execute_batch("CREATE TABLE preferences(key TEXT PRIMARY KEY,value TEXT)")
        .unwrap();
    let record = password_record("тестовый").unwrap();
    assert!(verify(&record, "тестовый").is_ok());
    assert!(verify(&record, "другой").is_err());
    assert_ne!(record, password_record("тестовый").unwrap());
    db.execute("INSERT INTO preferences VALUES ('admin',?)", [record])
        .unwrap();
    let session = Session::default();
    assert!(session.require(&db, Role::Moderator).is_err());
    *session.0.lock().unwrap() = Some((Role::Moderator, Instant::now()));
    assert!(session.require(&db, Role::Moderator).is_ok());
    assert!(session.require(&db, Role::Admin).is_err());
    *session.0.lock().unwrap() = Some((Role::Admin, Instant::now() - DURATION));
    assert!(session.require(&db, Role::Admin).is_err());
}
