use crate::model::*;
use serde::{Deserialize, Serialize};

#[path = "grand.rs"]
mod grand;
#[path = "parents.rs"]
mod parents;
#[path = "siblings.rs"]
mod siblings;

#[derive(Serialize)]
pub struct Row {
    marker: String,
    genotypes: Vec<String>,
    frequencies: Vec<f64>,
    direct: f64,
    reverse: f64,
    mutation: bool,
    mutation_rate: Option<f64>,
}

#[derive(Serialize)]
pub struct Report {
    rows: Vec<Row>,
    direct: f64,
    reverse: f64,
    lr: f64,
    skipped: Vec<String>,
    unknown: Vec<String>,
    excluded: Vec<String>,
}

impl Report {
    fn update_totals(&mut self) -> Result<()> {
        if self.rows.is_empty() {
            return Err("Нет общих расчётных локусов".into());
        }
        self.direct = self.rows.iter().map(|r| r.direct).product();
        self.reverse = self.rows.iter().map(|r| r.reverse).product();
        self.lr = self.direct / self.reverse;
        if !self.lr.is_finite() || self.direct <= 0. || self.reverse <= 0. {
            return Err("Результат вне диапазона".into());
        }
        Ok(())
    }

    pub fn exclude_mutations(&mut self) -> Result<()> {
        self.rows.retain(|row| {
            if row.mutation {
                self.excluded.push(row.marker.clone());
            }
            !row.mutation
        });
        if self.rows.is_empty() {
            return Err(
                "После исключения отмеченных локусов не осталось данных для расчёта".into(),
            );
        }
        self.update_totals()
    }
}

#[derive(Deserialize, Clone, Copy, PartialEq, Debug)]
#[allow(clippy::upper_case_acronyms)] // Method codes are part of the Lite.GL IPC contract.
pub enum Method {
    Direct,
    CA,
    CKA,
    CAA,
    CS,
    CG,
    CCA,
    CCKA,
    CCCKA,
    CCCA,
    CCCAA,
    CCAA,
    CAG,
    CAGG,
    CGG,
    CGV,
    CKGV,
    CAS,
    CSS,
    AA,
    KA,
    AU,
    AAA,
    KAA,
    AAU,
    KAU,
    AUU,
}

fn mixture(freq: &[f64], required: &[bool], people: i32) -> f64 {
    let count = required.iter().filter(|v| **v).count();
    let mut result = 0.;
    // Inclusion-exclusion over alleles that must occur among the unknown contributors.
    for mask in 0..1usize << count {
        let mut bit = 0;
        let mut sum = 0.;
        for (&p, &needed) in freq.iter().zip(required) {
            if needed {
                bit += 1;
                if mask & (1 << (bit - 1)) != 0 {
                    continue;
                }
            }
            sum += p;
        }
        let term = sum.powi(2 * people);
        result += if mask.count_ones() % 2 == 0 {
            term
        } else {
            -term
        };
    }
    result
}

fn blend(method: Method, loci: &[&Locus], freq: &[f64], lr: bool) -> Result<(f64, f64)> {
    use Method::*;
    let alleles = &loci[0].alleles;
    let people = if matches!(method, AA | KA | AU) { 2 } else { 3 };
    if alleles.len() > 2 * people
        || loci[1..]
            .iter()
            .any(|l| l.alleles.len() > 2 || l.alleles.iter().any(|a| !alleles.contains(a)))
    {
        return Err("Аллели участников не соответствуют смеси".into());
    }
    let missing = |n: usize| {
        alleles
            .iter()
            .map(|a| !loci[1..=n].iter().any(|l| l.alleles.contains(a)))
            .collect::<Vec<_>>()
    };
    if matches!(method, AA | KA | AAA | KAA) && missing(people).contains(&true) {
        return Err("Профили участников не покрывают смесь".into());
    }
    let probability = |known: usize| {
        let mut required = missing(known);
        if alleles.len() == 1 && known > 0 {
            required[0] = false
        }
        mixture(freq, &required, (people - known) as i32)
    };
    Ok(match method {
        AU | AUU | AAU | KAU => (
            probability(loci.len() - 1),
            probability(if method == KAU { 1 } else { 0 }),
        ),
        _ => {
            let p = probability(usize::from(matches!(method, KA | KAA)));
            if lr {
                (1., p)
            } else {
                (p, 1.)
            }
        }
    })
}

fn hit(x: f64) -> f64 {
    x * (2. - x)
}

fn pair(f: &[f64]) -> f64 {
    if f.len() == 1 {
        hit(f[0]).powi(2)
    } else {
        2. * hit(f[0]) * hit(f[1]) - (2. * f[0] * f[1]).powi(2)
    }
}

fn relatives(method: Method, loci: &[&Locus], f: &[f64], other: &[f64]) -> f64 {
    let first = &loci[0].alleles;
    let second = &loci[1].alleles;
    let shared = first.iter().position(|a| second.contains(a));
    let a = f[shared.unwrap_or(0)];
    let b = f.get(1 - shared.unwrap_or(0)).copied().unwrap_or_default();
    let c = other
        .iter()
        .zip(second)
        .find(|(_, allele)| !first.contains(allele))
        .map_or(0., |(p, _)| *p);
    let ab = 2. * a * b;
    if method == Method::CG {
        return match (f.len(), other.len(), shared) {
            (1, 1, Some(_)) => hit(a),
            (1, 2, Some(_)) => (0.5 + 0.5 * a) * hit(a),
            (1, _, None) => a * hit(a),
            (2, 1, Some(_)) => hit(b) + b * (hit(a) - ab),
            (2, 2, Some(_)) if c == 0. => {
                (0.5 + 0.5 * a) * hit(b) + (0.5 + 0.5 * b) * hit(a) - 0.5 * (a + b) * ab
            }
            (2, 2, Some(_)) => (0.5 + 0.5 * a) * hit(b) + b * hit(a) - 0.5 * b * ab,
            _ => a * hit(b) + b * hit(a),
        };
    }
    let numerator = match (f.len(), other.len(), shared) {
        (1, 1, Some(_)) => return 1.,
        (1, 1, None) => (2. * a * c).powi(2),
        (1, 2, Some(_)) => 2. * hit(a) * (2. * a * c) - (2. * a * c).powi(2),
        (1, 2, None) => 2. * (2. * a * other[0]) * (2. * a * other[1]),
        (2, 1, Some(_)) => 2. * hit(a) * ab - ab.powi(2),
        (2, 1, None) => 2. * (2. * a * c) * (2. * b * c),
        (2, 2, Some(_)) if c == 0. => return 1.,
        (2, 2, Some(_)) => 2. * hit(a) * (2. * b * c) + 2. * ab * (2. * a * c),
        _ => 4. * ab * (2. * other[0] * other[1]),
    };
    numerator / pair(other)
}

fn kinship(
    method: Method,
    loci: &[&Locus],
    f: &[f64],
    lr: bool,
    mutation: f64,
) -> Result<(f64, f64, bool)> {
    use Method::*;
    let child = &loci[0].alleles;
    let parent = &loci[1].alleles;
    let missing = child
        .iter()
        .enumerate()
        .filter(|(_, a)| !parent.contains(a))
        .map(|(i, _)| i)
        .collect::<Vec<_>>();
    let mutant = loci[1..]
        .iter()
        .any(|l| !l.alleles.iter().any(|a| child.contains(a)))
        || (method != CA
            && child
                .iter()
                .any(|a| !loci[1..].iter().any(|l| l.alleles.contains(a))));
    if !lr && mutant && method != CA {
        return Err("При несовпадении аллелей выберите расчёт LR".into());
    }
    if mutant && mutation <= 0. {
        return Err("Нет частоты мутации".into());
    }
    let sum = f.iter().sum::<f64>();
    let pair = pair(f);
    let m = if mutant { mutation } else { 1. };
    let (a, b) = match method {
        CA if lr => (
            hit(if missing.len() == 1 && !mutant {
                f[missing[0]]
            } else {
                sum
            }) * m,
            pair,
        ),
        CA => (hit(sum) * m, 1.),
        CKA => {
            let p = hit(if missing.len() == 1 {
                f[missing[0]]
            } else {
                sum
            });
            if lr {
                (
                    m,
                    if missing.len() == child.len() {
                        m * hit(f[0])
                    } else {
                        p
                    },
                )
            } else {
                (p, 1.)
            }
        }
        CAA if lr => (m, pair),
        CAA => (pair, 1.),
        _ => return Err("Неизвестный метод".into()),
    };
    Ok((a, b, mutant))
}

pub fn calculate(
    pop: &Population,
    profiles: &[Profile],
    method: Method,
    lr: bool,
    minimum: bool,
    max_mutations: usize,
) -> Result<Report> {
    use Method::*;
    let size = match method {
        Direct => 1,
        CA | CS | CG | AU | AUU => 2,
        CKA | CAA | AA | KA | AAU | KAU => 3,
        AAA | KAA => 4,
        CCA | CCKA | CCCKA | CCCA | CCCAA | CCAA => parents::roles(method).0,
        CAG | CAGG | CGG | CGV | CKGV => grand::roles(method).0,
        CAS | CSS => siblings::roles(method).0,
    };
    if profiles.len() != size {
        return Err("Выберите профили для всех участников".into());
    }
    for p in profiles {
        p.validate()?
    }
    let mut rows = Vec::new();
    let mut skipped = profiles[0]
        .loci
        .iter()
        .filter(|l| pop.marker(&l.name).is_none_or(|m| !m.enabled))
        .map(|l| l.name.clone())
        .collect::<Vec<_>>();
    let mut unknown = Vec::new();
    let mut mutations = 0;
    for marker in pop.loci.iter().filter(|m| m.enabled) {
        let Some(loci) = profiles
            .iter()
            .map(|p| marker.in_profile(p).filter(|l| !l.alleles.is_empty()))
            .collect::<Option<Vec<_>>>()
        else {
            if marker.in_profile(&profiles[0]).is_some() {
                skipped.push(marker.name.clone())
            }
            continue;
        };
        for allele in loci.iter().flat_map(|l| &l.alleles) {
            if !marker.alleles.contains_key(allele) {
                let label = format!("{} / {}", marker.name, allele);
                if !unknown.contains(&label) {
                    unknown.push(label)
                }
            }
        }
        let alleles = &loci[0].alleles;
        if !matches!(method, AA | KA | AU | AAA | KAA | AAU | KAU | AUU)
            && loci.iter().any(|l| l.alleles.len() > 2)
        {
            return Err(format!("{}: профиль содержит смесь", marker.name));
        }
        let frequencies = |alleles: &[String]| {
            alleles
                .iter()
                .map(|a| {
                    let p = marker.alleles.get(a).map_or(1., |freq| freq.value);
                    if minimum {
                        p.max(marker.minimum)
                    } else {
                        p
                    }
                })
                .collect::<Vec<_>>()
        };
        let f = frequencies(alleles);
        let (direct, reverse, mutation) = match method {
            Direct => {
                let p = if f.len() == 1 {
                    f[0] * f[0]
                } else {
                    2. * f[0] * f[1]
                };
                if lr {
                    (1., p, false)
                } else {
                    (p, 1., false)
                }
            }
            CA | CKA | CAA => kinship(method, &loci, &f, lr, marker.mutation)
                .map_err(|e| format!("{}: {e}", marker.name))?,
            CS | CG => {
                let other = frequencies(&loci[1].alleles);
                (relatives(method, &loci, &f, &other), pair(&f), false)
            }
            CCA | CCKA | CCCKA | CCCA | CCCAA | CCAA => {
                parents::calculate(method, &loci, marker, minimum, lr)
                    .map_err(|e| format!("{}: {e}", marker.name))?
            }
            CAG | CAGG | CGG | CGV | CKGV => grand::calculate(method, &loci, marker, minimum, lr)?,
            CAS | CSS => siblings::calculate(method, &loci, marker, minimum, lr)?,
            _ => {
                let (d, r) =
                    blend(method, &loci, &f, lr).map_err(|e| format!("{}: {e}", marker.name))?;
                (d, r, false)
            }
        };
        if direct <= 0. || reverse <= 0. || !direct.is_finite() || !reverse.is_finite() {
            return Err(format!("{}: невозможно вычислить результат", marker.name));
        }
        mutations += usize::from(mutation);
        if mutations > max_mutations && !matches!(method, CAS | CSS | CGG | CKGV) {
            return Err(format!(
                "{}: превышено допустимое число мутаций ({max_mutations})",
                marker.name
            ));
        }
        rows.push(Row {
            marker: marker.name.clone(),
            genotypes: loci.iter().map(|l| l.alleles.join(", ")).collect(),
            frequencies: f,
            direct,
            reverse,
            mutation,
            mutation_rate: (mutation && matches!(method, CA | CKA | CAA))
                .then_some(marker.mutation),
        });
    }
    let mut report = Report {
        rows,
        direct: 0.,
        reverse: 0.,
        lr: 0.,
        skipped,
        unknown,
        excluded: Vec::new(),
    };
    report.update_totals()?;
    Ok(report)
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::files::parse_profiles;
    fn check(actual: f64, expected: f64) {
        assert!(
            (actual / expected - 1.).abs() < 0.0005,
            "{actual:e} != {expected:e}"
        );
    }
    #[test]
    fn original_profiles() {
        let pop = &catalog().unwrap()[0];
        let p = parse_profiles(
            include_bytes!(
                "../tests/fixtures/Relative/1-2-3_детей_и_1_предполагаемый_родитель.mgc"
            )
            .to_vec(),
        )
        .unwrap();
        let data = [p[0].clone(), p[2].clone()];
        check(
            calculate(pop, &data[..1], Method::Direct, false, true, 2)
                .unwrap()
                .direct,
            5.322e-67,
        );
        check(
            calculate(pop, &data, Method::CA, false, true, 2)
                .unwrap()
                .direct,
            5.307e-22,
        );
        let report = calculate(pop, &data, Method::CA, true, true, 2).unwrap();
        check(report.direct, 6.297e-30);
        check(report.reverse, 9.815e-54);
        check(report.lr, 6.416e23);
        let xml = crate::files::project_xml(&p, pop, "Профили & локусы").unwrap();
        assert_eq!(parse_profiles(xml.into_bytes()).unwrap(), p);
    }
    #[test]
    fn relatives_and_mutations() {
        let pop = &catalog().unwrap()[0];
        let siblings = parse_profiles(include_bytes!("../tests/fixtures/Relative/Проект_для_GL__проверяемое_лицо_и_один_предполагаемый_брат__сестра__.mgc").to_vec()).unwrap();
        let mut grandparents = parse_profiles(include_bytes!("../tests/fixtures/Relative/Проект_для_GL__проверяемое_лицо_и_предполагаемый_дедушка__предполагаемая_бабушка__.mgc").to_vec()).unwrap();
        grandparents.reverse();
        for (method, profiles, direct, reverse, lr) in [
            (Method::CS, siblings, 2.085e-13, 2.641e-18, 7.894e4),
            (Method::CG, grandparents, 5.629e-9, 3.273e-15, 1.720e6),
        ] {
            let report = calculate(pop, &profiles, method, true, true, 2).unwrap();
            check(report.direct, direct);
            check(report.reverse, reverse);
            check(report.lr, lr);
        }
        let mut trio = parse_profiles(
            include_bytes!(
                "../tests/fixtures/Relative/Ребенок и два предполагаемых родителя с мутацией.mgc"
            )
            .to_vec(),
        )
        .unwrap();
        trio.rotate_right(1);
        assert!(calculate(pop, &trio, Method::CAA, false, true, 2).is_err());
        let report = calculate(pop, &trio, Method::CAA, true, true, 2).unwrap();
        check(report.direct, 1.600e-6);
        check(report.reverse, 7.869e-25);
        check(report.lr, 2.033e18);
        let mut trio = parse_profiles(
            include_bytes!("../tests/fixtures/Relative/Ошибка_анализа_профилей_при_мутации.mgc")
                .to_vec(),
        )
        .unwrap();
        trio.rotate_left(1);
        let report = calculate(pop, &trio, Method::CKA, true, true, 5).unwrap();
        check(report.direct, 1.920e-5);
        check(report.reverse, 1.594e-10);
        check(report.lr, 1.204e5);
        let duo = [trio[0].clone(), trio[2].clone()];
        let report = calculate(pop, &duo, Method::CA, true, true, 2).unwrap();
        check(report.direct, 8.883e-13);
        check(report.reverse, 3.977e-18);
        check(report.lr, 2.234e5);
    }

    #[test]
    fn parent_probabilities() {
        let pop = &catalog().unwrap()[0];
        let source = parse_profiles(
            include_bytes!("../tests/fixtures/Relative/Ребенок и два предполагаемых родителя.txt")
                .to_vec(),
        )
        .unwrap();
        let trio = ["rebenok", "mama", "papa"]
            .map(|name| source.iter().find(|p| p.name == name).unwrap().clone());
        for (method, expected) in [(Method::CKA, 7.982e-15), (Method::CAA, 7.869e-25)] {
            let report = calculate(pop, &trio, method, false, true, 2).unwrap();
            check(report.direct, expected);
            assert!(report.rows.iter().all(|row| !row.mutation));
        }
    }

    #[test]
    fn mutation_choice_and_missing_loci() {
        let mut pop = catalog().unwrap().remove(0);
        pop.loci
            .retain(|marker| marker.enabled && marker.alleles.len() >= 3);
        pop.loci.truncate(3);
        pop.loci[0].mutation = 0.002;
        pop.loci[2].aliases.push("Alias".into());
        let child = Profile {
            id: "1".into(),
            name: "Ребёнок".into(),
            kind: 3,
            loci: pop
                .loci
                .iter()
                .map(|m| Locus {
                    name: m.name.clone(),
                    alleles: m.alleles.keys().take(2).cloned().collect(),
                    run: String::new(),
                    panel: String::new(),
                })
                .collect(),
        };
        let mut parent = child.clone();
        parent.id = "2".into();
        parent.name = "Родитель".into();
        parent.loci[0].alleles = vec![pop.loci[0].alleles.keys().nth(2).unwrap().clone()];
        parent.loci[2].alleles.clear();
        let mut profiles = [child, parent];
        profiles[0].loci[2].name = "Alias".into();
        assert!(calculate(&pop, &profiles, Method::CA, true, true, 0).is_err());
        let p = calculate(&pop, &profiles, Method::CA, false, true, 1).unwrap();
        assert_eq!(p.rows[0].mutation_rate, Some(0.002));
        check(
            p.rows[0].direct,
            hit(p.rows[0].frequencies.iter().sum()) * 0.002,
        );
        let mut lr = calculate(&pop, &profiles, Method::CA, true, true, 1).unwrap();
        assert_eq!(lr.skipped, [pop.loci[2].name.clone()]);
        assert_eq!(lr.rows.len(), 2);
        let expected = (lr.rows[1].direct, lr.rows[1].reverse);
        lr.exclude_mutations().unwrap();
        assert_eq!(lr.excluded, [pop.loci[0].name.clone()]);
        assert_eq!((lr.direct, lr.reverse), expected);
        assert_eq!(lr.lr, expected.0 / expected.1);
        profiles[1].loci[1].alleles.clear();
        let mut lr = calculate(&pop, &profiles, Method::CA, true, true, 1).unwrap();
        assert!(lr.exclude_mutations().is_err());
    }
    #[test]
    fn original_mixtures() {
        let pop = &catalog().unwrap()[0];
        let two = parse_profiles(
            include_bytes!("../tests/fixtures/Blend/Smes 2x Genotypes Table.txt").to_vec(),
        )
        .unwrap();
        let three = parse_profiles(
            include_bytes!("../tests/fixtures/Blend/GE-291 Genotypes Table.txt").to_vec(),
        )
        .unwrap();
        for (m, source, n, expected) in [
            (Method::AA, &two, 2, 4.298e-41),
            (Method::KA, &two, 2, 1.221e-26),
            (Method::AU, &two, 1, 2.841e14),
            (Method::AAA, &three, 3, 2.653e-47),
            (Method::KAA, &three, 3, 1.733e-35),
            (Method::KAU, &three, 2, 2.083e14),
            (Method::AUU, &three, 1, 6.531e11),
            (Method::AAU, &three, 2, 1.360e26),
        ] {
            let profiles = ["smes", "Face-1", "Face-2", "Face-3"][..=n]
                .iter()
                .map(|name| {
                    source
                        .iter()
                        .find(|p| p.name.eq_ignore_ascii_case(name))
                        .unwrap()
                        .clone()
                })
                .collect::<Vec<_>>();
            let lr = matches!(m, Method::AU | Method::KAU | Method::AUU | Method::AAU);
            let result =
                calculate(pop, &profiles, m, lr, true, 2).unwrap_or_else(|e| panic!("{m:?}: {e}"));
            check(if lr { result.lr } else { result.direct }, expected);
            if !lr {
                let result = calculate(pop, &profiles, m, true, true, 2).unwrap();
                check(result.direct, 1.);
                check(result.reverse, expected);
                check(result.lr, 1. / expected);
            }
        }
    }
}
