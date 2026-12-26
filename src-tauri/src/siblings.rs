use super::{hit, pair, relatives, Method};
use crate::model::{Locus, Marker, Result};

pub fn roles(_: Method) -> (usize, bool) {
    (3, true)
}

fn overlaps(a: &[String], b: &[String]) -> bool {
    a.iter().any(|name| b.contains(name))
}

fn equal(a: &[String], b: &[String]) -> bool {
    a.len() == b.len() && a.iter().all(|name| b.contains(name))
}

fn distinct<'a>(a: &'a [String], b: &[String]) -> Option<&'a String> {
    a.iter().find(|name| !b.contains(name))
}

fn gt(a: f64, b: f64) -> f64 {
    2. * a * b
}

// CAS uses the tested person's genotype, the parent and then the sibling.
fn with_parent(loci: &[&Locus], freq: &impl Fn(&String) -> f64) -> Option<f64> {
    let child = &loci[0].alleles;
    let parent = &loci[1].alleles;
    let sibling = &loci[2].alleles;
    let common = child.iter().find(|a| parent.contains(a))?;
    let a = freq(common);
    if child.len() == 1 {
        if !overlaps(parent, sibling) {
            return None;
        }
        if equal(child, sibling) {
            return Some(1.);
        }
        if equal(parent, sibling) {
            return Some(hit(a) / hit(a + freq(distinct(parent, child)?)));
        }
        let c = freq(distinct(sibling, parent)?);
        return Some(gt(a, c) / hit(c));
    }
    if equal(child, sibling) {
        return Some(1.);
    }
    if equal(child, parent) {
        if !overlaps(parent, sibling) {
            return None;
        }
        if sibling.len() == 1 || equal(parent, sibling) {
            return Some(1.);
        }
        let c = freq(distinct(sibling, parent)?);
        return Some((gt(freq(&child[0]), c) + gt(freq(&child[1]), c)) / hit(c));
    }
    let b = freq(distinct(child, parent)?);
    if sibling.len() == 1 && sibling.contains(common) {
        return Some(gt(a, b) / hit(a));
    }
    if parent.len() == 1 {
        if !sibling.contains(common) {
            return None;
        }
        let c = freq(distinct(sibling, parent)?);
        return Some(gt(b, c) / hit(c));
    }
    let other = distinct(parent, child)?;
    let c = freq(other);
    if equal(parent, sibling) {
        return Some((gt(a, b) + gt(b, c)) / hit(a + c));
    }
    if sibling.len() == 1 && sibling.contains(other) {
        return Some(gt(b, c) / hit(c));
    }
    if sibling.contains(other) && sibling.contains(distinct(child, parent)?) {
        return Some(1.);
    }
    if sibling.contains(common) || !overlaps(sibling, child) {
        let d = freq(distinct(sibling, parent)?);
        return Some(gt(b, d) / hit(d));
    }
    None
}

fn two_siblings(loci: &[&Locus], freq: &impl Fn(&String) -> f64) -> Option<f64> {
    let child = &loci[0].alleles;
    let mut first = &loci[1].alleles;
    let mut second = &loci[2].alleles;
    if first.len() > second.len() {
        std::mem::swap(&mut first, &mut second);
    }
    let index = usize::from(
        child.len() == 2 && child[0].parse::<f64>().ok()? > child[1].parse::<f64>().ok()?,
    );
    let a = freq(&child[index]);
    let shared = first.iter().find(|name| second.contains(name));
    if child.len() == 1 {
        if (first.len() == 1 && equal(child, first)) || (second.len() == 1 && equal(child, second))
        {
            return Some(1.);
        }
        let common = shared?;
        let b = freq(common);
        if first.len() == 1 {
            return Some(gt(a, b) / (2. * hit(b)));
        }
        if child.contains(common) {
            let b = freq(distinct(first, second)?);
            let c = freq(distinct(second, first)?);
            let numerator = gt(a, b) * gt(a, c);
            return Some(numerator / (hit(a) * gt(b, c) + numerator));
        }
        let c = freq(
            first
                .iter()
                .chain(second)
                .find(|name| *name != common && !child.contains(name))?,
        );
        return Some(gt(a, b) * gt(a, c) / (hit(b) * gt(a, c) + gt(a, b) * gt(b, c)));
    }
    if equal(child, first) || equal(child, second) {
        return Some(1.);
    }
    let b = freq(&child[1 - index]);
    let ab = gt(a, b);
    let first_matches = overlaps(child, first);
    let second_matches = overlaps(child, second);
    if !first_matches && !second_matches {
        return None;
    }
    if first.len() == 1 {
        if first_matches {
            return if shared.is_some() {
                Some(ab / (2. * hit(freq(&first[0]))))
            } else {
                second_matches.then_some(1.)
            };
        }
        let c = freq(shared?);
        return Some(gt(b, c) / hit(c));
    }
    if first_matches && second_matches {
        if let Some(common) = shared {
            let c = freq(common);
            let ac = gt(a, c);
            let bc = gt(b, c);
            // CSS_LR repeats the first product in its numerator.
            return Some((2. * ab * ac + ac * bc) / (hit(c) * ab + ac * bc));
        }
        return Some(0.5);
    }
    shared?;
    let other = if first_matches { second } else { first };
    let i = usize::from(other[0].parse::<f64>().ok()? > other[1].parse::<f64>().ok()?);
    let c = freq(&other[i]);
    let d = freq(&other[1 - i]);
    Some(gt(a, d) * gt(b, c) / (hit(c) * gt(a, d) + gt(a, c) * gt(c, d)))
}

pub fn calculate(
    method: Method,
    loci: &[&Locus],
    marker: &Marker,
    minimum: bool,
    lr: bool,
) -> Result<(f64, f64, bool)> {
    if !lr || loci.len() != 3 || loci.iter().any(|l| !(1..=2).contains(&l.alleles.len())) {
        return Err("Для расчёта LR нужны три индивидуальных профиля".into());
    }
    let freq = |name: &String| {
        let p = marker.alleles.get(name).map_or(1., |a| a.value);
        if minimum {
            p.max(marker.minimum)
        } else {
            p
        }
    };
    let child = loci[0].alleles.iter().map(freq).collect::<Vec<_>>();
    let direct = match method {
        Method::CAS => with_parent(loci, &freq),
        Method::CSS if equal(&loci[1].alleles, &loci[2].alleles) => {
            let other = loci[1].alleles.iter().map(freq).collect::<Vec<_>>();
            Some(relatives(Method::CS, loci, &child, &other))
        }
        Method::CSS => two_siblings(loci, &freq),
        _ => return Err("Неизвестный метод".into()),
    };
    // RC.DirectZero marks a discordant locus and excludes it from both products.
    Ok(direct.map_or((1., 1., true), |p| (p, pair(&child), false)))
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::{files::parse_profiles, model::catalog};

    #[test]
    fn sibling_fixtures() {
        let populations = catalog().unwrap();
        let pop = &populations[0];
        let mut cas = parse_profiles(include_bytes!("../../LiteGLTests/Relative/Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель__предполагаемый_брат_сестра_.mgc").to_vec()).unwrap();
        cas.swap(0, 2);
        let mut css = parse_profiles(include_bytes!("../../LiteGLTests/Relative/Проект_для_GL__проверяемое_лицо_и_два_предполагаемых_брата__сестры__.mgc").to_vec()).unwrap();
        for (method, profiles, expected) in [
            (Method::CAS, &cas, [6.287e-23, 3.787e-58, 1.660e35]),
            (Method::CSS, &css, [3.969e-9, 4.288e-22, 9.257e12]),
        ] {
            let report = super::super::calculate(pop, profiles, method, true, true, 2).unwrap();
            for (value, target) in [report.direct, report.reverse, report.lr]
                .into_iter()
                .zip(expected)
            {
                assert!(
                    (value / target - 1.).abs() < 0.0005,
                    "{method:?}: {value} vs {target}"
                );
            }
            if method == Method::CSS {
                let mutations = report
                    .rows
                    .iter()
                    .filter(|r| r.mutation)
                    .map(|r| r.marker.as_str())
                    .collect::<Vec<_>>();
                assert_eq!(mutations, ["D13S317", "D16S539"]);
            }
        }
        css.swap(1, 2);
        let report = super::super::calculate(pop, &css, Method::CSS, true, true, 2).unwrap();
        assert!((report.lr / 9.257e12 - 1.).abs() < 0.0005);
    }
}
