import type { ApiError, MiniProgramRequestOptions } from '@/platform/http-client'

import { describe, expect, it } from 'vitest'
import {
  DEPLOYED_API_ORIGIN,
  DISTRICT_OPTIONS,
  getApiBaseUrl,
  LOCAL_API_ORIGIN,
} from '@/platform/api-config'
import { createApiClient } from '@/platform/http-client'

describe('api client', () => {
  it('keeps separate local and deployed API origins', () => {
    expect(LOCAL_API_ORIGIN).toBe('http://localhost:17163')
    expect(DEPLOYED_API_ORIGIN).toBe(
      'http://183.134.232.143:8082/components/nx',
    )
  })

  it('uses the official API prefix for default requests', async () => {
    let captured: MiniProgramRequestOptions | undefined
    const client = createApiClient({
      request: (options) => {
        captured = options
        options.success?.({ statusCode: 200, data: { ok: true } })
      },
    })

    await client.request('POST', '/customapi/enterpriseapi/login', {
      body: { username: 'enterprise', password: 'secret' },
    })

    expect(captured?.url).toBe(
      'http://183.134.232.143:8082/components/nx/yz/customapi/enterpriseapi/login',
    )
  })

  it('supports a per-request district base URL for unauthenticated probes', async () => {
    let captured: MiniProgramRequestOptions | undefined
    const client = createApiClient({
      baseUrl: 'http://localhost:17163/',
      request: (options) => {
        captured = options
        options.success?.({ statusCode: 200, data: { exists: true } })
      },
    })

    await client.request('POST', '/customapi/enterpriseapi/getenterprise', {
      body: { keyword: '13800000000' },
      baseUrl: DISTRICT_OPTIONS[0].baseUrl,
    })

    expect(captured?.url).toBe(
      'http://183.134.232.143:8082/components/nx/hs/customapi/enterpriseapi/getenterprise',
    )
  })

  it('switches every relative API request to the selected district prefix', async () => {
    let selectedDistrict = DISTRICT_OPTIONS[0].value
    let captured: MiniProgramRequestOptions | undefined
    const client = createApiClient({
      getBaseUrl: () => getApiBaseUrl(selectedDistrict),
      request: (options) => {
        captured = options
        options.success?.({ statusCode: 200, data: { ok: true } })
      },
    })

    for (const district of DISTRICT_OPTIONS) {
      selectedDistrict = district.value
      await client.request('GET', '/customapi/landdemandapi/getlanddemand')

      expect(captured?.url).toBe(
        `${district.baseUrl}customapi/landdemandapi/getlanddemand`,
      )
    }
  })

  it('builds JSON requests with the bearer token', async () => {
    let captured: MiniProgramRequestOptions | undefined
    const client = createApiClient({
      baseUrl: 'http://localhost:17163/',
      request: (options) => {
        captured = options
        options.success?.({ statusCode: 200, data: { ok: true } })
      },
    })

    await expect(client.request('POST', '/customapi/example', {
      body: { value: 1 },
      token: 'access-token',
    })).resolves.toEqual({ ok: true })

    expect(captured).toMatchObject({
      url: 'http://localhost:17163/customapi/example',
      method: 'POST',
      data: { value: 1 },
      header: {
        'Accept': 'application/json',
        'Content-Type': 'application/json',
        'Authorization': 'Bearer access-token',
      },
      dataType: 'json',
    })
  })

  it('exposes the server error code and status', async () => {
    const client = createApiClient({
      request: options => options.success?.({
        statusCode: 404,
        data: { error: 'land_demand_not_found' },
      }),
    })

    await expect(
      client.request('GET', '/customapi/landdemandapi/getlanddemand'),
    ).rejects.toMatchObject<ApiError>({
      code: 'land_demand_not_found',
      statusCode: 404,
    })
  })

  it('normalizes request failures as network errors', async () => {
    const client = createApiClient({
      request: options => options.fail?.({ errMsg: 'request:fail' }),
    })

    await expect(
      client.request('GET', '/customapi/example'),
    ).rejects.toMatchObject<ApiError>({ code: 'network_error' })
  })
})
