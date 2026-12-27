use super::{hit, kinship, pair, Method};
use crate::model::{Locus, Marker, Result};

pub fn roles(method: Method) -> (usize, bool) {
    match method {
        Method::CCA => (3, false),
        Method::CCKA | Method::CCAA | Method::CCCA => (4, false),
        Method::CCCKA | Method::CCCAA => (5, false),
        _ => unreachable!("Метод для нескольких детей"),
    }
}

type Genotype<'a> = Vec<&'a str>;

fn gt(a: f64, b: f64) -> f64 {
    2. * a * b
}

fn union<'a>(children: &[Genotype<'a>]) -> Vec<&'a str> {
    let mut alleles: Vec<_> = children.iter().flatten().copied().collect();
    alleles.sort_unstable();
    alleles.dedup();
    alleles
}

fn two_children(
    children: &[Genotype<'_>],
    parents: &[Genotype<'_>],
    known: bool,
    lr: bool,
    freq: impl Fn(&str) -> f64,
) -> Result<(f64, f64)> {
    let (a, b) = if children[0].len() <= children[1].len() {
        (&children[0], &children[1])
    } else {
        (&children[1], &children[0])
    };
    let parent = &parents[0];
    let shared = a.iter().find(|x| b.contains(x));
    let p = |x: &str, y: &str| gt(freq(x), freq(y));
    let difference = || {
        union(children)
            .into_iter()
            .filter(|x| !parent.contains(x))
            .collect::<Vec<_>>()
    };
    let missing_pair = || match difference().as_slice() {
        [x, y] => Ok(p(x, y)),
        _ => Err("Невозможно определить два недостающих аллеля"),
    };
    let (direct, reverse) = match (a.as_slice(), b.as_slice(), shared) {
        ([x], [y], None) => {
            let g = p(x, y);
            (g, g * g)
        }
        ([x], [y, z], None) => {
            let first = p(x, y);
            let second = p(x, z);
            let d = if known {
                let inherited = b
                    .iter()
                    .find(|v| parents[1].contains(v))
                    .ok_or("Нет общего аллеля")?;
                p(x, inherited)
            } else if lr {
                let other = b
                    .iter()
                    .find(|v| !parent.contains(v))
                    .ok_or("Нет недостающего аллеля")?;
                p(x, other)
            } else {
                first + second
            };
            (d, 2. * first * second)
        }
        ([x], [y, z], Some(_)) => {
            let common = hit(freq(x));
            let g = p(y, z);
            let d = if (lr || known) && parent != b {
                g
            } else {
                common
            };
            (d, 2. * common * g - g * g)
        }
        ([x, y], [z, w], None) => {
            let d = if known || lr {
                missing_pair()?
            } else {
                gt(freq(x) + freq(y), freq(z) + freq(w))
            };
            (d, 4. * p(x, y) * p(z, w))
        }
        ([x, y], [z, w], Some(&shared)) => {
            let common = hit(freq(shared));
            let diff = p(
                if *x == shared { y } else { x },
                if *z == shared { w } else { z },
            );
            let (g1, g2) = (p(x, y), p(z, w));
            let d = if !known && !lr {
                common + diff
            } else if parent == a {
                diff + g2
            } else if parent == b {
                diff + g1
            } else if parent.contains(&shared) {
                diff
            } else {
                common
            };
            (d, 2. * (common * diff + g1 * g2))
        }
        _ => return Err("Не удалось определить сочетание генотипов".into()),
    };
    Ok((direct, reverse))
}

fn three_children(
    children: &[Genotype<'_>],
    parents: &[Genotype<'_>],
    known: bool,
    lr: bool,
    freq: impl Fn(&str) -> f64,
) -> Result<(f64, f64)> {
    let all = union(children);
    let homo: Vec<_> = children
        .iter()
        .filter(|g| g.len() == 1)
        .map(|g| g[0])
        .collect();
    let parent = &parents[0];
    let p = |x: &str, y: &str| gt(freq(x), freq(y));
    let genotype = |g: &Genotype<'_>| match g.as_slice() {
        [x, y] => Ok(p(x, y)),
        _ => Err("Для расчёта нужны два разных аллеля"),
    };
    let missing = || {
        all.iter()
            .copied()
            .filter(|x| !parent.contains(x))
            .collect::<Vec<_>>()
    };
    if known && (!homo.is_empty() || all.len() == 4) {
        return Ok((genotype(&parents[1])?, 1.));
    }
    match homo.as_slice() {
        [a, b] => {
            let g = p(a, b);
            return Ok((g, g * g));
        }
        [a] => {
            let different: Vec<_> = all.iter().filter(|x| *x != a).copied().collect();
            let [b, c] = different.as_slice() else {
                return Err("Несовместимые генотипы трёх детей".into());
            };
            let direct = if lr {
                let missing = missing();
                p(a, missing.first().ok_or("Нет недостающего аллеля")?)
            } else if children.iter().all(|g| g.contains(a)) {
                hit(freq(a))
            } else {
                let other = children
                    .iter()
                    .find(|g| !g.contains(a))
                    .ok_or("Нет второго генотипа")?;
                gt(freq(a), other.iter().map(|x| freq(x)).sum())
            };
            return Ok((direct, 2. * p(a, b) * p(a, c)));
        }
        _ => {}
    }
    if all.len() == 3 {
        let g = children
            .iter()
            .map(genotype)
            .collect::<std::result::Result<Vec<_>, _>>()?;
        let direct = if known || lr {
            children
                .iter()
                .zip(&g)
                .filter(|(child, _)| *child != parent)
                .map(|(_, x)| *x)
                .sum()
        } else if let Some(shared) = all.iter().find(|x| children.iter().all(|g| g.contains(x))) {
            hit(freq(shared))
        } else {
            g.iter().sum()
        };
        return Ok((direct, 2. * (g[0] * g[1] + g[0] * g[2] + g[1] * g[2])));
    }
    if all.len() == 4 {
        if parents.len() == 2 {
            return Ok((0., 2. * genotype(parent)? * genotype(&parents[1])?));
        }
        let [a, b, c, d] = all.as_slice() else {
            unreachable!()
        };
        let direct = if lr {
            let missing = missing();
            let [x, y] = missing.as_slice() else {
                return Err("Нет двух недостающих аллелей".into());
            };
            p(x, y)
        } else {
            let shared = all
                .iter()
                .find(|x| children.iter().filter(|g| g.contains(x)).count() == 2)
                .ok_or("Не найден общий аллель")?;
            let other = children
                .iter()
                .find(|g| !g.contains(shared))
                .ok_or("Нет второго генотипа")?;
            let diff: Vec<_> = children
                .iter()
                .filter(|g| g.contains(shared))
                .flatten()
                .filter(|x| *x != shared)
                .copied()
                .collect();
            gt(freq(shared), other.iter().map(|x| freq(x)).sum()) + p(diff[0], diff[1])
        };
        return Ok((direct, 2. * p(a, d) * p(b, c)));
    }
    Err("Несовместимые генотипы трёх детей".into())
}

pub fn calculate(
    method: Method,
    loci: &[&Locus],
    marker: &Marker,
    minimum: bool,
    lr: bool,
) -> Result<(f64, f64, bool)> {
    let count = if matches!(method, Method::CCA | Method::CCKA | Method::CCAA) {
        2
    } else {
        3
    };
    let known = matches!(method, Method::CCKA | Method::CCCKA);
    let single_parent = matches!(method, Method::CCA | Method::CCCA);
    if lr && !single_parent {
        return Err("Этот метод поддерживает только вероятность случайного совпадения".into());
    }
    let mut genotypes = Vec::new();
    for locus in loci {
        let mut genotype: Genotype<'_> = locus.alleles.iter().map(String::as_str).collect();
        genotype.sort_unstable();
        genotype.dedup();
        if genotype.is_empty() || genotype.len() > 2 {
            return Err("В расчёте родства нужен индивидуальный профиль".into());
        }
        if let Some(allele) = genotype.iter().find(|x| !marker.alleles.contains_key(**x)) {
            return Err(format!("Неизвестный аллель {allele}"));
        }
        genotypes.push(genotype);
    }
    let (children, parents) = genotypes.split_at(count);
    if method == Method::CCCA {
        let alleles = union(&genotypes);
        let homozygous = genotypes.iter().filter(|g| g.len() == 1).count();
        if alleles.len() > 4 || (alleles.len() == 4 && homozygous != 0) {
            return Err("Слишком много разных аллелей для указанных генотипов".into());
        }
        if alleles.len() == 4 && children.contains(&parents[0]) {
            return Err(
                "При четырёх разных аллелях генотип родителя совпадает с генотипом ребёнка".into(),
            );
        }
    }
    let mut distinct = children.to_vec();
    distinct.sort_unstable();
    distinct.dedup();
    for child in &distinct {
        if parents
            .iter()
            .any(|parent| !parent.iter().any(|a| child.contains(a)))
        {
            return Err("У ребёнка нет общего аллеля с родителем".into());
        }
        if !single_parent && child.iter().any(|a| !parents.iter().any(|p| p.contains(a))) {
            return Err("Аллели ребёнка отсутствуют у обоих родителей".into());
        }
    }
    let freq = |a: &str| {
        let value = marker.alleles[a].value;
        if minimum {
            value.max(marker.minimum)
        } else {
            value
        }
    };
    if distinct.len() == 1 {
        let child = &loci[0];
        let f: Vec<_> = child.alleles.iter().map(|a| freq(a)).collect();
        if single_parent {
            return kinship(Method::CA, &[child, loci[count]], &f, lr, marker.mutation);
        }
        if known {
            return kinship(
                Method::CKA,
                &[child, loci[count], loci[count + 1]],
                &f,
                false,
                marker.mutation,
            );
        }
        return Ok((pair(&f), 1., false));
    }
    let (direct, reverse) = if distinct.len() == 2 {
        two_children(&distinct, parents, known, lr, freq)?
    } else {
        three_children(&distinct, parents, known, lr, freq)?
    };
    if lr {
        Ok((direct, reverse, false))
    } else if single_parent || known {
        Ok((direct, 1., false))
    } else {
        Ok((reverse, 1., false))
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::{files::parse_profiles, model::catalog};

    #[test]
    fn three_children_incompatible_genotypes() {
        let mut pop = catalog().unwrap().remove(0);
        pop.loci.retain(|m| m.enabled && m.alleles.len() >= 5);
        pop.loci.truncate(1);
        let marker = &pop.loci[0];
        let alleles = marker.alleles.keys().take(5).collect::<Vec<_>>();
        let calculate = |genotypes: [&[usize]; 4]| {
            let profiles = genotypes
                .iter()
                .enumerate()
                .map(|(i, genotype)| crate::model::Profile {
                    id: i.to_string(),
                    name: i.to_string(),
                    kind: 3,
                    loci: vec![Locus {
                        name: marker.name.clone(),
                        alleles: genotype.iter().map(|&a| alleles[a].clone()).collect(),
                        run: String::new(),
                        panel: String::new(),
                    }],
                })
                .collect::<Vec<_>>();
            super::super::calculate(&pop, &profiles, Method::CCCA, false, true, 2)
        };
        assert!(calculate([&[0, 1], &[0, 2], &[0, 3], &[0, 4]]).is_err());
        assert!(calculate([&[0], &[0, 1], &[0, 2], &[0, 3]]).is_err());
        assert!(calculate([&[0, 1], &[0, 2], &[1, 3], &[0, 1]]).is_err());
        assert!(calculate([&[0, 1], &[0, 2], &[1, 3], &[0, 3]]).is_ok());
    }

    #[test]
    fn original_parent_cases() {
        let catalog = catalog().unwrap();
        let pop = &catalog[0];
        let first = parse_profiles(
            include_bytes!(
                "../tests/fixtures/Relative/1-2-3_детей_и_1_предполагаемый_родитель.mgc"
            )
            .to_vec(),
        )
        .unwrap();
        let second = parse_profiles(include_bytes!("../tests/fixtures/Relative/Двое детей, один известный и один предпалогаемый родитель.mgc").to_vec()).unwrap();
        let third = parse_profiles(include_bytes!("../tests/fixtures/Relative/Трое детей один известный и один предполагаемый родитель.mgc").to_vec()).unwrap();
        for (method, source, order, p, lr) in [
            (
                Method::CCA,
                &first,
                vec![0, 1, 2],
                1.408e-29,
                Some(1.386e34),
            ),
            (Method::CCKA, &second, vec![0, 1, 2, 3], 1.112e-22, None),
            (Method::CCAA, &third, vec![0, 1, 2, 3], 5.541e-64, None),
            (
                Method::CCCA,
                &third,
                vec![0, 1, 4, 3],
                8.006e-29,
                Some(1.433e32),
            ),
            (Method::CCCKA, &third, vec![0, 1, 4, 2, 3], 7.699e-37, None),
            (Method::CCCAA, &third, vec![0, 1, 4, 2, 3], 1.385e-70, None),
        ] {
            let mut profiles = order.iter().map(|i| source[*i].clone()).collect::<Vec<_>>();
            for _ in 0..2 {
                let result = super::super::calculate(pop, &profiles, method, false, true, 2)
                    .unwrap_or_else(|e| panic!("{method:?}: {e}"));
                assert!(
                    (result.direct / p - 1.).abs() < 0.0005,
                    "{method:?}: {} != {p}",
                    result.direct
                );
                if let Some(expected) = lr {
                    let result = super::super::calculate(pop, &profiles, method, true, true, 2)
                        .unwrap_or_else(|e| panic!("{method:?}: {e}"));
                    let (direct, reverse) = if method == Method::CCA {
                        (1.794e-44, 1.294e-78)
                    } else {
                        (1.984e-38, 1.385e-70)
                    };
                    assert!((result.direct / direct - 1.).abs() < 0.0005);
                    assert!((result.reverse / reverse - 1.).abs() < 0.0005);
                    assert!(
                        (result.lr / expected - 1.).abs() < 0.0005,
                        "{method:?}: {} != {expected}",
                        result.lr
                    );
                }
                profiles.swap(0, 1);
            }
        }
    }
}
