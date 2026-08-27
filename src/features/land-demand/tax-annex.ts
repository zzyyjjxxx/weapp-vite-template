export interface TaxAnnexUploadFile {
  url: string
  name: string
  size?: number
  type?: string
  status: 'done'
}

export interface TaxAnnexGridConfig {
  column: number
  width: number
  height: number
}

export const TAX_ANNEX_GRID_COLUMN = 4
export const TAX_ANNEX_GRID_GUTTER = 16

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function unwrapDetail(detail: unknown): unknown {
  const wrappedDetail = isRecord(detail) ? detail.detail : undefined
  return isRecord(wrappedDetail) ? wrappedDetail : detail
}

function fileNameFromPath(value: string): string {
  const path = value.split(/[\\/]/).pop() || ''
  return path.split('?')[0] || '完税证明'
}

function normalizeFile(value: unknown): TaxAnnexUploadFile | undefined {
  const file = typeof value === 'string' ? { url: value } : value
  if (!isRecord(file)) {
    return undefined
  }

  const url = typeof file.url === 'string'
    ? file.url
    : typeof file.path === 'string' ? file.path : ''
  if (!url) {
    return undefined
  }

  const normalized: TaxAnnexUploadFile = {
    url,
    name: typeof file.name === 'string' && file.name ? file.name : fileNameFromPath(url),
    status: 'done',
  }
  if (typeof file.size === 'number' && Number.isFinite(file.size)) {
    normalized.size = file.size
  }
  if (typeof file.type === 'string' && file.type) {
    normalized.type = file.type
  }
  return normalized
}

function storedValues(value: unknown): unknown[] {
  if (typeof value !== 'string' || !value.trim()) {
    return []
  }

  try {
    const parsed: unknown = JSON.parse(value)
    if (Array.isArray(parsed)) {
      return parsed
    }
  }
  catch {
    // Historical records store one raw file reference rather than JSON.
  }

  return [value]
}

export function storedTaxAnnexFiles(value: unknown): TaxAnnexUploadFile[] {
  return storedValues(value)
    .map(normalizeFile)
    .filter((file): file is TaxAnnexUploadFile => file !== undefined)
}

export function storedTaxAnnexFile(value: unknown): TaxAnnexUploadFile[] {
  return storedTaxAnnexFiles(value)
}

export function serializeTaxAnnexFiles(files: readonly TaxAnnexUploadFile[]): string {
  const values = files
    .filter(file => Boolean(file.url))
    .map((file) => {
      const value: { url: string, name: string, size?: number, type?: string } = {
        url: file.url,
        name: file.name,
      }
      if (typeof file.size === 'number' && Number.isFinite(file.size)) {
        value.size = file.size
      }
      if (file.type) {
        value.type = file.type
      }
      return value
    })

  return values.length > 0 ? JSON.stringify(values) : ''
}

export function calculateTaxAnnexGridConfig(
  containerWidthPx: number,
  viewportWidthPx: number,
  column = TAX_ANNEX_GRID_COLUMN,
  gutter = TAX_ANNEX_GRID_GUTTER,
): TaxAnnexGridConfig | undefined {
  if (
    !Number.isFinite(containerWidthPx)
    || !Number.isFinite(viewportWidthPx)
    || containerWidthPx <= 0
    || viewportWidthPx <= 0
    || column <= 0
  ) {
    return undefined
  }

  const containerWidthRpx = containerWidthPx * 750 / viewportWidthPx
  const width = Math.floor((containerWidthRpx - (column - 1) * gutter) / column)
  if (width <= 0) {
    return undefined
  }

  return {
    column,
    width,
    height: width,
  }
}

export function readSelectedTaxAnnexFiles(detail: unknown): TaxAnnexUploadFile[] {
  const payload = unwrapDetail(detail)
  if (!isRecord(payload) || !Array.isArray(payload.files)) {
    return []
  }

  return payload.files
    .map(normalizeFile)
    .filter((file): file is TaxAnnexUploadFile => file !== undefined)
}

export function readSelectedTaxAnnex(detail: unknown): TaxAnnexUploadFile | undefined {
  const files = readSelectedTaxAnnexFiles(detail)
  return files.length > 0 ? files[files.length - 1] : undefined
}

export function readRemovedTaxAnnexIndex(detail: unknown): number | undefined {
  const payload = unwrapDetail(detail)
  if (!isRecord(payload)) {
    return undefined
  }

  const index = payload.index
  return typeof index === 'number' && Number.isInteger(index) && index >= 0
    ? index
    : undefined
}
