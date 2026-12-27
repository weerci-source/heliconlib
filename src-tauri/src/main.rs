mod access;
mod backup;
mod calc;
mod cards;
mod comparison;
mod files;
mod legacy;
mod library;
mod model;
mod populations;
mod reports;

use model::*;
use std::sync::RwLock;
use tauri::{Manager, State};
type Catalog = RwLock<Vec<Population>>;

fn population(catalog: &[Population], id: i32) -> Result<&Population> {
    catalog
        .iter()
        .find(|p| p.id == id)
        .ok_or("Популяция не найдена".into())
}

#[tauri::command]
fn get_catalog(data: State<'_, Catalog>) -> Result<Vec<Population>> {
    Ok(data.read().map_err(|e| e.to_string())?.clone())
}

#[tauri::command]
fn preview_loci(
    data: State<Catalog>,
    pop: i32,
    current: Vec<Locus>,
    sources: Vec<Profile>,
) -> Result<Vec<files::LocusPreview>> {
    let data = data.read().map_err(|e| e.to_string())?;
    files::preview_loci(population(&data, pop)?, &current, &sources)
}

#[tauri::command]
fn save_project(
    data: State<Catalog>,
    profiles: Vec<Profile>,
    pop: i32,
    name: String,
) -> Result<String> {
    let data = data.read().map_err(|e| e.to_string())?;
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
    exclude_mutations: Option<bool>,
) -> Result<calc::Report> {
    let data = data.read().map_err(|e| e.to_string())?;
    let mut report = calc::calculate(
        population(&data, pop)?,
        &profiles,
        method,
        lr,
        minimum,
        max_mutations,
    )?;
    if exclude_mutations.unwrap_or_default() {
        report.exclude_mutations()?;
    }
    Ok(report)
}

fn main() {
    tauri::Builder::default()
        .manage(access::Session::default())
        .setup(|app| {
            app.manage(RwLock::new(populations::load(app.handle())?));
            Ok(())
        })
        .invoke_handler(tauri::generate_handler![
            access::access_status,
            access::login,
            access::logout,
            access::set_password,
            backup::make_backup,
            backup::check_backup,
            backup::restore_backup,
            legacy::inspect_legacy,
            legacy::import_legacy,
            get_catalog,
            comparison::find_matches,
            files::parse_profiles,
            preview_loci,
            save_project,
            calculate,
            library::library,
            library::store_expert,
            library::store_experts,
            library::import_experts,
            reports::office_report,
            reports::has_word_template,
            reports::set_word_template,
            reports::gene_mapper,
            cards::export_cards,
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
