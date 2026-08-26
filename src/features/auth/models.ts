import type { DistrictCode } from '@/platform/api-config'

export interface LoginInput {
  username: string
  password: string
}

export interface WechatPhoneLoginInput {
  code: string
}

export interface EnterpriseLookupInput {
  keyword: string
}

export interface EnterpriseLookupResult {
  creditcode: string
  districtCode: DistrictCode
}

export interface EnterpriseProfile {
  id: string
  username: string
  businessname: string
  creditcode: string
  county: string
  region: string
  regionName?: string
  contact: string
  office: string
  phone: string
}

export interface EnterpriseInfo {
  businessname: string
  creditcode: string
  county: string
  region: string
  regionName?: string
  phone?: string
}

export interface AuthSession {
  token: string
  refreshToken?: string
  tokenType?: string
  expiresAt: number
  refreshExpiresAt?: number
  districtCode?: DistrictCode
  enterprise: EnterpriseProfile
}

export interface AuthRepository {
  login: (input: LoginInput) => Promise<AuthSession>
  wechatPhoneLogin?: (input: WechatPhoneLoginInput) => Promise<AuthSession>
  findEnterprise?: (input: EnterpriseLookupInput) => Promise<EnterpriseLookupResult>
  refresh?: (session: AuthSession) => Promise<AuthSession>
  getInfo?: (token: string) => Promise<EnterpriseInfo>
}
