const child = 'Ребёнок'
const known = 'Известный родитель'
const assumed = 'Предполагаемый родитель'
const mix = 'Смесь'
const person = 'Предполагаемое лицо'
const reference = 'Известное лицо'

export const methods = {
  Direct: ['Прямое сравнение', ['Профиль']],
  CA: ['Ребёнок и один предполагаемый родитель', [child, assumed]],
  CKA: ['Ребёнок и известный родитель', [child, known, assumed]],
  CAA: ['Ребёнок и два предполагаемых родителя', [child, assumed + ' 1', assumed + ' 2']],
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
  'Родство': ['CA', 'CKA', 'CAA', 'CS', 'CG'],
  'Смеси': ['Direct', 'AA', 'KA', 'AU', 'AAA', 'KAA', 'AAU', 'KAU', 'AUU']
}
export const format = n => n.toExponential(4).replace('.', ',')
