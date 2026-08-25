import type {
  AuthSession,
  EnterpriseInfo,
  EnterpriseLookupInput,
  EnterpriseLookupResult,
  LoginInput,
  WechatPhoneLoginInput,
} from './models'

import { setActiveDistrictCode } from '@/platform/api-config'
import { getAuthRepository } from './repository'

export async function login(input: LoginInput): Promise<AuthSession> {
  return getAuthRepository().login(input)
}

export function loginWithWechatPhone(input: WechatPhoneLoginInput): Promise<AuthSession> {
  const repository = getAuthRepository()
  if (!repository.wechatPhoneLogin) {
    return Promise.reject(new Error('当前认证适配器不支持微信手机号登录'))
  }
  return repository.wechatPhoneLogin(input)
}

export function findEnterprise(input: EnterpriseLookupInput): Promise<EnterpriseLookupResult> {
  const repository = getAuthRepository()
  if (!repository.findEnterprise) {
    return Promise.reject(new Error('当前认证适配器不支持企业查询'))
  }
  return repository.findEnterprise(input)
}

export function refresh(session: AuthSession): Promise<AuthSession> {
  if (session.districtCode) {
    setActiveDistrictCode(session.districtCode)
  }
  const repository = getAuthRepository()
  if (!repository.refresh) {
    return Promise.reject(new Error('当前认证适配器不支持刷新登录状态'))
  }
  return repository.refresh(session)
}

export function getEnterpriseInfo(token: string): Promise<EnterpriseInfo> {
  const repository = getAuthRepository()
  if (!repository.getInfo) {
    return Promise.reject(new Error('当前认证适配器不支持获取企业信息'))
  }
  return repository.getInfo(token)
}
