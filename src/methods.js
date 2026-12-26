const child = 'Ребёнок'
const known = 'Известный родитель'
const assumed = 'Предполагаемый родитель'
const mix = 'Смесь'
const person = 'Предполагаемое лицо'
const reference = 'Известное лицо'
const children = [child + ' 1', child + ' 2', child + ' 3']
const grandparents = ['Дедушка или бабушка 1', 'Дедушка или бабушка 2']
const sibling = 'Предполагаемый брат или сестра'
const tested = 'Проверяемый родитель'

export const methods = {
  Direct: ['Прямое сравнение', ['Профиль']],
  CA: ['Ребёнок и один предполагаемый родитель', [child, assumed]],
  CKA: ['Ребёнок, известный и предполагаемый родители', [child, known, assumed]],
  CAA: ['Ребёнок и два предполагаемых родителя', [child, assumed + ' 1', assumed + ' 2']],
  CCA: ['Двое детей и предполагаемый родитель', [...children.slice(0,2), assumed]],
  CCKA: ['Двое детей, известный и предполагаемый родители', [...children.slice(0,2), known, assumed], false],
  CCAA: ['Двое детей и два предполагаемых родителя', [...children.slice(0,2), assumed+' 1', assumed+' 2'], false],
  CCCA: ['Трое детей и предполагаемый родитель', [...children, assumed]],
  CCCKA: ['Трое детей, известный и предполагаемый родители', [...children, known, assumed], false],
  CCCAA: ['Трое детей и два предполагаемых родителя', [...children, assumed+' 1', assumed+' 2'], false],
  CAS: ['Родитель и брат или сестра', ['Проверяемое лицо', assumed, sibling], true],
  CSS: ['Два брата или сестры', ['Проверяемое лицо', sibling+' 1', sibling+' 2'], true],
  CAG: ['Родитель и один прародитель', [child, assumed, 'Дедушка или бабушка'], true],
  CAGG: ['Родитель и два прародителя', [child, assumed, ...grandparents], true],
  CGG: ['Дедушка и бабушка', [child, ...grandparents], true],
  CGV: ['Прародитель и проверяемый родитель', [child, 'Дедушка или бабушка', tested], false],
  CKGV: ['Известный родитель, прародитель и проверяемый родитель', [child, known, 'Дедушка или бабушка', tested], false],
  CS: ['Брат или сестра', ['Проверяемое лицо', 'Предполагаемый брат или сестра'], true],
  CG: ['Дедушка или бабушка', ['Проверяемое лицо', 'Предполагаемый дедушка или бабушка'], true],
  AA: ['Два предполагаемых лица', [mix, person + ' 1', person + ' 2']],
  KA: ['Известное и предполагаемое лица', [mix, reference, person]],
  AU: ['Предполагаемое и неизвестное лица', [mix, person], true],
  AAA: ['Три предполагаемых лица', [mix, person + ' 1', person + ' 2', person + ' 3']],
  KAA: ['Известное и два предполагаемых лица', [mix, reference, person + ' 1', person + ' 2']],
  AAU: ['Два предполагаемых и одно неизвестное лицо', [mix, person + ' 1', person + ' 2'], true],
  KAU: ['Известное, предполагаемое и неизвестное лица', [mix, reference, person], true],
  AUU: ['Предполагаемое и два неизвестных лица', [mix, person], true]
}
export const groups = {
  'Родство': ['CA','CKA','CAA','CCA','CCKA','CCAA','CCCA','CCCKA','CCCAA','CS','CAS','CSS','CG','CGG','CAG','CAGG','CGV','CKGV'],
  'Смеси': ['Direct', 'AA', 'KA', 'AU', 'AAA', 'KAA', 'AAU', 'KAU', 'AUU']
}
export const format = n => n.toExponential(4).replace('.', ',')
