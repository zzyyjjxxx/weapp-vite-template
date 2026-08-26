import { describe, expect, it } from 'vitest'
import {
  readSelectedTaxAnnex,
  storedTaxAnnexFile,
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
})
