import { readFileSync } from 'node:fs'

import { describe, expect, it } from 'vitest'

describe('land-demand visual system', () => {
  it('keeps the reference-inspired hero and project-specific login content together', () => {
    const source = readFileSync('src/pages/login/index.vue', 'utf8')

    expect(source).toContain('/assets/land-planning-hero.png')
    expect(source).toContain('ENTERPRISE LAND DEMAND FILING SERVICE')
    expect(source).toContain('<text class="login__brand-name">企业用地需求填报服务</text>')
    expect(source).toContain('<text class="login__field-label">用户名</text>')
    expect(source).toContain('placeholder="法人手机号/统一社会信用代码"')
    expect(source).not.toContain('login__subline')
    expect(source).not.toContain('企业用地需求在线填报服务')
    expect(source).not.toContain('demo / demo123')
    expect(source).not.toContain('立即注册')
    expect(source).not.toContain('忘记密码')
  })

  it('uses one shared elevated card language across the application', () => {
    const tokens = readFileSync('src/styles/tokens.scss', 'utf8')
    const utilities = readFileSync('src/styles/utilities.scss', 'utf8')

    expect(tokens).toContain('$gradient-primary')
    expect(tokens).toContain('$shadow-card')
    expect(utilities).toContain('.u-section-heading')
    expect(utilities).toContain('.step-card')
  })

  it('preserves the real five-step journey in the redesigned progress rail', () => {
    const source = readFileSync(
      'src/features/land-demand/components/wizard-progress.vue',
      'utf8',
    )

    for (const label of ['基本信息', '用地需求', '投资项目', '联系人信息', '确认提交']) {
      expect(source).toContain(`<text class="wizard-progress__label">${label}</text>`)
    }
    expect(source).toContain('wizard-progress__connector')
  })

  it('keeps the home workspace compact and exposes the current filling progress', () => {
    const home = readFileSync('src/pages/home/index.vue', 'utf8')
    const shell = readFileSync('src/components/ui/page-shell/index.vue', 'utf8')

    expect(home).not.toContain('landPlanningHero')
    expect(home).toContain('<text class="home__brand-name">企业用地需求服务</text>')
    expect(home).toContain('<text class="home__workspace-title">企业服务工作台</text>')
    expect(home).toContain('stepNumbers')
    expect(home).toContain('home__step--active')
    expect(home).toContain('home__step--completed')
    expect(home).toContain('home__step--selected')
    expect(home).toContain('home__step--pending')
    expect(home).toContain('grid-template-columns: repeat(5, minmax(0, 1fr))')
    expect(home).toContain('home__steps-progress')
    expect(home).toContain('initializeFromLocalDraft')
    expect(shell).toContain('page-shell--compact')
  })
})
