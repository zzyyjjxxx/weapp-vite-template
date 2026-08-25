import type { AuthSession, LoginInput, WechatPhoneLoginInput } from './models'

import type { UseMutationResult } from '@/shared/query/types'
import { useMutation } from '@/shared/query/use-mutation'
import { useAuthStore } from '@/stores/auth'
import { authKeys } from './query-keys'
import { login, loginWithWechatPhone } from './service'

export function useLoginMutation(): UseMutationResult<
  AuthSession,
  Error,
  LoginInput,
  unknown
> {
  const auth = useAuthStore()

  return useMutation<AuthSession, Error, LoginInput, unknown>(() => ({
    mutationKey: [...authKeys.all, 'login'],
    mutationFn: input => login(input),
    onSuccess: session => auth.setSession(session),
  }))
}

export function useWechatPhoneLoginMutation(): UseMutationResult<
  AuthSession,
  Error,
  WechatPhoneLoginInput,
  unknown
> {
  const auth = useAuthStore()

  return useMutation<AuthSession, Error, WechatPhoneLoginInput, unknown>(() => ({
    mutationKey: [...authKeys.all, 'wechat-phone-login'],
    mutationFn: input => loginWithWechatPhone(input),
    onSuccess: session => auth.setSession(session),
  }))
}
