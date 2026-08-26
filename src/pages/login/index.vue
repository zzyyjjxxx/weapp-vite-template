<script setup lang="ts">
import type { LoginInput } from '@/features/auth/models'

import { computed, nextTick, onLoad, onShow, onUnmounted, ref } from 'wevu'
import AppIcon from '@/components/ui/app-icon/index.vue'
import PageTransitionLoading from '@/components/ui/page-transition-loading/index.vue'
import { useLoginMutation, useWechatPhoneLoginMutation } from '@/features/auth/queries'
import {
  readStringDetail,
  readWechatPhoneCodeDetail,
  summarizeStringInputDetail,
  summarizeWechatPhoneCodeDetail,
} from '@/platform/event-detail'
import { usePageTransitionLoading } from '@/platform/page-transition'
import { replaceUrl } from '@/router/navigation'
import { parseReturnTo } from '@/router/query'
import { useAuthStore } from '@/stores/auth'

definePageJson({
  navigationBarTitleText: '用地需求填报',
})

const username = ref('')
const password = ref('')
const passwordFocus = ref(false)
const usernameError = ref('')
const passwordError = ref('')
const formError = ref('')
const returnTo = ref('/pages/home/index')
const redirecting = ref(false)
const auth = useAuthStore()
const loginMutation = useLoginMutation()
const wechatPhoneLoginMutation = useWechatPhoneLoginMutation()
const isPending = computed(() => (
  loginMutation.isPending.value || wechatPhoneLoginMutation.isPending.value
))
const { pending: transitioning, run: runTransition } = usePageTransitionLoading()
const phoneLoginError = ref('')
const PASSWORD_FOCUS_DELAY_MS = 300
let passwordFocusTimer: ReturnType<typeof setTimeout> | undefined

function clearPasswordFocusTimer(): void {
  if (passwordFocusTimer) {
    clearTimeout(passwordFocusTimer)
    passwordFocusTimer = undefined
  }
}

const errorMessage = computed(() => (
  formError.value
  || phoneLoginError.value
  || loginMutation.error.value?.message
  || wechatPhoneLoginMutation.error.value?.message
  || ''
))

async function redirectIfAuthenticated(): Promise<void> {
  if (redirecting.value || isPending.value || !auth.ensureActiveSession()) {
    return
  }

  redirecting.value = true
  try {
    await runTransition(() => replaceUrl(returnTo.value))
  }
  catch {
    redirecting.value = false
  }
}

onLoad((query) => {
  returnTo.value = parseReturnTo(query?.returnTo)
  void redirectIfAuthenticated()
})

onShow(() => {
  void redirectIfAuthenticated()
})

onUnmounted(() => {
  clearPasswordFocusTimer()
})

function logLoginInputValueUpdate(field: 'username' | 'password', detail: unknown, value: string): void {
  // eslint-disable-next-line no-console
  console.info('[login-input] value update', {
    field,
    ...summarizeStringInputDetail(detail),
    normalizedValueLength: value.length,
  })
}

function updateUsername(detail: unknown): void {
  const value = readStringDetail(detail)
  logLoginInputValueUpdate('username', detail, value)
  username.value = value
  usernameError.value = ''
  phoneLoginError.value = ''
}

function updatePassword(detail: unknown): void {
  const value = readStringDetail(detail)
  logLoginInputValueUpdate('password', detail, value)
  password.value = value
  passwordError.value = ''
  phoneLoginError.value = ''
}

function logPasswordInputLifecycle(event: string, payload: Record<string, unknown> = {}): void {
  // eslint-disable-next-line no-console
  console.info('[login-input] password lifecycle', { event, ...payload })
}

function handlePasswordTap(): void {
  logPasswordInputLifecycle('tap', {
    focusRequested: passwordFocus.value,
    focusDelayMs: PASSWORD_FOCUS_DELAY_MS,
  })
  if (passwordFocus.value) {
    return
  }

  clearPasswordFocusTimer()
  passwordFocusTimer = setTimeout(() => {
    passwordFocusTimer = undefined
    void nextTick(() => {
      if (passwordFocus.value) {
        return
      }
      passwordFocus.value = true
      logPasswordInputLifecycle('focus-requested', {
        focusRequested: passwordFocus.value,
        focusDelayMs: PASSWORD_FOCUS_DELAY_MS,
      })
    })
  }, PASSWORD_FOCUS_DELAY_MS)
}

function handlePasswordFocus(): void {
  logPasswordInputLifecycle('focus', {
    focusRequested: passwordFocus.value,
  })
}

function handlePasswordBlur(): void {
  passwordFocus.value = false
  logPasswordInputLifecycle('blur', {
    focusRequested: passwordFocus.value,
  })
}

function handlePasswordKeyboardHeightChange(detail: unknown): void {
  const payload = detail && typeof detail === 'object'
    ? detail as Record<string, unknown>
    : {}
  logPasswordInputLifecycle('keyboardheightchange', {
    height: typeof payload.height === 'number' ? payload.height : null,
    duration: typeof payload.duration === 'number' ? payload.duration : null,
  })
}

function validate(input: LoginInput): boolean {
  usernameError.value = input.username ? '' : '请输入法人手机号/统一社会信用代码'
  passwordError.value = input.password ? '' : '请输入密码'
  return !usernameError.value && !passwordError.value
}

function buildFreshLoginUrl(url: string): string {
  return `${url}${url.includes('?') ? '&' : '?'}freshLogin=1`
}

async function submit(): Promise<void> {
  formError.value = ''
  phoneLoginError.value = ''
  const input: LoginInput = {
    username: username.value.trim(),
    password: password.value,
  }
  const valid = validate(input)
  // eslint-disable-next-line no-console
  console.info('[login-input] submit validation', {
    usernameLength: input.username.length,
    passwordLength: input.password.length,
    valid,
  })
  if (!valid) {
    return
  }

  try {
    await runTransition(async () => {
      await loginMutation.mutateAsync(input)
      await replaceUrl(buildFreshLoginUrl(returnTo.value))
    })
  }
  catch {
    // The mutation result exposes the sanitized API error to the template.
  }
}

async function handleWechatPhoneNumber(detail: unknown): Promise<void> {
  if (isPending.value || transitioning.value) {
    return
  }

  formError.value = ''
  phoneLoginError.value = ''
  // eslint-disable-next-line no-console
  console.warn('[wechat-phone-login] getPhoneNumber callback', summarizeWechatPhoneCodeDetail(detail))
  const phoneLogin = readWechatPhoneCodeDetail(detail)
  if (phoneLogin.error) {
    phoneLoginError.value = phoneLogin.error
    return
  }

  try {
    // eslint-disable-next-line no-console
    console.info('[wechat-phone-login] submitting authorization code', {
      codeLength: phoneLogin.code.length,
    })
    await runTransition(async () => {
      await wechatPhoneLoginMutation.mutateAsync({ code: phoneLogin.code })
      await replaceUrl(buildFreshLoginUrl(returnTo.value))
    })
    // eslint-disable-next-line no-console
    console.info('[wechat-phone-login] login succeeded')
  }
  catch (error) {
    // eslint-disable-next-line no-console
    console.error('[wechat-phone-login] login request failed', {
      message: error instanceof Error ? error.message : String(error),
    })
    // The mutation result exposes the sanitized API error to the template.
  }
}
</script>

<template>
  <view class="login">
    <view class="login__hero">
      <view class="login__hero-copy">
        <text class="login__eyebrow">ENTERPRISE LAND DEMAND FILING SERVICE</text>
        <text class="login__brand-name">企业用地需求填报服务</text>
        <view class="login__accent" />
        <text class="login__headline">欢迎登录</text>
      </view>
      <image
        class="login__illustration"
        src="/assets/land-planning-hero.png"
        mode="aspectFill"
      />
    </view>

    <view class="login__panel">
      <view class="login__panel-heading">
        <view>
          <text class="login__panel-title">企业账号登录</text>
        </view>
      </view>

      <view class="login__field">
        <text class="login__field-label">用户名</text>
        <text v-if="usernameError" class="login__field-error">{{ usernameError }}</text>
        <view class="login__input">
          <view class="login__input-prefix">
            <AppIcon class="login__input-icon" name="user-circle" :size="34" />
          </view>
          <input
            data-testid="username"
            class="login__input-control"
            type="text"
            :value="username"
            :maxlength="32"
            always-embed
            placeholder="法人手机号/统一社会信用代码"
            placeholder-class="login__input-placeholder"
            @input="updateUsername"
            @change="updateUsername"
          >
        </view>
      </view>
      <view class="login__field">
        <text class="login__field-label">密码</text>
        <text v-if="passwordError" class="login__field-error">{{ passwordError }}</text>
        <view class="login__input">
          <view class="login__input-prefix">
            <AppIcon class="login__input-icon" name="lock" :size="34" />
          </view>
          <input
            data-testid="password"
            class="login__input-control"
            type="text"
            password
            :value="password"
            :maxlength="64"
            always-embed
            :focus="passwordFocus"
            placeholder="请输入密码"
            placeholder-class="login__input-placeholder"
            @input="updatePassword"
            @change="updatePassword"
            @tap="handlePasswordTap"
            @focus="handlePasswordFocus"
            @blur="handlePasswordBlur"
            @keyboardheightchange="handlePasswordKeyboardHeightChange"
          >
        </view>
      </view>
      <text v-if="errorMessage" class="login__error">
        {{ errorMessage }}
      </text>
      <t-button
        data-testid="login-submit"
        class="login__submit"
        theme="primary"
        block
        :disabled="isPending || transitioning"
        @tap="submit"
      >
        登录并进入填报
      </t-button>

      <view class="login__divider" aria-hidden="true">
        <view class="login__divider-line" />
        <text class="login__divider-label">或</text>
        <view class="login__divider-line" />
      </view>

      <button
        data-testid="wechat-phone-login"
        class="login__wechat-button"
        open-type="getPhoneNumber"
        :disabled="isPending || transitioning"
        @getphonenumber="handleWechatPhoneNumber"
      >
        <text class="login__wechat-button-label">微信手机号一键登录</text>
      </button>
      <text class="login__phone-hint">授权微信绑定手机号后自动匹配企业账号</text>
    </view>

    <PageTransitionLoading :visible="transitioning" text="正在登录" />

    <view class="login__footer">
      <text class="login__footer-title">企业用地需求服务</text>
      <text class="login__footer-copy">规范 · 清晰 · 便捷</text>
    </view>
  </view>
</template>

<style lang="scss">
@use '@/styles/tokens' as *;

.login {
  min-height: 100vh;
  padding-bottom: $space-6;
  overflow: hidden;
  background: $gradient-page;
}

.login__hero {
  position: relative;
  height: 390rpx;
  overflow: hidden;
  background: $gradient-hero;
}

.login__hero::after {
  position: absolute;
  right: -120rpx;
  bottom: -180rpx;
  width: 460rpx;
  height: 460rpx;
  content: '';
  background: rgb(71 137 244 / 12%);
  border-radius: 50%;
}

.login__hero-copy {
  position: absolute;
  top: 42rpx;
  right: $space-4;
  left: $space-4;
  z-index: 2;
}

.login__eyebrow,
.login__brand-name,
.login__headline {
  display: block;
}

.login__eyebrow {
  font-size: 15rpx;
  font-weight: 700;
  color: $color-primary;
  letter-spacing: 2rpx;
  white-space: nowrap;
}

.login__brand-name {
  margin-top: $space-2;
  font-size: 50rpx;
  font-weight: 800;
  line-height: 1.2;
  color: $color-primary-dark;
  letter-spacing: 1rpx;
}

.login__accent {
  width: 70rpx;
  height: 8rpx;
  margin-top: $space-3;
  background: $gradient-primary;
  border-radius: 999rpx;
}

.login__headline {
  margin-top: $space-2;
  font-size: 32rpx;
  font-weight: 600;
  line-height: 1.35;
  color: $color-text;
}

.login__illustration {
  position: absolute;
  top: 0;
  left: 0;
  z-index: 1;
  width: 100%;
  height: 100%;
  opacity: 0.96;
}

.login__input-icon {
  opacity: 0.72;
}

.login__panel {
  position: relative;
  z-index: 3;
  padding: $space-4 $space-4 $space-3;
  margin: -38rpx $space-4 0;
  background: rgb(255 255 255 / 97%);
  border: 1rpx solid rgb(220 230 245 / 86%);
  border-radius: $radius-xl;
  box-shadow: 0 24rpx 70rpx rgb(32 70 132 / 15%);
}

.login__panel-heading {
  display: block;
  margin-bottom: $space-4;
}

.login__panel-title,
.login__field-label,
.login__footer-title,
.login__footer-copy {
  display: block;
}

.login__panel-title {
  font-size: 36rpx;
  font-weight: 700;
  color: $color-text;
}

.login__field {
  padding: $space-2 0;
}

.login__field + .login__field {
  margin-top: $space-1;
}

.login__field-label {
  display: flex;
  align-items: center;
  min-height: 48rpx;
  padding-left: 32rpx;
  margin-bottom: 2rpx;
  font-size: 32rpx;
  font-weight: 400;
  line-height: 48rpx;
  color: $color-text;
}

.login__error {
  display: block;
  margin-top: $space-2;
  font-size: 24rpx;
  line-height: 1.6;
  color: $color-error;
}

.login__field-error {
  display: block;
  padding: 0 32rpx 4rpx;
  font-size: 24rpx;
  line-height: 1.5;
  color: $color-error;
}

.login__input {
  display: flex;
  align-items: center;
  padding: 16rpx 32rpx;
  background: $color-card;
  border-bottom: 1rpx solid $color-border-soft;
}

.login__input-control {
  display: block;
  flex: 1;
  min-width: 0;
  height: 48rpx;
  padding: 0;
  margin: 0;
  font-size: 32rpx;
  font-weight: 400;
  line-height: 48rpx;
  color: $color-text;
  background: transparent;
  border: 0;
}

.login__input-placeholder {
  font-size: 32rpx;
  font-weight: 400;
  line-height: 48rpx;
  color: $color-text-placeholder;
}

.login__input-control::placeholder {
  color: $color-text-placeholder;
}

.login__submit {
  margin-top: $space-4;
  overflow: hidden;
  border-radius: $radius-md;
  box-shadow: $shadow-button;
}

.login__divider {
  display: flex;
  gap: $space-2;
  align-items: center;
  margin: $space-4 0 $space-3;
}

.login__divider-line {
  flex: 1;
  height: 1rpx;
  background: $color-border-soft;
}

.login__divider-label {
  font-size: 24rpx;
  color: $color-text-placeholder;
}

.login__wechat-button {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 100%;
  min-height: 88rpx;
  padding: 0 $space-3;
  font-size: 30rpx;
  font-weight: 600;
  line-height: 1.4;
  color: $color-primary-dark;
  background: $color-primary-soft;
  border: 1rpx solid rgb(88 137 232 / 35%);
  border-radius: $radius-md;
}

.login__wechat-button[disabled] {
  opacity: 0.55;
}

.login__wechat-button-label {
  display: block;
}

.login__phone-hint {
  display: block;
  margin-top: $space-2;
  font-size: 22rpx;
  line-height: 1.5;
  color: $color-text-placeholder;
  text-align: center;
}

.login__input-prefix {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 34rpx;
  height: 48rpx;
}

.login__footer {
  margin-top: $space-5;
  text-align: center;
}

.login__footer-title {
  font-size: 24rpx;
  font-weight: 600;
  color: $color-text-secondary;
}

.login__footer-copy {
  margin-top: $space-1;
  font-size: 21rpx;
  color: $color-text-placeholder;
  letter-spacing: 5rpx;
}
</style>
