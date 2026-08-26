interface DetailValue {
  value?: unknown
}

interface CheckedDetail extends DetailValue {
  checked?: unknown
}

interface WechatPhoneDetail {
  code?: unknown
  encryptedData?: unknown
  errMsg?: unknown
  errno?: unknown
  iv?: unknown
}

interface WechatPhoneEvent {
  detail?: unknown
}

interface NativeInputEvent {
  detail?: unknown
  target?: unknown
  currentTarget?: unknown
}

function isObject(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function readStringValue(value: unknown): string | undefined {
  if (!isObject(value)) {
    return undefined
  }
  const next = (value as DetailValue).value
  return typeof next === 'string' ? next : undefined
}

export function readStringDetail(detail: unknown): string {
  const event = isObject(detail) ? detail as NativeInputEvent : undefined
  const candidates = [
    detail,
    event?.detail,
    event?.target,
    event?.currentTarget,
  ]
  for (const candidate of candidates) {
    const value = readStringValue(candidate)
    if (value !== undefined) {
      return value
    }
  }
  return ''
}

export function summarizeStringInputDetail(detail: unknown): Record<string, unknown> {
  const event = isObject(detail) ? detail as NativeInputEvent & DetailValue : undefined
  const nestedDetail = event && isObject(event.detail) ? event.detail : undefined
  const target = event && isObject(event.target) ? event.target : undefined
  const currentTarget = event && isObject(event.currentTarget) ? event.currentTarget : undefined
  const stringLength = (value: unknown): number | null => (
    typeof value === 'string' ? value.length : null
  )
  return {
    shape: event ? 'object' : typeof detail,
    keys: event ? Object.keys(event).slice(0, 12) : [],
    directValueLength: stringLength(event?.value),
    detailKeys: nestedDetail ? Object.keys(nestedDetail).slice(0, 12) : [],
    detailValueLength: stringLength(nestedDetail && (nestedDetail as DetailValue).value),
    targetKeys: target ? Object.keys(target).slice(0, 12) : [],
    targetValueLength: stringLength((target as DetailValue | undefined)?.value),
    currentTargetValueLength: stringLength((currentTarget as DetailValue | undefined)?.value),
  }
}

export function readWechatPhoneCodeDetail(detail: unknown): {
  code: string
  error: string
} {
  const eventDetail = isObject(detail)
    && isObject((detail as WechatPhoneEvent).detail)
    ? (detail as WechatPhoneEvent).detail
    : detail
  if (!isObject(eventDetail)) {
    return { code: '', error: '未获取到微信手机号授权，请重新点击' }
  }

  const phoneDetail = eventDetail as WechatPhoneDetail
  const code = typeof phoneDetail.code === 'string' ? phoneDetail.code.trim() : ''
  if (code) {
    return { code, error: '' }
  }

  const errorText = typeof phoneDetail.errMsg === 'string'
    ? phoneDetail.errMsg.toLowerCase()
    : ''
  const isDenied = errorText.includes('deny')
    || errorText.includes('cancel')
    || phoneDetail.errno === 104

  return {
    code: '',
    error: isDenied
      ? '需要授权微信手机号后才能登录'
      : '未获取到微信手机号授权，请重新点击',
  }
}

export interface WechatPhoneCodeDiagnostic {
  shape: 'wrapped' | 'direct' | 'invalid'
  wrapperKeys: string[]
  payloadKeys: string[]
  hasCode: boolean
  codeLength: number
  errMsg: string
  errno: number | string | null
  hasLegacyEncryptedPayload: boolean
}

export function summarizeWechatPhoneCodeDetail(detail: unknown): WechatPhoneCodeDiagnostic {
  const wrapper = isObject(detail) ? detail : null
  const nestedDetail = wrapper && isObject((wrapper as WechatPhoneEvent).detail)
    ? (wrapper as WechatPhoneEvent).detail
    : null
  const payload = nestedDetail || wrapper
  const phoneDetail = payload as WechatPhoneDetail | null
  const code = phoneDetail && typeof phoneDetail.code === 'string'
    ? phoneDetail.code.trim()
    : ''
  const errMsg = phoneDetail && typeof phoneDetail.errMsg === 'string'
    ? phoneDetail.errMsg.slice(0, 200)
    : ''
  const errno = phoneDetail
    && (typeof phoneDetail.errno === 'number' || typeof phoneDetail.errno === 'string')
    ? phoneDetail.errno
    : null

  return {
    shape: nestedDetail ? 'wrapped' : wrapper ? 'direct' : 'invalid',
    wrapperKeys: wrapper ? Object.keys(wrapper) : [],
    payloadKeys: payload ? Object.keys(payload) : [],
    hasCode: Boolean(code),
    codeLength: code.length,
    errMsg,
    errno,
    hasLegacyEncryptedPayload: Boolean(
      phoneDetail
      && (typeof phoneDetail.encryptedData === 'string' || typeof phoneDetail.iv === 'string'),
    ),
  }
}

export function readStringArrayDetail(detail: unknown): string[] {
  if (!isObject(detail)) {
    return []
  }
  const value = (detail as DetailValue).value
  return Array.isArray(value)
    ? value.filter((item): item is string => typeof item === 'string')
    : []
}

export function readPickerValueDetail(detail: unknown): string {
  if (!isObject(detail)) {
    return ''
  }
  const value = (detail as DetailValue).value
  if (Array.isArray(value)) {
    const first = value[0]
    return typeof first === 'string' ? first : ''
  }
  return typeof value === 'string' ? value : ''
}

export function readBooleanDetail(detail: unknown): boolean {
  if (!isObject(detail)) {
    return typeof detail === 'boolean' ? detail : false
  }
  const checkedDetail = detail as CheckedDetail
  if ('checked' in checkedDetail) {
    return Boolean(checkedDetail.checked)
  }
  return Boolean(checkedDetail.value)
}

export function readPatchDetail<T extends object>(detail: unknown): Partial<T> {
  return isObject(detail) ? detail as Partial<T> : {}
}
