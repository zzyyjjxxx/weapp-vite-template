<script setup lang="ts">
import type { FieldError, LandDemandForm } from '../models'

import { ref, watch } from 'wevu'
import { readStringDetail } from '@/platform/event-detail'
import { useInvalidFieldScroll } from '../invalid-field-scroll'
import { normalizeFieldErrorMessage } from '../validation'

interface TaxAnnexUploadFile {
  url: string
  name: string
  size?: number
  status: 'done'
}

const props = defineProps<{
  form: LandDemandForm
  regionName?: string
  errors?: readonly FieldError[] | null
  scrollRequest: number
  active: boolean
}>()
const emit = defineEmits<{ change: [patch: Partial<LandDemandForm>] }>()

defineComponentJson({ component: true, styleIsolation: 'apply-shared' })

useInvalidFieldScroll(() => props.errors ?? [], () => props.scrollRequest, {
  businessname: 'businessname-field',
  creditcode: 'creditcode-field',
  county: 'county-field',
  region: 'region-field',
  tax_year: 'tax-year-field',
  tax_annex: 'tax-annex-field',
}, 'basic-info-step', () => props.active)

const taxAnnexFiles = ref<TaxAnnexUploadFile[]>([])

function storedTaxAnnexFile(value: string): TaxAnnexUploadFile[] {
  if (!value) {
    return []
  }

  const name = value.split(/[\\/]/).pop() || '完税证明'
  return [{ url: value, name, status: 'done' }]
}

watch(() => props.form.tax_annex, (value) => {
  taxAnnexFiles.value = storedTaxAnnexFile(value)
}, { immediate: true })

function fieldError(field: keyof LandDemandForm): string {
  return normalizeFieldErrorMessage(props.errors?.find(error => error.field === field)?.message ?? '')
}

function changeText(field: keyof LandDemandForm, detail: unknown): void {
  emit('change', { [field]: readStringDetail(detail) })
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null
}

function readSelectedTaxAnnex(detail: unknown): TaxAnnexUploadFile | undefined {
  if (!isRecord(detail) || !Array.isArray(detail.files)) {
    return undefined
  }

  const file = detail.files[detail.files.length - 1]
  if (!isRecord(file) || typeof file.url !== 'string' || !file.url) {
    return undefined
  }

  return {
    url: file.url,
    name: typeof file.name === 'string' && file.name ? file.name : '完税证明',
    size: typeof file.size === 'number' ? file.size : undefined,
    status: 'done',
  }
}

function addTaxAnnex(detail: unknown): void {
  const file = readSelectedTaxAnnex(detail)
  if (!file) {
    return
  }

  taxAnnexFiles.value = [file]
  emit('change', { tax_annex: file.url })
}

function removeTaxAnnex(): void {
  taxAnnexFiles.value = []
  emit('change', { tax_annex: '' })
}
</script>

<template>
  <view class="step-card">
    <text class="step-card__title">企业基本信息</text>
    <text class="step-card__description">企业归属信息来自当前登录身份，仅供核对；请填写最近年度税收并上传完税证明。</text>

    <view id="businessname-field" data-testid="businessname-field" class="field field--control">
      <view class="field__label"><text>企业名称</text><text class="field__required">*</text></view>
      <text v-if="fieldError('businessname')" class="field__error field__error--before-control">{{ fieldError('businessname') }}</text>
      <t-input
        data-testid="businessname"
        label=""
        :value="props.form.businessname || ''"
        status="default"
        tips=""
        readonly
      />
    </view>
    <view id="creditcode-field" data-testid="creditcode-field" class="field field--control">
      <view class="field__label"><text>统一社会信用代码</text><text class="field__required">*</text></view>
      <text v-if="fieldError('creditcode')" class="field__error field__error--before-control">{{ fieldError('creditcode') }}</text>
      <t-input
        data-testid="creditcode"
        label=""
        :value="props.form.creditcode || ''"
        status="default"
        tips=""
        readonly
      />
    </view>
    <view id="county-field" data-testid="county-field" class="field field--control">
      <view class="field__label"><text>所在区（县、市）</text><text class="field__required">*</text></view>
      <text v-if="fieldError('county')" class="field__error field__error--before-control">{{ fieldError('county') }}</text>
      <t-input
        data-testid="county"
        label=""
        :value="props.form.county || ''"
        status="default"
        tips=""
        readonly
      />
    </view>
    <view id="region-field" data-testid="region-field" class="field field--control">
      <view class="field__label"><text>所在镇街</text><text class="field__required">*</text></view>
      <text v-if="fieldError('region')" class="field__error field__error--before-control">{{ fieldError('region') }}</text>
      <t-input
        data-testid="region"
        label=""
        :value="props.regionName || props.form.region || ''"
        status="default"
        tips=""
        readonly
      />
    </view>
    <view id="tax-year-field" data-testid="tax-year-field" class="field field--control">
      <view class="field__label"><text>最近年度税收（元）</text><text class="field__required">*</text></view>
      <text v-if="fieldError('tax_year')" class="field__error field__error--before-control">{{ fieldError('tax_year') }}</text>
      <t-input
        data-testid="tax-year"
        label=""
        type="digit"
        :value="props.form.tax_year || ''"
        status="default"
        tips=""
        @change="changeText('tax_year', $event)"
      />
    </view>
    <view id="tax-annex-field" data-testid="tax-annex-field" class="field field--upload">
      <view class="field__label"><text>完税证明</text><text class="field__required">*</text></view>
      <text v-if="fieldError('tax_annex')" class="field__error field__error--before-control">{{ fieldError('tax_annex') }}</text>
      <t-upload
        data-testid="tax-annex"
        :files="taxAnnexFiles"
        :max="1"
        theme="grid"
        :grid-config="{ column: 4, width: 160, height: 160 }"
        source="messageFile"
        :media-type="['mix']"
        :preview="false"
        @add="addTaxAnnex"
        @remove="removeTaxAnnex"
      />
      <text class="tax-annex-upload__hint">点击上传卡片选择完税证明文件</text>
    </view>
  </view>
</template>

<style lang="scss">
@use '@/styles/tokens' as *;

.field--upload {
  padding-right: 32rpx;
  padding-bottom: 8rpx;
  padding-left: 32rpx;
}

.field--upload > .field__error--before-control {
  padding-right: 0;
  padding-left: 0;
}

.tax-annex-upload__hint {
  display: block;
  margin-top: $space-1;
  font-size: 24rpx;
  line-height: 36rpx;
  color: $color-text-secondary;
}
</style>
