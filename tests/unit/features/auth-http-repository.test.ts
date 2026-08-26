import type { AuthSession } from '@/features/auth/models'
import type { ApiClient, ApiRequestOptions } from '@/platform/http-client'

import { afterEach, describe, expect, it } from 'vitest'
import { createHttpAuthRepository } from '@/features/auth/http-repository'
import { DISTRICT_OPTIONS, setActiveDistrictCode } from '@/platform/api-config'
import { ApiError } from '@/platform/http-client'

function createClient(responses: unknown[]): {
  client: ApiClient
  calls: Array<{ method: string, path: string, options?: ApiRequestOptions }>
} {
  const calls: Array<{ method: string, path: string, options?: ApiRequestOptions }> = []
  const client: ApiClient = {
    async request<T>(method, path, options) {
      calls.push({ method, path, options })
      const response = responses.shift()
      if (response instanceof Error) {
        throw response
      }
      return response as T
    },
  }
  return { client, calls }
}

describe('HTTP auth repository', () => {
  afterEach(() => {
    setActiveDistrictCode('yz')
  })

  it('probes every district in parallel, then logs in and loads enterprise info on the match', async () => {
    const matchedDistrict = DISTRICT_OPTIONS[4]
    const calls: Array<{ method: string, path: string, options?: ApiRequestOptions }> = []
    const client: ApiClient = {
      async request<T>(method, path, options) {
        calls.push({ method, path, options })

        if (path === '/customapi/enterpriseapi/getenterprise') {
          if (options?.baseUrl === matchedDistrict.baseUrl) {
            return { exists: true, creditcode: '91330200EXAMPLE001' } as T
          }
          throw new ApiError('The enterprise was not found.', {
            code: 'enterprise_not_found',
            statusCode: 404,
          })
        }

        if (path === '/customapi/enterpriseapi/login') {
          return {
            access_token: 'access-token',
            refresh_token: 'refresh-token',
            token_type: 'Bearer',
            expires_in: 60,
            refresh_expires_in: 600,
          } as T
        }

        if (path === '/customapi/enterpriseapi/getinfo') {
          return {
            businessname: 'Example Enterprise',
            creditcode: '91330200EXAMPLE001',
            county: 'County',
            region: 'Town',
            region_name: 'Town Name',
            phone: '13800000000',
          } as T
        }

        throw new Error(`Unexpected request: ${method} ${path}`)
      },
    }
    const repository = createHttpAuthRepository({ client, now: () => 1_000 })

    const session = await repository.login({
      username: '13800000000',
      password: 'secret',
    })

    expect(session).toEqual({
      token: 'access-token',
      refreshToken: 'refresh-token',
      tokenType: 'Bearer',
      expiresAt: 61_000,
      refreshExpiresAt: 601_000,
      districtCode: matchedDistrict.value,
      enterprise: {
        id: '91330200EXAMPLE001',
        username: '91330200EXAMPLE001',
        businessname: 'Example Enterprise',
        creditcode: '91330200EXAMPLE001',
        county: 'County',
        region: 'Town',
        regionName: 'Town Name',
        contact: '',
        office: '',
        phone: '13800000000',
      },
    })

    expect(calls.slice(0, DISTRICT_OPTIONS.length)).toEqual(
      DISTRICT_OPTIONS.map(district => ({
        method: 'POST',
        path: '/customapi/enterpriseapi/getenterprise',
        options: {
          body: { keyword: '13800000000' },
          baseUrl: district.baseUrl,
        },
      })),
    )
    expect(calls[DISTRICT_OPTIONS.length]).toEqual({
      method: 'POST',
      path: '/customapi/enterpriseapi/login',
      options: { body: { username: '91330200EXAMPLE001', password: 'secret' } },
    })
    expect(calls[DISTRICT_OPTIONS.length + 1]).toEqual({
      method: 'GET',
      path: '/customapi/enterpriseapi/getinfo',
      options: { token: 'access-token' },
    })
  })

  it('refreshes tokens and preserves editable contact fields', async () => {
    const { client, calls } = createClient([
      {
        access_token: 'new-access-token',
        refresh_token: 'new-refresh-token',
        expires_in: 120,
        refresh_expires_in: 900,
      },
      {
        businessname: 'Updated Enterprise',
        creditcode: '91330200EXAMPLE001',
        county: 'County',
        region: 'Town',
      },
    ])
    const repository = createHttpAuthRepository({ client, now: () => 2_000 })
    const previous: AuthSession = {
      token: 'old-access-token',
      refreshToken: 'old-refresh-token',
      expiresAt: 2_500,
      districtCode: 'jb',
      enterprise: {
        id: '91330200EXAMPLE001',
        username: '91330200EXAMPLE001',
        businessname: 'Old Enterprise',
        creditcode: '91330200EXAMPLE001',
        county: 'County',
        region: 'Town',
        contact: 'Contact',
        office: 'Office',
        phone: '13800000000',
      },
    }

    const session = await repository.refresh?.(previous)

    expect(session?.token).toBe('new-access-token')
    expect(session?.enterprise).toMatchObject({
      businessname: 'Updated Enterprise',
      contact: 'Contact',
      office: 'Office',
      phone: '13800000000',
    })
    expect(calls[0]).toEqual({
      method: 'POST',
      path: '/customapi/enterpriseapi/refresh',
      options: { body: { refresh_token: 'old-refresh-token' } },
    })
    expect(calls[1]).toEqual({
      method: 'GET',
      path: '/customapi/enterpriseapi/getinfo',
      options: { token: 'new-access-token' },
    })
  })

  it('exchanges the WeChat phone code for tokens and then loads enterprise info', async () => {
    const { client, calls } = createClient([
      {
        access_token: 'wechat-access-token',
        refresh_token: 'wechat-refresh-token',
        expires_in: 60,
        refresh_expires_in: 600,
      },
      {
        businessname: '微信企业',
        creditcode: '91330200WECHAT001',
        county: 'County',
        region: 'Town',
        phone: '13800000000',
      },
    ])
    const repository = createHttpAuthRepository({ client, now: () => 3_000 })

    const session = await repository.wechatPhoneLogin?.({ code: 'phone-code' })

    expect(session?.enterprise.creditcode).toBe('91330200WECHAT001')
    expect(calls).toEqual([
      {
        method: 'POST',
        path: '/customapi/enterpriseapi/wechatphonelogin',
        options: { body: { code: 'phone-code' } },
      },
      {
        method: 'GET',
        path: '/customapi/enterpriseapi/getinfo',
        options: { token: 'wechat-access-token' },
      },
    ])
  })
})
