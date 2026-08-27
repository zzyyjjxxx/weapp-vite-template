<script setup lang="ts">
import type { FieldError, LandDemandForm, YesNo } from '../models'

import { ref } from 'wevu'
import SinglePicker from '@/components/ui/single-picker/index.vue'
import { readStringArrayDetail, readStringDetail } from '@/platform/event-detail'
import { LAND_TYPE_OPTIONS } from '../dictionaries/land-types'
import { EXPECT_PARK_OPTIONS, normalizeParkValue, PARK_OPTIONS } from '../dictionaries/parks'
import { useInvalidFieldScroll } from '../invalid-field-scroll'
import { normalizeFieldErrorMessage } from '../validation'
import { selectDeployPark } from '../visibility'

const props = defineProps<{ form: LandDemandForm, errors?: readonly FieldError[] | null, scrollRequest: number, active: boolean }>()
const emit = defineEmits<{ change: [patch: Partial<LandDemandForm>] }>()

defineComponentJson({ component: true, styleIsolation: 'apply-shared' })

useInvalidFieldScroll(() => props.errors ?? [], () => props.scrollRequest, {
  area: 'area-field',
  building_area: 'building-area-field',
  expect_park: 'expect-park-field',
  expect_time: 'expect-time-field',
  is_deploy: 'is-deploy-field',
  deploy_park: 'deploy-park-field',
  deploy_height: 'deploy-height-field',
  deploy_weight: 'deploy-weight-field',
  is_specialuse: 'is-specialuse-field',
  deploy_landtype: 'deploy-landtype-field',
}, 'land-info-step', () => props.active)

const yesNoOptions = ['是', '否'] as const
const expectTimeVisible = ref(false)
const deployParkVisible = ref(false)
const deployParkDraft = ref<string[]>([])
const parkOptions = PARK_OPTIONS
const expectParkOptions = EXPECT_PARK_OPTIONS
const landTypeOptions = LAND_TYPE_OPTIONS

function fieldError(field: keyof LandDemandForm): string {
  return normalizeFieldErrorMessage(props.errors?.find(error => error.field === field)?.message ?? '')
}

function selectedParkNames(): string {
  return props.form.deploy_park
    .map(value => parkOptions.find(option => option.value === normalizeParkValue(value))?.label ?? normalizeParkValue(value))
    .join('、')
}

function changeText(field: keyof LandDemandForm, detail: unknown): void {
  emit('change', { [field]: readStringDetail(detail) })
}

function changeDeployChoice(detail: unknown): void {
  emit('change', { is_deploy: readStringDetail(detail) as YesNo })
}

function changeDeployParks(detail: unknown): void {
  const next = readStringArrayDetail(detail)
  const current = deployParkDraft.value
  const changed = next.find(value => !current.includes(value))
    ?? current.find(value => !next.includes(value))
  deployParkDraft.value = changed ? selectDeployPark(current, changed) : next
}

function changeSpecialUse(detail: unknown): void {
  emit('change', { is_specialuse: readStringDetail(detail) as YesNo })
}

function openExpectTime(): void {
  expectTimeVisible.value = true
}

function closeExpectTime(): void {
  expectTimeVisible.value = false
}

function changeExpectTime(detail: unknown): void {
  const value = readStringDetail(detail)
  if (value) {
    emit('change', { expect_time: value })
  }
  closeExpectTime()
}

function openDeployParkSelector(): void {
  deployParkDraft.value = [...props.form.deploy_park]
  deployParkVisible.value = true
}

function closeDeployParkSelector(): void {
  deployParkVisible.value = false
  deployParkDraft.value = [...props.form.deploy_park]
}

function handleDeployParkVisibleChange(): void {
  closeDeployParkSelector()
}

function confirmDeployParks(): void {
  emit('change', { deploy_park: [...deployParkDraft.value] })
  deployParkVisible.value = false
}
</script>

<template>
  <view class="step-card">
    <text class="step-card__title">用地需求</text>
    <text class="step-card__description">请填写项目所需空间、时间与调剂意向，选填项可按实际情况补充。</text>

    <view id="area-field" data-testid="area-field" class="field field--control">
      <view class="field__label"><text>用地面积（亩）</text><text class="field__required">*</text></view>
      <text v-if="fieldError('area')" class="field__error field__error--before-control">{{ fieldError('area') }}</text>
      <t-input
        data-testid="area"
        label=""
        type="digit"
        :value="props.form.area"
        status="default"
        tips=""
        @change="changeText('area', $event)"
      />
    </view>
    <view id="building-area-field" data-testid="building-area-field" class="field field--control">
      <view class="field__label"><text>建筑面积（平方米）</text><text class="field__required">*</text></view>
      <text v-if="fieldError('building_area')" class="field__error field__error--before-control">{{ fieldError('building_area') }}</text>
      <t-input
        data-testid="building-area"
        label=""
        type="digit"
        :value="props.form.building_area"
        status="default"
        tips=""
        @change="changeText('building_area', $event)"
      />
    </view>

    <view id="expect-park-field" data-testid="expect-park-field" class="field field--selector">
      <SinglePicker
        data-testid="expect-park"
        title="意向园区"
        :value="props.form.expect_park || ''"
        :options="expectParkOptions"
        placeholder="请选择园区"
        required
        @change="changeText('expect_park', $event)"
      >
        <template #error>
          <text v-if="fieldError('expect_park')" class="field__error field__error--inside-cell">{{ fieldError('expect_park') }}</text>
        </template>
      </SinglePicker>
    </view>

    <view id="expect-time-field" data-testid="expect-time-field" class="field field--selector">
      <t-cell
        data-testid="expect-time"
        title="预计用地时间"
        :note="props.form.expect_time || '请选择年月'"
        t-class-center="field-selector__center"
        t-class-note="field-selector__note"
        arrow
        required
        @click="openExpectTime"
      >
        <template #description>
          <text v-if="fieldError('expect_time')" class="field__error field__error--inside-cell">{{ fieldError('expect_time') }}</text>
        </template>
      </t-cell>
      <t-date-time-picker
        data-testid="expect-time-picker"
        :visible="expectTimeVisible"
        :value="props.form.expect_time || ''"
        mode="month"
        format="YYYY-MM"
        start="2020-01-01"
        end="2040-12-31"
        title="选择预计用地时间"
        @change="changeExpectTime"
        @cancel="closeExpectTime"
        @close="closeExpectTime"
      />
    </view>

    <view id="is-deploy-field" data-testid="is-deploy-field" class="field field--selector">
      <SinglePicker
        data-testid="is-deploy"
        title="是否接受跨区域调剂"
        :value="props.form.is_deploy || ''"
        :options="yesNoOptions"
        placeholder="请选择"
        required
        @change="changeDeployChoice"
      >
        <template #error>
          <text v-if="fieldError('is_deploy')" class="field__error field__error--inside-cell">{{ fieldError('is_deploy') }}</text>
        </template>
      </SinglePicker>
    </view>
    <view v-if="props.form.is_deploy === '是'" id="deploy-park-field" data-testid="deploy-park-field" class="field field--selector">
      <t-cell
        data-testid="deploy-park"
        title="可调剂园区"
        :note="selectedParkNames() || '请选择园区'"
        t-class-center="field-selector__center"
        t-class-note="field-selector__note deploy-park-cell__note"
        required
        arrow
        @click="openDeployParkSelector"
      >
        <template #description>
          <text v-if="fieldError('deploy_park')" class="field__error field__error--inside-cell">{{ fieldError('deploy_park') }}</text>
        </template>
      </t-cell>
      <t-popup
        data-testid="deploy-park-popup"
        :visible="deployParkVisible"
        placement="bottom"
        :close-on-overlay-click="true"
        @visible-change="handleDeployParkVisibleChange"
      >
        <view class="deploy-park-popup">
          <view class="deploy-park-popup__header">
            <t-button
              data-testid="deploy-park-cancel"
              t-class="deploy-park-popup__action"
              theme="default"
              variant="text"
              size="small"
              @tap="closeDeployParkSelector"
            >
              取消
            </t-button>
            <t-button
              data-testid="deploy-park-confirm"
              t-class="deploy-park-popup__action"
              theme="primary"
              variant="text"
              size="small"
              @tap="confirmDeployParks"
            >
              确定
            </t-button>
          </view>
          <view class="deploy-park-popup__intro">
            <text class="deploy-park-popup__title">选择可调剂园区</text>
            <text class="deploy-park-popup__hint">可多选，选择宁波市后将自动取消其他区域</text>
          </view>
          <scroll-view class="deploy-park-popup__options" scroll-y>
            <t-checkbox-group
              data-testid="deploy-park-options"
              :value="deployParkDraft"
              :options="parkOptions"
              borderless
              @change="changeDeployParks"
            />
          </scroll-view>
        </view>
      </t-popup>
    </view>

    <view id="deploy-height-field" data-testid="deploy-height-field" class="field field--control">
      <view class="field__label"><text>层高要求（米，选填）</text></view>
      <text v-if="fieldError('deploy_height')" class="field__error field__error--before-control">{{ fieldError('deploy_height') }}</text>
      <t-input
        data-testid="deploy-height"
        label=""
        type="digit"
        :value="props.form.deploy_height"
        status="default"
        tips=""
        @change="changeText('deploy_height', $event)"
      />
    </view>
    <view id="deploy-weight-field" data-testid="deploy-weight-field" class="field field--control">
      <view class="field__label"><text>承重要求（吨/平方米，选填）</text></view>
      <text v-if="fieldError('deploy_weight')" class="field__error field__error--before-control">{{ fieldError('deploy_weight') }}</text>
      <t-input
        data-testid="deploy-weight"
        label=""
        type="digit"
        :value="props.form.deploy_weight"
        status="default"
        tips=""
        @change="changeText('deploy_weight', $event)"
      />
    </view>

    <view id="is-specialuse-field" data-testid="is-specialuse-field" class="field field--selector">
      <SinglePicker
        data-testid="is-specialuse"
        title="是否有特殊用地需求"
        :value="props.form.is_specialuse || ''"
        :options="yesNoOptions"
        placeholder="请选择"
        required
        @change="changeSpecialUse"
      >
        <template #error>
          <text v-if="fieldError('is_specialuse')" class="field__error field__error--inside-cell">{{ fieldError('is_specialuse') }}</text>
        </template>
      </SinglePicker>
    </view>
    <view v-if="props.form.is_specialuse === '是'" id="deploy-landtype-field" data-testid="deploy-landtype-field" class="field field--selector">
      <SinglePicker
        data-testid="deploy-landtype"
        title="特殊用地类型"
        :value="props.form.deploy_landtype || ''"
        :options="landTypeOptions"
        placeholder="请选择类型"
        required
        @change="changeText('deploy_landtype', $event)"
      >
        <template #error>
          <text v-if="fieldError('deploy_landtype')" class="field__error field__error--inside-cell">{{ fieldError('deploy_landtype') }}</text>
        </template>
      </SinglePicker>
    </view>
  </view>
</template>

<style lang="scss">
@use '@/styles/tokens' as *;

.deploy-park-cell__note {
  min-width: 0;
  max-width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.deploy-park-popup {
  --td-checkbox-checked-color: #{$color-primary};

  box-sizing: border-box;
  width: 100%;
  overflow: hidden;
}

.deploy-park-popup__header {
  box-sizing: border-box;
  display: flex;
  align-items: center;
  justify-content: space-between;
  min-height: 96rpx;
  padding: 16rpx $space-3;
  border-bottom: 1rpx solid $color-border-soft;
}

.deploy-park-popup__action {
  box-sizing: border-box;
  width: 120rpx;
  min-width: 120rpx;
  padding-right: 0;
  padding-left: 0;
}

.deploy-park-popup__title {
  display: block;
  font-size: 30rpx;
  font-weight: 700;
  line-height: 44rpx;
  color: $color-text;
  text-align: center;
  white-space: nowrap;
}

.deploy-park-popup__intro {
  box-sizing: border-box;
  padding: 20rpx $space-3 8rpx;
}

.deploy-park-popup__hint {
  display: block;
  margin-top: 8rpx;
  font-size: 24rpx;
  line-height: 36rpx;
  color: $color-text-secondary;
}

.deploy-park-popup__options {
  box-sizing: border-box;
  width: 100%;
  max-height: 60vh;
  padding: 0 $space-3 $space-3;
}
</style>
