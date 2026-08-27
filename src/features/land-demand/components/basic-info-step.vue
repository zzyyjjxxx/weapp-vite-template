<script setup lang="ts">
import type { FieldError, LandDemandForm } from '../models'
import type { TaxAnnexGridConfig, TaxAnnexUploadFile } from '../tax-annex'

import { nextTick, onMounted, ref, useBoundingClientRect, watch } from 'wevu'
import { readStringDetail } from '@/platform/event-detail'
import { useInvalidFieldScroll } from '../invalid-field-scroll'
import {
  calculateTaxAnnexGridConfig,
  readRemovedTaxAnnexIndex,
  readSelectedTaxAnnexFiles,
  serializeTaxAnnexFiles,
  storedTaxAnnexFiles,
  TAX_ANNEX_GRID_COLUMN,
  TAX_ANNEX_GRID_GUTTER,
} from '../tax-annex'
import { normalizeFieldErrorMessage } from '../validation'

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
const taxAnnexGridConfig = ref<TaxAnnexGridConfig>()
const taxAnnexGridGutter = TAX_ANNEX_GRID_GUTTER
const getTaxAnnexUploadContentRect = useBoundingClientRect()
let taxAnnexLayoutRequest = 0

function sameTaxAnnexFiles(left: readonly TaxAnnexUploadFile[], right: readonly TaxAnnexUploadFile[]): boolean {
  return left.length === right.length && left.every((file, index) => file.url === right[index]?.url)
}

function readViewportWidth(): number {
  if (typeof wx !== 'undefined' && typeof wx.getWindowInfo === 'function') {
    return wx.getWindowInfo().windowWidth
  }
  if (typeof wx !== 'undefined' && typeof wx.getSystemInfoSync === 'function') {
    return wx.getSystemInfoSync().windowWidth
  }
  if (typeof window !== 'undefined') {
    return window.innerWidth
  }
  return 0
}

async function refreshTaxAnnexGridConfig(): Promise<void> {
  const request = ++taxAnnexLayoutRequest
  await nextTick()
  await new Promise<void>(resolve => setTimeout(resolve, 0))
  const rect = await getTaxAnnexUploadContentRect('#tax-annex-upload-content')
  const config = calculateTaxAnnexGridConfig(rect?.width ?? 0, readViewportWidth(), TAX_ANNEX_GRID_COLUMN, taxAnnexGridGutter)
  if (request === taxAnnexLayoutRequest && config) {
    taxAnnexGridConfig.value = config
  }
}

watch(() => props.form.tax_annex, (value) => {
  const files = storedTaxAnnexFiles(value)
  if (sameTaxAnnexFiles(taxAnnexFiles.value, files)) {
    return
  }
  taxAnnexFiles.value = files
}, { immediate: true })
onMounted(() => {
  void refreshTaxAnnexGridConfig()
})
watch(() => props.active, (active) => {
  if (active) {
    void refreshTaxAnnexGridConfig()
  }
})

function fieldError(field: keyof LandDemandForm): string {
  return normalizeFieldErrorMessage(props.errors?.find(error => error.field === field)?.message ?? '')
}

function changeText(field: keyof LandDemandForm, detail: unknown): void {
  emit('change', { [field]: readStringDetail(detail) })
}

function handleTaxAnnexSuccess(detail: unknown): void {
  const selectedFiles = readSelectedTaxAnnexFiles(detail)
  if (selectedFiles.length === 0) {
    return
  }

  const files = [...taxAnnexFiles.value]
  for (const file of selectedFiles) {
    const index = files.findIndex(item => item.url === file.url)
    if (index >= 0) {
      files[index] = file
    }
    else {
      files.push(file)
    }
  }
  taxAnnexFiles.value = files
  emit('change', { tax_annex: serializeTaxAnnexFiles(files) })
}

function removeTaxAnnex(detail: unknown): void {
  const index = readRemovedTaxAnnexIndex(detail)
  if (index === undefined) {
    return
  }

  const files = taxAnnexFiles.value.filter((_, fileIndex) => fileIndex !== index)
  taxAnnexFiles.value = files
  emit('change', { tax_annex: serializeTaxAnnexFiles(files) })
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
    <view id="tax-annex-field" data-testid="tax-annex-field" class="field field--control">
      <view class="field__label"><text>完税证明</text><text class="field__required">*</text></view>
      <text v-if="fieldError('tax_annex')" class="field__error field__error--before-control">{{ fieldError('tax_annex') }}</text>
      <view class="field__upload-control">
        <view id="tax-annex-upload-content">
          <t-upload
            v-if="taxAnnexGridConfig"
            data-testid="tax-annex"
            :files="taxAnnexFiles"
            :grid-config="taxAnnexGridConfig"
            :gutter="taxAnnexGridGutter"
            source="messageFile"
            :media-type="['video', 'image']"
            @success="handleTaxAnnexSuccess"
            @remove="removeTaxAnnex"
          />
        </view>
      </view>
    </view>
  </view>
</template>
