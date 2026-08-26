import type {
  AuthRepository,
  AuthSession,
  EnterpriseInfo,
  EnterpriseLookupInput,
  EnterpriseLookupResult,
  EnterpriseProfile,
  LoginInput,
  WechatPhoneLoginInput,
} from './models'

import type { ApiClient } from '@/platform/http-client'
import {
  DISTRICT_OPTIONS,
  getActiveDistrictCode,
  getApiBaseUrl,
  setActiveDistrictCode,
} from '@/platform/api-config'
import { ApiError } from '@/platform/http-client'

const LOGIN_PATH = '/customapi/enterpriseapi/login'
const REFRESH_PATH = '/customapi/enterpriseapi/refresh'
const GET_INFO_PATH = '/customapi/enterpriseapi/getinfo'
const GET_ENTERPRISE_PATH = '/customapi/enterpriseapi/getenterprise'
const WECHAT_PHONE_LOGIN_PATH = '/customapi/enterpriseapi/wechatphonelogin'

interface TokenResponse {
  access_token: string
  refresh_token: string
  token_type?: string
  expires_in: number
  refresh_expires_in: number
}

interface EnterpriseLookupResponse {
  exists: true
  creditcode: string
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function readString(value: unknown, field: string): string {
  if (typeof value !== 'string' || !value) {
    throw new Error(`API response field ${field} is invalid.`)
  }
  return value
}

function readSeconds(value: unknown, field: string): number {
  const seconds = typeof value === 'number' ? value : Number(value)
  if (!Number.isFinite(seconds) || seconds <= 0) {
    throw new Error(`API response field ${field} is invalid.`)
  }
  return seconds
}

function readTokenResponse(value: unknown): TokenResponse {
  if (!isRecord(value)) {
    throw new Error('The authentication response is invalid.')
  }

  return {
    access_token: readString(value.access_token, 'access_token'),
    refresh_token: readString(value.refresh_token, 'refresh_token'),
    token_type: typeof value.token_type === 'string' ? value.token_type : undefined,
    expires_in: readSeconds(value.expires_in, 'expires_in'),
    refresh_expires_in: readSeconds(value.refresh_expires_in, 'refresh_expires_in'),
  }
}

function readEnterpriseInfo(value: unknown): EnterpriseInfo {
  if (!isRecord(value)) {
    throw new Error('The enterprise response is invalid.')
  }

  return {
    businessname: readString(value.businessname, 'businessname'),
    creditcode: readString(value.creditcode, 'creditcode'),
    county: readString(value.county, 'county'),
    region: readString(value.region, 'region'),
    regionName: typeof value.region_name === 'string' ? value.region_name : undefined,
    phone: typeof value.phone === 'string' ? value.phone : '',
  }
}

function readEnterpriseLookup(value: unknown): EnterpriseLookupResponse {
  if (!isRecord(value)) {
    throw new Error('The enterprise lookup response is invalid.')
  }

  if (value.exists !== true) {
    throw new Error('The enterprise lookup response is invalid.')
  }

  return {
    exists: true,
    creditcode: readString(value.creditcode, 'creditcode'),
  }
}

function mapEnterpriseProfile(
  username: string,
  info: EnterpriseInfo,
  previous?: EnterpriseProfile,
): EnterpriseProfile {
  return {
    id: previous?.id ?? info.creditcode,
    username: previous?.username ?? username,
    businessname: info.businessname,
    creditcode: info.creditcode,
    county: info.county,
    region: info.region,
    regionName: info.regionName,
    // getinfo may include the phone saved with the enterprise's land-demand
    // record. Keep an unsaved local value only when the server has no value.
    contact: previous?.contact ?? '',
    office: previous?.office ?? '',
    phone: info.phone || previous?.phone || '',
  }
}

function mapAuthError(error: unknown, fallback: string): Error {
  if (!(error instanceof ApiError)) {
    return error instanceof Error ? error : new Error(fallback)
  }

  switch (error.code) {
    case 'invalid_credentials':
      return new Error('账号或密码错误')
    case 'invalid_request':
      return new Error('登录请求无效')
    case 'wechat_phone_unavailable':
      return new Error('微信手机号登录服务暂不可用，请稍后重试')
    case 'enterprise_not_found':
      return new Error('企业信息不存在')
    case 'invalid_token':
    case 'invalid_refresh_token':
      return new Error('登录状态已失效，请重新登录')
    case 'network_error':
      return new Error('无法连接 API，请检查网络或稍后重试')
    default:
      return new Error(fallback)
  }
}

export function createHttpAuthRepository(options: {
  client: ApiClient
  now?: () => number
}): AuthRepository {
  const now = options.now ?? Date.now

  async function findEnterprise(input: EnterpriseLookupInput): Promise<EnterpriseLookupResult> {
    const keyword = input.keyword.trim()
    if (!keyword) {
      throw new Error('请输入企业查询条件')
    }

    const results = await Promise.allSettled(
      DISTRICT_OPTIONS.map(async (district) => {
        try {
          const response = await options.client.request<unknown>(
            'POST',
            GET_ENTERPRISE_PATH,
            {
              body: { keyword },
              baseUrl: getApiBaseUrl(district.value),
            },
          )
          const enterprise = readEnterpriseLookup(response)
          return {
            creditcode: enterprise.creditcode,
            districtCode: district.value,
          }
        }
        catch (error) {
          if (error instanceof ApiError && error.code === 'enterprise_not_found') {
            return undefined
          }
          throw error
        }
      }),
    )

    const match = results.find(
      result => result.status === 'fulfilled' && result.value !== undefined,
    )
    if (match?.status === 'fulfilled' && match.value) {
      setActiveDistrictCode(match.value.districtCode)
      return match.value
    }

    const failure = results.find(result => result.status === 'rejected')
    if (failure?.status === 'rejected') {
      throw mapAuthError(failure.reason, '企业查询失败，请稍后重试')
    }

    throw mapAuthError(
      new ApiError('The enterprise was not found.', { code: 'enterprise_not_found', statusCode: 404 }),
      '企业信息不存在',
    )
  }

  async function getInfo(token: string): Promise<EnterpriseInfo> {
    try {
      const response = await options.client.request<unknown>('GET', GET_INFO_PATH, { token })
      return readEnterpriseInfo(response)
    }
    catch (error) {
      throw mapAuthError(error, '获取企业信息失败，请稍后重试')
    }
  }

  async function readTokens(
    method: 'POST',
    path: string,
    body: unknown,
  ): Promise<TokenResponse> {
    try {
      const response = await options.client.request<unknown>(method, path, { body })
      return readTokenResponse(response)
    }
    catch (error) {
      throw mapAuthError(error, '认证请求失败，请稍后重试')
    }
  }

  function createSession(
    tokens: TokenResponse,
    username: string,
    info: EnterpriseInfo,
    districtCode: ReturnType<typeof getActiveDistrictCode>,
    previous?: AuthSession,
  ): AuthSession {
    const timestamp = now()
    return {
      token: tokens.access_token,
      refreshToken: tokens.refresh_token,
      tokenType: tokens.token_type ?? 'Bearer',
      expiresAt: timestamp + tokens.expires_in * 1_000,
      refreshExpiresAt: timestamp + tokens.refresh_expires_in * 1_000,
      districtCode,
      enterprise: mapEnterpriseProfile(username, info, previous?.enterprise),
    }
  }

  return {
    findEnterprise,

    async login(input: LoginInput): Promise<AuthSession> {
      const lookup = await findEnterprise({ keyword: input.username })
      const districtCode = setActiveDistrictCode(lookup.districtCode)
      const tokens = await readTokens('POST', LOGIN_PATH, {
        username: lookup.creditcode,
        password: input.password,
      })
      const info = await getInfo(tokens.access_token)
      return createSession(tokens, lookup.creditcode, info, districtCode)
    },

    async wechatPhoneLogin(input: WechatPhoneLoginInput): Promise<AuthSession> {
      const code = input.code.trim()
      if (!code) {
        throw new Error('微信手机号授权无效，请重新点击')
      }

      const districtCode = getActiveDistrictCode()
      const tokens = await readTokens(
        'POST',
        WECHAT_PHONE_LOGIN_PATH,
        { code },
      )
      const info = await getInfo(tokens.access_token)
      return createSession(tokens, info.creditcode, info, districtCode)
    },

    async refresh(session: AuthSession): Promise<AuthSession> {
      if (!session.refreshToken) {
        throw new Error('登录状态无法刷新，请重新登录')
      }

      const districtCode = setActiveDistrictCode(session.districtCode ?? getActiveDistrictCode())
      const tokens = await readTokens('POST', REFRESH_PATH, {
        refresh_token: session.refreshToken,
      })
      const info = await getInfo(tokens.access_token)
      return createSession(tokens, session.enterprise.username, info, districtCode, session)
    },

    getInfo,
  }
}
