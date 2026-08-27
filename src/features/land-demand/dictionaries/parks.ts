export const PARK_OPTIONS = [
  { value: '宁波市', label: '宁波市' },
  { value: '海曙区', label: '海曙区' },
  { value: '江北区', label: '江北区' },
  { value: '北仑区', label: '北仑区' },
  { value: '镇海区', label: '镇海区' },
  { value: '鄞州区', label: '鄞州区' },
  { value: '奉化区', label: '奉化区' },
  { value: '象山县', label: '象山县' },
  { value: '宁海县', label: '宁海县' },
  { value: '高新区', label: '高新区' },
  { value: '余姚市', label: '余姚市' },
  { value: '慈溪市', label: '慈溪市' },
  { value: '前湾新区', label: '前湾新区' },
] as const

export const EXPECT_PARK_OPTIONS: typeof PARK_OPTIONS = PARK_OPTIONS

export const CITY_PARK = '宁波市'

const LEGACY_PARK_VALUES: Readonly<Record<string, string>> = {
  330200: '宁波市',
  330203: '海曙区',
  330205: '江北区',
  330206: '北仑区',
  330211: '镇海区',
  330212: '鄞州区',
  330213: '奉化区',
  330225: '象山县',
  330226: '宁海县',
  330262: '高新区',
  330281: '余姚市',
  330282: '慈溪市',
  3302821: '前湾新区',
}

export function normalizeParkValue(value: unknown): string {
  const text = typeof value === 'string'
    ? value.trim()
    : typeof value === 'number' && Number.isFinite(value)
      ? String(value)
      : ''
  return LEGACY_PARK_VALUES[text] ?? text
}

export function normalizeParkList(value: unknown): string[] {
  const values = Array.isArray(value)
    ? value
    : typeof value === 'string'
      ? value.split(',')
      : []
  return values.map(normalizeParkValue).filter(Boolean)
}
