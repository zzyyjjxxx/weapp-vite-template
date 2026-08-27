import type { LandDemandForm, YesNo } from './models'

import { CITY_PARK, normalizeParkList, normalizeParkValue } from './dictionaries/parks'

export function selectDeployPark(current: readonly string[], next: string): string[] {
  const normalizedCurrent = normalizeParkList(current)
  const normalizedNext = normalizeParkValue(next)
  if (normalizedNext === CITY_PARK) {
    return normalizedCurrent.includes(CITY_PARK) ? [] : [CITY_PARK]
  }

  const withoutCity = normalizedCurrent.filter(value => value !== CITY_PARK)
  if (withoutCity.includes(normalizedNext)) {
    return withoutCity.filter(value => value !== normalizedNext)
  }

  return [...withoutCity, normalizedNext]
}

export function applySpecialUseChoice(form: LandDemandForm, value: YesNo): LandDemandForm {
  return {
    ...form,
    is_specialuse: value,
    deploy_landtype: value === '否' ? '' : form.deploy_landtype,
  }
}

export function applyTrackChoice(form: LandDemandForm, value: string): LandDemandForm {
  return {
    ...form,
    keyindustry: value,
    futureindustry: value === '其他' ? '其他' : '',
  }
}
