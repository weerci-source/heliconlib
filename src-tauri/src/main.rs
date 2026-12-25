mod calc;
mod files;
mod library;
mod model;
mod reports;
mod populations;

use model::*;
use tauri::{State,Manager};
use std::sync::RwLock;
type Catalog = RwLock<Vec<Population>>;

fn population<'a>(catalog: &'a [Population], id: i32) -> Result<&'a Population> {
    catalog
        .iter()
        .find(|p| p.id == id)
        .ok_or("Популяция не найдена".into())
}

#[tauri::command]
fn get_catalog(data: State<'_, Catalog>) -> Result<Vec<Population>> {
    Ok(data.read().map_err(|e|e.to_string())?.clone())
}

#[tauri::command]
fn save_project(
    data: State<Catalog>,
    profiles: Vec<Profile>,
    pop: i32,
    name: String,
) -> Result<String> {
    let data=data.read().map_err(|e|e.to_string())?;
    files::project_xml(&profiles, population(&data, pop)?, &name)
}

#[tauri::command]
fn calculate(
    data: State<Catalog>,
    profiles: Vec<Profile>,
    pop: i32,
    method: calc::Method,
    lr: bool,
    minimum: bool,
    max_mutations: usize,
) -> Result<calc::Report> {
    let data=data.read().map_err(|e|e.to_string())?;
    calc::calculate(
        population(&data, pop)?,
        &profiles,
        method,
        lr,
        minimum,
        max_mutations,
    )
}

fn main() {
    tauri::Builder::default()
        .setup(|app| {
            app.manage(RwLock::new(populations::load(app.handle())?));
            Ok(())
        })
        .invoke_handler(tauri::generate_handler![
            get_catalog,
            files::parse_profiles,
            save_project,
            calculate,
            library::library,
            library::store_expert,
            library::store_experts,
            reports::office_report,
            reports::gene_mapper,
            populations::save_catalog,
            populations::read_population,
            populations::write_population,
            library::remove_expert
        ])
        .plugin(tauri_plugin_fs::init())
        .plugin(tauri_plugin_dialog::init())
        .run(tauri::generate_context!())
        .expect("Ошибка запуска Lite.GL");
}
