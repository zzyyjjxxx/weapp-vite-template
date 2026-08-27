import { describe, expect, it } from 'vitest'
import {
  calculateTaxAnnexGridConfig,
  readRemovedTaxAnnexIndex,
  readSelectedTaxAnnex,
  readSelectedTaxAnnexFiles,
  serializeTaxAnnexFiles,
  storedTaxAnnexFile,
  storedTaxAnnexFiles,
} from '@/features/land-demand/tax-annex'

describe('land demand tax annex files', () => {
  const selectedFile = {
    name: 'report.xlsx',
    path: 'wxfile://tmp/report.xlsx',
    size: 4096,
  }

  it('keeps the original filename and extension from the upload event', () => {
    expect(readSelectedTaxAnnex({ files: [selectedFile] })).toEqual({
      url: selectedFile.path,
      name: selectedFile.name,
      size: selectedFile.size,
      status: 'done',
    })
  })

  it('accepts an event wrapper and restores a stored filename from its path', () => {
    expect(readSelectedTaxAnnex({ detail: { files: [{
      name: 'document.pdf',
      url: 'wxfile://tmp/document.pdf',
    }] } })).toMatchObject({
      name: 'document.pdf',
      url: 'wxfile://tmp/document.pdf',
      status: 'done',
    })
    expect(storedTaxAnnexFile('tax-proof.pdf')).toEqual([{
      name: 'tax-proof.pdf',
      url: 'tax-proof.pdf',
      status: 'done',
    }])
  })

  it('treats a missing legacy value as an empty file list', () => {
    expect(storedTaxAnnexFiles(undefined)).toEqual([])
  })

  it('keeps every selected file and restores the serialized file list', () => {
    const files = readSelectedTaxAnnexFiles({ files: [
      { name: 'report.xlsx', path: 'wxfile://tmp/report.xlsx', size: 4096 },
      { name: 'document.pdf', path: 'wxfile://tmp/document.pdf', size: 2048 },
    ] })

    const value = serializeTaxAnnexFiles(files)
    expect(storedTaxAnnexFiles(value)).toEqual(files)
    expect(JSON.parse(value)).toHaveLength(2)
  })

  it('calculates a four-column card width from the measured parent width', () => {
    expect(calculateTaxAnnexGridConfig(280, 320)).toEqual({
      column: 4,
      width: 152,
      height: 152,
    })
  })

  it('reads the removed file index from direct and wrapped events', () => {
    expect(readRemovedTaxAnnexIndex({ index: 2 })).toBe(2)
    expect(readRemovedTaxAnnexIndex({ detail: { index: 1 } })).toBe(1)
  })
})
