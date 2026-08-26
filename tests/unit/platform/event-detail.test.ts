import { describe, expect, it } from 'vitest'

import {
  readBooleanDetail,
  readPatchDetail,
  readPickerValueDetail,
  readStringArrayDetail,
  readStringDetail,
  readWechatPhoneCodeDetail,
  summarizeStringInputDetail,
  summarizeWechatPhoneCodeDetail,
} from '@/platform/event-detail'

describe('Wevu event detail helpers', () => {
  it('reads a TDesign value from the already-unwrapped detail object', () => {
    expect(readStringDetail({ value: '30' })).toBe('30')
    expect(readStringDetail({ detail: { value: '13800000000' } })).toBe('13800000000')
    expect(readStringDetail({ target: { value: 'secret' } })).toBe('secret')
    expect(readStringArrayDetail({ value: ['330203', 42, '330205'] }))
      .toEqual(['330203', '330205'])
    expect(readPickerValueDetail({ value: ['330203'], label: ['海曙区'] }))
      .toBe('330203')
  })

  it('summarizes native input event shapes without exposing input values', () => {
    const summary = summarizeStringInputDetail({
      detail: { value: 'secret' },
      target: { value: 'secret' },
    })

    expect(summary).toEqual({
      shape: 'object',
      keys: ['detail', 'target'],
      directValueLength: null,
      detailKeys: ['value'],
      detailValueLength: 6,
      targetKeys: ['value'],
      targetValueLength: 6,
      currentTargetValueLength: null,
    })
    expect(JSON.stringify(summary)).not.toContain('secret')
  })

  it('reads checkbox values without expecting a native event wrapper', () => {
    expect(readBooleanDetail({ checked: true })).toBe(true)
    expect(readBooleanDetail({ value: false })).toBe(false)
  })

  it('accepts an already-unwrapped child component patch', () => {
    expect(readPatchDetail({ area: '30' })).toEqual({ area: '30' })
    expect(readPatchDetail(null)).toEqual({})
  })

  it('reads the WeChat phone code and normalizes authorization failures', () => {
    expect(readWechatPhoneCodeDetail({ code: ' phone-code ' })).toEqual({
      code: 'phone-code',
      error: '',
    })
    expect(readWechatPhoneCodeDetail({ detail: { code: 'phone-code' } })).toEqual({
      code: 'phone-code',
      error: '',
    })
    expect(readWechatPhoneCodeDetail({ errMsg: 'getPhoneNumber:fail user deny' })).toEqual({
      code: '',
      error: '需要授权微信手机号后才能登录',
    })
    expect(readWechatPhoneCodeDetail({})).toEqual({
      code: '',
      error: '未获取到微信手机号授权，请重新点击',
    })
  })

  it('summarizes the WeChat phone callback without logging the code or payload values', () => {
    expect(summarizeWechatPhoneCodeDetail({
      detail: {
        code: 'phone-code',
        errMsg: 'getPhoneNumber:ok',
      },
    })).toEqual({
      shape: 'wrapped',
      wrapperKeys: ['detail'],
      payloadKeys: ['code', 'errMsg'],
      hasCode: true,
      codeLength: 10,
      errMsg: 'getPhoneNumber:ok',
      errno: null,
      hasLegacyEncryptedPayload: false,
    })
  })
})
