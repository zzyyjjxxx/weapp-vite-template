import { describe, expect, it } from 'vitest'
import { maskPhoneNumber } from '@/features/land-demand/phone'

describe('land demand phone display', () => {
  it('masks digits 4 through 7 and keeps the first three and last four digits', () => {
    expect(maskPhoneNumber('18205744555')).toBe('182****4555')
    expect(maskPhoneNumber('13800000000')).toBe('138****0000')
  })

  it('leaves non-11-digit values unchanged', () => {
    expect(maskPhoneNumber('')).toBe('')
    expect(maskPhoneNumber('1234567')).toBe('1234567')
  })
})
