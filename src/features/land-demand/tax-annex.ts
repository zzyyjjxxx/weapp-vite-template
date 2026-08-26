export interface TaxAnnexUploadFile {
  url: string
  name: string
  size?: number
  status: 'done'
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

export function storedTaxAnnexFile(value: string): TaxAnnexUploadFile[] {
  if (!value) {
    return []
  }

  const name = value.split(/[\\/]/).pop() || '完税证明'
  return [{ url: value, name, status: 'done' }]
}

export function readSelectedTaxAnnex(detail: unknown): TaxAnnexUploadFile | undefined {
  const wrappedDetail = isRecord(detail) ? detail['detail'] : undefined
  const payload = isRecord(wrappedDetail)
    ? wrappedDetail
    : detail
  if (!isRecord(payload) || !Array.isArray(payload.files)) {
    return undefined
  }

  const file = payload.files[payload.files.length - 1]
  if (!isRecord(file)) {
    return undefined
  }

  const url = typeof file.url === 'string'
    ? file.url
    : typeof file.path === 'string' ? file.path : ''
  if (!url) {
    return undefined
  }

  return {
    url,
    name: typeof file.name === 'string' && file.name ? file.name : '完税证明',
    size: typeof file.size === 'number' ? file.size : undefined,
    status: 'done',
  }
}
