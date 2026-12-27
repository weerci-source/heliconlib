use crate::{model::*, Catalog};
use serde::Serialize;
use std::collections::HashMap;
use tauri::State;

#[derive(Serialize)]
pub struct Match {
    expert_id: String,
    common: usize,
    identical: usize,
    relation: &'static str,
}

type Genotypes<'a> = HashMap<String, &'a [String]>;

fn genotypes<'a>(pop: &Population, profile: &'a Profile) -> Option<Genotypes<'a>> {
    let mut result = HashMap::new();
    for locus in profile.loci.iter().filter(|l| !l.alleles.is_empty()) {
        let name = pop.marker(&locus.name).map_or(&locus.name, |m| &m.name);
        let alleles = locus.alleles.as_slice();
        if let Some(previous) = result.insert(name.to_lowercase(), alleles) {
            // A marker and its alias must not silently combine different genotypes.
            if previous.len() != alleles.len() || !previous.iter().all(|a| alleles.contains(a)) {
                return None;
            }
        }
    }
    Some(result)
}

fn compare(project: &Genotypes, expert: &Genotypes, expert_id: &str) -> Option<Match> {
    let mut common = 0;
    let mut identical = 0;
    let mut project_in_expert = true;
    let mut expert_in_project = true;
    for (name, left) in project {
        let Some(right) = expert.get(name) else {
            continue;
        };
        common += 1;
        let left_in_right = left.iter().all(|allele| right.contains(allele));
        let right_in_left = right.iter().all(|allele| left.contains(allele));
        identical += usize::from(left_in_right && right_in_left);
        project_in_expert &= left_in_right;
        expert_in_project &= right_in_left;
        if !project_in_expert && !expert_in_project {
            return None;
        }
    }
    if common == 0 {
        return None;
    }
    let relation = if identical == project.len() && identical == expert.len() {
        "exact"
    } else if identical == common {
        "partial"
    } else if project_in_expert {
        "project_in_expert"
    } else {
        "expert_in_project"
    };
    Some(Match {
        expert_id: expert_id.to_owned(),
        common,
        identical,
        relation,
    })
}

fn search(
    pop: &Population,
    profiles: &[Profile],
    experts: &[Profile],
) -> HashMap<String, Vec<Match>> {
    let library = experts
        .iter()
        .filter_map(|expert| genotypes(pop, expert).map(|data| (&expert.id, data)))
        .collect::<Vec<_>>();
    let mut matches = HashMap::new();
    for profile in profiles {
        let Some(data) = genotypes(pop, profile) else {
            continue;
        };
        let mut found = library
            .iter()
            .filter_map(|(id, expert)| compare(&data, expert, id))
            .collect::<Vec<_>>();
        found.sort_by_key(|item| {
            (
                std::cmp::Reverse(item.identical),
                std::cmp::Reverse(item.common),
            )
        });
        if !found.is_empty() {
            matches.insert(profile.id.clone(), found);
        }
    }
    matches
}

#[tauri::command]
pub fn find_matches(
    data: State<Catalog>,
    pop: i32,
    profiles: Vec<Profile>,
    experts: Vec<Profile>,
) -> Result<HashMap<String, Vec<Match>>> {
    let catalog = data.read().map_err(|e| e.to_string())?;
    Ok(search(
        crate::population(&catalog, pop)?,
        &profiles,
        &experts,
    ))
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::files::parse_profiles;

    #[test]
    fn mixtures_match_contributors_in_both_directions() {
        let pop = &catalog().unwrap()[0];
        let data = parse_profiles(
            include_bytes!("../tests/fixtures/Blend/GE-291 Genotypes Table.txt").to_vec(),
        )
        .unwrap();
        let mixture = data
            .iter()
            .find(|p| p.name.eq_ignore_ascii_case("smes"))
            .unwrap();
        let contributors = data
            .iter()
            .filter(|p| p.name.starts_with("Face-"))
            .cloned()
            .collect::<Vec<_>>();
        let found = search(pop, std::slice::from_ref(mixture), &contributors);
        assert_eq!(found[&mixture.id].len(), 3);
        for item in &found[&mixture.id] {
            assert_eq!(item.relation, "expert_in_project");
            assert!(item.common > item.identical);
        }
        let reverse = search(pop, &contributors, std::slice::from_ref(mixture));
        for person in &contributors {
            assert_eq!(reverse[&person.id][0].relation, "project_in_expert");
        }
    }

    #[test]
    fn matching_requires_a_consistent_subset_on_nonempty_common_loci() {
        let mut pop = catalog().unwrap().remove(0);
        pop.loci[0].aliases.push("Alias".into());
        let name = &pop.loci[0].name;
        let profile = |id: &str, loci: &[(&str, &[&str])]| Profile {
            id: id.into(),
            name: id.into(),
            kind: 1,
            loci: loci
                .iter()
                .map(|(name, alleles)| Locus {
                    name: (*name).into(),
                    alleles: alleles.iter().map(|a| (*a).into()).collect(),
                    run: String::new(),
                    panel: String::new(),
                })
                .collect(),
        };
        let left = profile(
            "project",
            &[(name, &["10", "11"]), ("B", &["12"]), ("C", &[])],
        );
        let experts = [
            profile("exact", &[("ALIAS", &["11", "10"]), ("b", &["12"])]),
            profile("partial", &[(name, &["10", "11"]), ("C", &["13"])]),
            profile("mixed", &[(name, &["10"]), ("B", &["12", "13"])]),
            profile("empty", &[("C", &["10"])]),
            profile("different", &[("B", &["10"])]),
            profile("ambiguous", &[(name, &["10"]), ("Alias", &["11"])]),
        ];
        let result = search(&pop, &[left], &experts);
        let found = &result["project"];
        assert_eq!(found.len(), 2);
        assert_eq!(found[0].relation, "exact");
        assert_eq!(found[0].common, 2);
        assert_eq!(found[1].relation, "partial");
        assert_eq!(found[1].common, 1);
    }
}
