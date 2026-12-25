mod calc;
mod files;
mod library;
mod model;

use model::*;
use tauri::State;

fn population<'a>(catalog: &'a [Population], id: i32) -> Result<&'a Population> {
    catalog
        .iter()
        .find(|p| p.id == id)
        .ok_or("Популяция не найдена".into())
}

#[tauri::command]
fn get_catalog(data: State<'_, Vec<Population>>) -> &[Population] {
    data.inner()
}

#[tauri::command]
fn save_project(
    data: State<Vec<Population>>,
    profiles: Vec<Profile>,
    pop: i32,
    name: String,
) -> Result<String> {
    files::project_xml(&profiles, population(&data, pop)?, &name)
}

#[tauri::command]
fn calculate(
    data: State<Vec<Population>>,
    profiles: Vec<Profile>,
    pop: i32,
    method: calc::Method,
    lr: bool,
    minimum: bool,
    max_mutations: usize,
) -> Result<calc::Report> {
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
        .manage(catalog().expect("Ошибка чтения справочника локусов"))
        .invoke_handler(tauri::generate_handler![
            get_catalog,
            files::parse_profiles,
            save_project,
            calculate,
            library::library,
            library::store_expert,
            library::remove_expert
        ])
        .plugin(tauri_plugin_fs::init())
        .plugin(tauri_plugin_dialog::init())
        .run(tauri::generate_context!())
        .expect("Ошибка запуска Lite.GL");
}
