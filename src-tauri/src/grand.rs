use super::{hit, pair, Method};
use crate::model::*;

pub fn roles(method: Method) -> (usize, bool) {
    match method {
        Method::CAG | Method::CGG => (3, true),
        Method::CAGG => (4, true),
        Method::CGV => (3, false),
        Method::CKGV => (4, false),
        _ => unreachable!(),
    }
}

fn intersects(first: &[String], second: &[String]) -> bool {
    first.iter().any(|a| second.contains(a))
}

fn identical(first: &[String], second: &[String]) -> bool {
    first.len() == second.len() && first.iter().all(|a| second.contains(a))
}

pub fn calculate(
    method: Method,
    loci: &[&Locus],
    marker: &Marker,
    minimum: bool,
    lr: bool,
) -> Result<(f64, f64, bool)> {
    use Method::*;
    if lr != roles(method).1 {
        return Err("Для этого метода выбран неподдерживаемый тип расчёта".into());
    }
    let frequency = |a: &String| -> Result<f64> {
        let value = marker
            .alleles
            .get(a)
            .ok_or_else(|| format!("{}: неизвестный аллель {a}", marker.name))?
            .value;
        Ok(if minimum {
            value.max(marker.minimum)
        } else {
            value
        })
    };
    let child = &loci[0].alleles;
    let first = &loci[1].alleles;
    let second = &loci[2].alleles;
    let f = child.iter().map(frequency).collect::<Result<Vec<_>>>()?;
    let reverse = pair(&f);
    // A neutral row is the original DirectZero convention for an excluded locus.
    let excluded = (1., 1., true);
    match method {
        CAG | CAGG => {
            let mutation = !intersects(child, first);
            let required = if child.len() == 1 || identical(child, first) {
                &child[..]
            } else {
                let i = child.iter().position(|a| !first.contains(a)).unwrap();
                &child[i..=i]
            };
            let grandparents = &loci[2..];
            let matching = grandparents
                .iter()
                .filter(|l| intersects(required, &l.alleles))
                .count();
            let certain = grandparents
                .iter()
                .any(|l| l.alleles.iter().all(|a| required.contains(a)));
            let direct = if certain {
                1.
            } else if method == CAG {
                let total = required.iter().map(frequency).sum::<Result<f64>>()?;
                if matching == 1 {
                    (1. + total) / 2.
                } else {
                    total
                }
            } else {
                match matching {
                    2 => 0.75,
                    1 => 0.5,
                    _ => return Ok(excluded),
                }
            };
            Ok((direct, reverse, mutation))
        }
        CGG => Ok(grandparents(child, first, second, &f).map_or(excluded, |p| (p, reverse, false))),
        CGV | CKGV => {
            let (grand, tested) = if method == CGV {
                (first, second)
            } else {
                (second, &loci[3].alleles)
            };
            if !intersects(child, tested)
                || !intersects(grand, tested)
                || (method == CKGV && !intersects(child, first))
            {
                if method == CKGV {
                    return Ok(excluded);
                }
                return Err(format!(
                    "{}: несовместимые генотипы родителя и прародителя",
                    marker.name
                ));
            }
            let required = if method == CKGV && child.len() == 2 && !identical(child, first) {
                let i = child.iter().position(|a| !first.contains(a)).unwrap();
                &child[i..=i]
            } else {
                &child[..]
            };
            let shared = required
                .iter()
                .filter(|a| grand.contains(a))
                .collect::<Vec<_>>();
            let direct = if shared.len() == required.len() {
                hit(required.iter().map(frequency).sum::<Result<f64>>()?)
            } else if let Some(a) = shared.first() {
                let b = required.iter().find(|x| *x != *a).unwrap();
                let c = grand.iter().find(|x| *x != *a);
                let alternate = c.is_some_and(|x| tested.contains(x) && tested.contains(b));
                if method == CGV && !tested.contains(a) && !alternate {
                    return Err(format!(
                        "{}: родитель не содержит нужных аллелей",
                        marker.name
                    ));
                }
                hit(frequency(a)?)
                    + 2. * frequency(b)? * c.map(frequency).transpose()?.unwrap_or_default()
            } else {
                let a = required.iter().map(frequency).sum::<Result<f64>>()?;
                let b = grand.iter().map(frequency).sum::<Result<f64>>()?;
                2. * a * b
            };
            Ok((direct, 1., false))
        }
        _ => unreachable!(),
    }
}

fn grandparents(child: &[String], first: &[String], second: &[String], f: &[f64]) -> Option<f64> {
    let left = intersects(child, first);
    let right = intersects(child, second);
    if !left && !right {
        return None;
    }
    let homozygous = |allele: &String| {
        [first, second]
            .iter()
            .any(|l| l.len() == 1 && l.contains(allele))
    };
    if child.len() == 1 {
        let factor = if homozygous(&child[0]) {
            1.
        } else if left && right {
            0.75
        } else {
            0.5
        };
        return Some(factor * hit(f[0]));
    }
    let a = f[0];
    let b = f[1];
    let ab = 2. * a * b;
    if let Some(i) = child.iter().position(homozygous) {
        let other = &child[1 - i];
        if homozygous(other) {
            return Some(hit(a + b));
        }
        let p = hit(f[1 - i]);
        if first.contains(other) || second.contains(other) {
            return Some(p + 0.5 * hit(f[i]) - ab);
        }
        return Some(p);
    }
    if identical(child, first) || identical(child, second) {
        if identical(first, second) {
            return Some(0.75 * (hit(a) + hit(b)) - ab);
        }
        if intersects(first, second) {
            let i = usize::from(child[0].parse::<f64>().ok()? < child[1].parse::<f64>().ok()?);
            return Some(0.75 * hit(f[i]) + 0.5 * (hit(f[1 - i]) - ab));
        }
        return Some(0.5 * (hit(a) + hit(b)));
    }
    if identical(first, second) || !left || !right {
        let index = child
            .iter()
            .position(|x| !first.contains(x) && !second.contains(x))?;
        return Some(if left && right { 0.75 } else { 0.5 } * hit(f[index]));
    }
    Some(0.5 * (hit(a) + hit(b) - ab))
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::files::parse_profiles;

    fn check(method: Method, data: &[u8], order: &[usize], expected: f64, reverse: f64) {
        let profiles = parse_profiles(data.to_vec()).unwrap();
        let selected = order
            .iter()
            .map(|&i| profiles[i].clone())
            .collect::<Vec<_>>();
        let pop = &catalog().unwrap()[0];
        let report =
            super::super::calculate(pop, &selected, method, roles(method).1, true, 2).unwrap();
        for (result, expected) in [(report.direct, expected), (report.reverse, reverse)] {
            assert!(
                (result / expected - 1.).abs() < 0.0005,
                "{method:?}: {result:e} != {expected:e}"
            );
        }
    }

    #[test]
    fn grandparent_lr() {
        let cag = include_bytes!("../../LiteGLTests/Relative/Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель_и_предполагаемый_дедушка___бабушка_.mgc");
        check(Method::CAG, cag, &[0, 1, 2], 4.584e-4, 2.777e-17);
        check(Method::CAG, cag, &[0, 2, 1], 5.925e-4, 2.777e-17);
        check(Method::CAGG, include_bytes!("../../LiteGLTests/Relative/Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель__предполагаемый_дедушка_и_предполагаемая_бабушка_.mgc"), &[0,1,2,3], 5.273e-2, 2.777e-17);
        let cgg = include_bytes!("../../LiteGLTests/Relative/Проект_для_GL__проверяемое_лицо__предполагаемый_дедушка_и_предполагаемая_бабушка.mgc");
        check(Method::CGG, cgg, &[0, 2, 1], 2.790e-14, 1.693e-23);
        check(Method::CGG, cgg, &[0, 1, 2], 2.790e-14, 1.693e-23);
    }

    #[test]
    fn tested_parent() {
        check(
            Method::CGV,
            include_bytes!("../../LiteGLTests/Relative/Дочь_бабушка_мама_папа.mgc"),
            &[1, 3, 0],
            8.446e-6,
            1.,
        );
        check(Method::CKGV, include_bytes!("../../LiteGLTests/Relative/Проект_для_GL__проверяемое_лицо__известный_родитель__дедушка__бабушка__и_предполагаемый_родитель__.mgc"), &[0,1,2,3], 3.907e-21, 1.);
    }
}
