export const LOCAL_API_ORIGIN = 'http://localhost:17163'
export const DEPLOYED_API_ORIGIN = 'http://183.134.232.143:8082/components/nx'

// `pnpm dev` uses the local Forguncy service. All generated build artifacts
// (including test and experience uploads) keep the deployed district routes.
const IS_LOCAL_DEVELOPMENT = import.meta.env.MODE === 'development'

function getDistrictBaseUrl(districtCode: string): string {
  return IS_LOCAL_DEVELOPMENT
    ? `${LOCAL_API_ORIGIN}/`
    : `${DEPLOYED_API_ORIGIN}/${districtCode}/`
}

/**
 * The selected district is part of the authenticated session's routing
 * context. Keep the API paths relative so every enterprise request uses the
 * same district prefix without duplicating endpoint URLs in repositories.
 */
export const DISTRICT_OPTIONS = [
  { label: '海曙区', value: 'hs', baseUrl: getDistrictBaseUrl('hs') },
  { label: '江北区', value: 'jb', baseUrl: getDistrictBaseUrl('jb') },
  { label: '北仑区', value: 'bl', baseUrl: getDistrictBaseUrl('bl') },
  { label: '镇海区', value: 'zh', baseUrl: getDistrictBaseUrl('zh') },
  { label: '鄞州区', value: 'yz', baseUrl: getDistrictBaseUrl('yz') },
  { label: '奉化区', value: 'fh', baseUrl: getDistrictBaseUrl('fh') },
  { label: '象山县', value: 'xs', baseUrl: getDistrictBaseUrl('xs') },
  { label: '宁海县', value: 'nh', baseUrl: getDistrictBaseUrl('nh') },
  { label: '高新区', value: 'gxq', baseUrl: getDistrictBaseUrl('gxq') },
  { label: '余姚市', value: 'yy', baseUrl: getDistrictBaseUrl('yy') },
  { label: '慈溪市', value: 'cx', baseUrl: getDistrictBaseUrl('cx') },
  { label: '前湾新区', value: 'qw', baseUrl: getDistrictBaseUrl('qw') },
] as const

export type DistrictCode = typeof DISTRICT_OPTIONS[number]['value']
export type DistrictOption = typeof DISTRICT_OPTIONS[number]

export const DEFAULT_DISTRICT_CODE: DistrictCode = 'yz'

let activeDistrictCode: DistrictCode = DEFAULT_DISTRICT_CODE

export function isDistrictCode(value: unknown): value is DistrictCode {
  return DISTRICT_OPTIONS.some(option => option.value === value)
}

export function getDistrictOption(code?: string): DistrictOption {
  return DISTRICT_OPTIONS.find(option => option.value === code)
    ?? DISTRICT_OPTIONS.find(option => option.value === DEFAULT_DISTRICT_CODE)!
}

export function getActiveDistrictCode(): DistrictCode {
  return activeDistrictCode
}

export function setActiveDistrictCode(code: string): DistrictCode {
  activeDistrictCode = getDistrictOption(code).value
  return activeDistrictCode
}

export function getApiBaseUrl(code?: string): string {
  return getDistrictOption(code).baseUrl
}

/**
 * Backwards-compatible default for callers that do not yet have a session
 * route. New HTTP requests should use `getApiBaseUrl` through the client.
 */
export const API_BASE_URL = getApiBaseUrl(DEFAULT_DISTRICT_CODE)
