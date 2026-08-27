# 用地需求填报验证报告

日期：2026-07-29

## 自动区县企业查询与路由复用（2026-08-25）

本轮实现登录前将法人手机号或统一社会信用代码并行发送到 12 个区县接口，由每个区县接口查询
自己数据库中的 `m_preliminary_list.telephone`、`creditCode` 且固定 `scale=1`；返回企业的接口就是命中区县，随后将区县
写入认证会话，登录、刷新、企业信息和用地需求请求继续复用该区县前缀。体验版/测试版使用原来的
`http://183.134.232.143:8082/components/nx/{district}/`，本地开发使用
`http://localhost:17163/`。

| 命令 | 退出码 | 实际结果 |
|---|---:|---|
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 类型检查通过。 |
| `pnpm exec vitest run tests/unit/features/auth-http-repository.test.ts tests/unit/platform/http-client.test.ts tests/unit/features/product-navigation.test.ts` | 0 | 3 个测试文件、13 个测试通过；覆盖 12 区县探测、命中后登录和按区县基址覆盖请求。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、225 个测试通过。 |
| `dotnet restore .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj` | 0 | 后端测试项目依赖还原成功。 |
| `dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore` | 0 | Forguncy 后端 Release 测试 246/246 通过。 |
| `pnpm build` | 0 | 微信小程序构建完成，主包 813 KB，生成 `dist/`。 |
| `dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore` | 0 | 后端 Release 编译成功，0 警告、0 错误。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows 工作区 LF→CRLF 转换提示。 |

本轮未执行真实区县接口登录、微信开发者工具交互或设备验收；因此没有把静态测试、构建结果或
后端代码存在误报为线上接口联通和运行时通过。后端新接口为
`POST /customapi/enterpriseapi/getenterprise`，请求体为 `{"keyword":"..."}`。

## TDD 文档一致性

| 命令 | 退出码 | 实际结果 |
|---|---:|---|
| `pnpm test tests/smoke/product-shape.test.ts`（RED） | 1 | 1 个文件中 1/3 测试失败；README 仍是模板文案且不含“用地需求”，证明测试能捕获旧文档。 |
| `pnpm test tests/smoke/product-shape.test.ts`（文档 GREEN） | 0 | 1 个文件、3 个测试全部通过。 |
| `pnpm test tests/smoke/product-shape.test.ts`（环境配置 RED） | 1 | 新增旧 HTTP 环境配置断言后 1/4 测试失败，定位到未使用的 `src/shared/env.ts`。 |
| `pnpm test tests/smoke/product-shape.test.ts`（最终 GREEN） | 0 | 删除未使用的 HTTP 环境配置后，1 个文件、4 个测试全部通过。 |

## 审查修复 TDD

| 命令 | 退出码 | 实际结果 |
|---|---:|---|
| `pnpm test tests/unit/components/land-demand-wizard.test.ts tests/smoke/product-shape.test.ts`（RED） | 1 | 2 个文件各有 1 个失败：投资/单位能耗标签仍是旧文案，Mock 文档也没有说明本地草稿的 Store→Repository 例外。 |
| 同一聚焦命令（GREEN） | 0 | 2 个文件、14 个测试全部通过；精确标签和草稿架构说明均受测试保护。 |

## 静态、单元和构建门禁

以下命令均在 `D:\WorkProject\weapp-vite-template\.worktrees\land-demand-mini-program` 中分别执行。

| 命令 | 退出码 | 实际结果 |
|---|---:|---|
| `pnpm install --frozen-lockfile` | 0 | 锁文件无需更新，pnpm 11.17.0。 |
| `pnpm prepare` | 0 | Weapp-TailwindCSS 识别 Tailwind CSS 4.3.3，生成 `.weapp-vite` 支持文件。 |
| `pnpm typecheck:app` | 0 | `vue-tsc` 应用类型检查通过。 |
| `pnpm typecheck:e2e` | 0 | `tsc -p e2e/tsconfig.json` 通过。 |
| `pnpm typecheck`（审查修复复核） | 0 | 应用与 E2E 类型检查通过。 |
| `pnpm lint`（审查修复复核） | 0 | 零警告产品门禁通过：覆盖所有维护中的 `src` TS/Vue、测试/E2E TS、行业生成器与根配置。仅排除 SQL 生成产物 `industries.generated.ts`；其生成器仍受 lint，产物受精确字典测试保护。 |
| Node UTF-8 文档检查 | 0 | README、AGENTS、7 个来源文档和本报告共 10 个文件均可按 UTF-8 解码，包含“用地需求”且不含替换字符。 |
| `pnpm stylelint` | 0 | `src/**/*.{css,scss,vue,wxss}` 样式检查通过。 |
| `pnpm test`（审查修复复核） | 0 | 30 个测试文件、96 个测试全部通过。 |
| `pnpm test:coverage`（审查修复复核） | 0 | 30 个测试文件、96 个测试全部通过；语句 83.27%、分支 76.16%、函数 79.82%、行 84.15%。 |
| `pnpm build` | 0 | 微信小程序构建完成；主包 706 KB。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `pnpm verify`（审查修复聚合复核） | 0 | 32.2 秒内依次通过 prepare、组合类型检查、零警告产品 lint、stylelint、30 文件/96 测试、706 KB 构建和包体预算。 |

## 微信开发者工具运行时 E2E

| 命令 | 退出码 | 实际结果 |
|---|---:|---|
| `pnpm exec wv ide info`（Task 9 前置检查） | 1 | 非交互模式检测到登录失效，微信开发者工具返回 `message: re-login`。 |
| `pnpm test:e2e` | 1 | 运行 7 个串行用例时，第一个用例在 `miniProgram` fixture 初始化 60 秒后超时；其余 6 个未运行。CLI 报告“无法连接到当前项目的微信开发者工具自动化 websocket”，并要求确认目标项目窗口、关闭多余 DevTools 窗口或结束残留 auto 进程后重试。 |
| `pnpm exec wv screenshot --project ./dist --page pages/login/index --output .tmp/login.png --json`（Task 9） | 超时 | 34 秒边界后终止，没有产生 `.tmp/login.png`；只结束了该命令创建的两个孤立 Node 进程，没有关闭 DevTools 或修改用户配置。 |

因此运行时产品交互仍是**受环境前置条件阻塞、未通过**。Task 10 没有重复执行截图；由于 Task 9 没有得到可观察截图，`wv compare` 未执行，也没有生成、更新或声称任何登录页/确认页截图基线。重新验收前应只打开目标项目，确认微信开发者工具已登录且服务端口可用，再运行 `pnpm test:e2e`。

## 当前结论

- 文档一致性、类型检查、零警告产品 lint、样式、全部 Vitest、覆盖率、构建和包体预算通过。
- DevTools E2E 因自动化 websocket 不可连接而未完成，不能用静态构建结果替代。

## 审查修复第二轮

- TDD RED：`pnpm test tests/smoke/product-shape.test.ts` 退出 1，5 个测试中 1 个失败，明确指出 `lint:product` 未包含 `vitest.config.ts`。
- TDD GREEN：将 `vitest.config.ts` 和 `stylelint.config.js` 同时加入 `lint:product` 与 `lint:fix` 后，同一命令退出 0，5/5 通过。
- `pnpm lint`：退出 0；新增两个根配置后仍满足零警告门禁。
- `pnpm typecheck`、`pnpm stylelint`：均退出 0。
- `pnpm test`：退出 0，30 个文件、96 个测试通过。
- `pnpm build`：退出 0，主包 706 KB；`pnpm analyze:budget` 退出 0。
- `git diff --check`：退出 0，仅有 Windows LF→CRLF 转换警告。检查时 `git status --short` 只有 `package.json` 和 `tests/smoke/product-shape.test.ts` 两个预期修改；写入本段后本报告成为第三个预期修改。
- 本轮开始时 HEAD 为 `e350f2c fix: address land demand review findings`。运行时 E2E 未重复执行，继续沿用本报告记录的 `re-login`/websocket 环境阻塞，未声称截图。

## Git 检查与提交基线

- `git diff --check`：退出码 0；仅输出 Windows 工作区未来 LF→CRLF 转换警告，没有空白错误。
- 检查时 `git status --short` 精确列出 14 个预期修改文件：`AGENTS.md`、3 个文档、`eslint.config.js`、`package.json`、3 个源文件和 5 个测试文件。更新本验证报告后，`reports/verification.md` 也进入预期修改集合；没有无关或用户拥有文件。
- 审查修复开始时的 HEAD 为 `5177332 docs: align repository with land demand product`。
- 运行时 E2E 证据来自 `1b70044 test: add land demand runtime e2e`，其草稿所有权修复为 `7d4222a fix: keep persisted drafts query-owned`。
- 本报告不能在提交自身之前记录审查修复提交的最终 SHA；提交后由根任务独立运行 `git status --short` 和 `git log -1` 复核。
## 运行时阻塞修复（2026-07-29）

- RED：8 个聚焦测试文件按预期失败，分别捕获事件二次解包、首页误标
  tab、缺少固定入口、Storage 写删异常被吞、会话过期判断缓存和原生直接
  启动未守卫。
- GREEN：事件 detail、Storage、导航、直接页面守卫、认证及 Repository
  聚焦测试共 9 个文件/41 个测试通过。
- `pnpm prepare`、`pnpm typecheck:app`、`pnpm build` 均退出 0；构建主包
  706 KB。
- `pnpm verify` 退出 0：类型检查、零警告 lint、stylelint、34 个测试文件/
  110 个测试、构建、生成产物契约和包体预算全部通过。
- `pnpm test:coverage` 退出 0：34 个测试文件/110 个测试通过；语句
  85.33%、分支 77.41%、函数 80.85%、行 86.26%。
- 构建后 `dist/app.json` 的 `entryPagePath` 为 `pages/login/index` 且没有
  `tabBar`；生成 dispatcher 包含单次 `return e.detail`，业务页面和表单组件
  生成脚本不再读取 `.detail`。
- 本轮没有重试微信开发者工具 E2E；此前记录的 `re-login`/websocket
  环境阻塞仍有效，不将静态或构建结果冒充运行时验收。

## 运行时审查加固（2026-07-29）

- Storage 键不存在仍返回空值，但真正的读取异常会向 Repository/Mutation
  传播；保存无法确认旧记录是否存在时不会执行任何写入。
- 暂存、发送验证码、校验验证码和最终持久化均通过前台会话操作守卫；过期
  会话不会调用动作回调，并跳转携带 `returnTo` 的登录页。
- 托管 CI 在 `pnpm build` 后执行 `pnpm verify:generated-runtime`，再执行
  `pnpm analyze:budget`；对应顺序受 smoke 测试保护。
- 聚焦 RED 捕获 4 个失败，最终 GREEN 为 4 个文件/22 个测试通过；`pnpm verify`
  退出 0，依次通过 prepare、应用与 E2E 类型检查、零警告 lint、stylelint、
  34 个文件/113 个测试、707 KB 构建、生成产物契约及包体预算。
- 本轮未重试 DevTools E2E，继续记录为外部 `re-login`/websocket 前置条件阻塞。

## 业务完整性最终审计修复（2026-07-29）

- 严格 TDD RED：7 个聚焦文件/33 个测试中出现 11 个预期失败，分别捕获篡改草稿覆盖认证企业、身份补丁可写、数值整数位溢出、宁波市无法反选、Query 取消未传播、缺少只读详情/真实成功页，以及 E2E 缺少冷启动、修改再暂存和截图定义。
- 聚焦 GREEN：8 个文件/36 个测试通过，并通过应用与 E2E 组合类型检查。
- `pnpm prepare`、`pnpm typecheck`、`pnpm lint`、`pnpm stylelint` 均退出 0；产品 lint 保持零警告。
- `pnpm test` 退出 0：34 个测试文件/124 个测试全部通过。
- `pnpm test:coverage` 退出 0：34 个测试文件/124 个测试通过；语句 85.12%、分支 77.18%、函数 81.17%、行 86.01%。
- `pnpm build` 退出 0，主包 714 KB；`pnpm verify:generated-runtime` 与 `pnpm analyze:budget` 均退出 0。
- 已提交记录现在通过独立 `mode=view` 只读确认页查看；成功页仅在 Query 返回当前企业的已提交记录后展示企业名称、提交时间与成功状态。企业四个归属字段只读且在草稿恢复/补丁后由认证会话重新断言。
- E2E 静态合约增加冷启动会话恢复、已提交记录修改再暂存，以及 `.tmp/e2e-login.png`/`.tmp/e2e-review.png` Driver 截图调用。本轮遵照最终审计要求没有重试 DevTools E2E；既有 `re-login`/websocket 外部阻塞仍有效，未生成基线、未声称运行时通过。

## 冷启动 E2E 语义修复（2026-07-29）

- 已核对安装的 `weapp-ide-cli`/`@weapp-vite/miniprogram-automator` 类型：`MiniProgramLike` 暴露 `callWxMethod`；本地微信 API 类型包含 `wx.restartMiniProgram({ path })`。
- TDD RED：Driver 与静态合约 2 个文件/7 个测试中有 2 个预期失败，证明原用例仅使用同一运行时的 `reLaunch`。
- GREEN：`MiniProgramDriver.restart` 调用 `callWxMethod('restartMiniProgram', { path: normalizedPath })` 并轮询等待目标页面；仅容忍重启过渡期间已知的协议超时或扩展上下文失效，其他调用错误继续失败。冷启动场景改用 `restart`。
- 聚焦 Driver/静态合约 2 个文件/9 个测试通过，包括重启调用响应失效后等待目标页面，以及不吞掉不支持的 API 错误；`pnpm typecheck:e2e` 与零警告 `pnpm lint` 通过。
- 最终 `pnpm test` 退出 0：34 个测试文件/127 个测试通过；`pnpm build` 退出 0，主包 714 KB；`pnpm verify:generated-runtime` 与 `pnpm analyze:budget` 均退出 0。
- 本轮没有连接或关闭微信开发者工具、没有修改安全设置，也没有重试现场 E2E；既有 `re-login`/websocket 阻塞仍为运行时未验收状态。

## DevTools 登录后运行时复核（2026-07-29）

- 用户完成登录后，微信开发者工具 RC `2.02.2607171` 能打开仓库根项目并在模拟器显示登录页；修复了生成 WXML 中可选链泄漏，构建后 `rg "\\?\\." dist -g "*.wxml"` 无匹配。
- TDD RED/GREEN：新增生成产物可选链断言、App Service Storage 清理、TDesign `loading/disabled` 可操作等待和嵌套组件树定位覆盖；最终聚焦 5 个文件/23 个测试通过。
- `pnpm verify` 退出 0：依次通过 prepare、应用与 E2E 类型检查、零警告 lint、stylelint、34 个测试文件/130 个测试、715 KB 构建、生成产物契约和包体预算。
- `pnpm test:coverage` 退出 0：34 个测试文件/130 个测试通过；语句 85.85%、分支 77.97%、函数 81.89%、行 86.57%。
- `git diff --check` 退出 0；仅报告工作区未来 LF→CRLF 转换提示，没有空白错误。
- 真实 Playwright/Automator 曾进入首个串行场景并生成 `.tmp/e2e-login.png`（4,141 字节），已人工检查为正常登录页；`.tmp/e2e-review.png` 未生成。
- `pnpm test:e2e` 仍未通过。当前 RC 的 `cli auto --auto-port 10535` 在前台可报告成功，但后台/工具进程中会以 0 退出且不持续监听 10535，或连接后首个 App 协议命令超时；因此 9 个串行场景没有完成全量验收。
- `wv screenshot`（通过 workspace 工具调用，目标 `pages/login/index`、输出 `.tmp/wv-login.png`）退出 `-1`/超时，明确报告“无法连接到当前项目的微信开发者工具自动化 websocket”；没有生成该截图。由于没有可用的 `wv screenshot` 当前图，`wv compare` 未执行，也未创建或更新视觉基线。
- 结论：静态、单元、覆盖率、构建和产物检查均通过；真实 DevTools E2E 与 `wv screenshot/compare` 仍是当前 RC 自动化服务的外部阻塞，不能标记为通过。
## Forguncy 8.0.4 JWT login verification — 2026-08-03

All commands below were run in `D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`. Secret values, connection strings, signing keys, and bootstrap credentials were neither printed nor recorded.

### Release unit tests

Command (run from `forguncy-server-api`):

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=normal"
```

- Exit code: `1`.
- Counts reported by the test runner: total `48`; passed `41`; failed `7`; skipped `0` (the runner did not print a skipped count, and `41 + 7 = 48`).
- The test host and both project assemblies built for Release, but all seven failures were in `JwtTokenServiceTests` because the test process could not load `System.IdentityModel.Tokens.Jwt, Version=6.8.0.0`.
- Failed tests: `CreateToken_contains_user_claims_and_validate_returns_them`; `ValidateToken_rejects_an_expired_token`; `ValidateToken_rejects_a_token_signed_with_another_key`; `ValidateToken_rejects_a_token_that_is_not_yet_valid`; `ValidateToken_rejects_a_malformed_token`; `ValidateToken_rejects_a_token_using_a_non_hs256_algorithm`; and `ValidateToken_rejects_a_token_with_another_issuer`.
- Read-only diagnostic: neither `tests\ForguncyServerApi.Tests\bin\Release\net6.0` nor the two Release `.deps.json` manifests contained a JWT/IdentityModel assembly entry. `ForguncyServerApi.csproj` references `System.IdentityModel.Tokens.Jwt.dll`, `Microsoft.IdentityModel.Tokens.dll`, and `Microsoft.IdentityModel.JsonWebTokens.dll` through `$(ForguncyBin)`. This is consistent with a Release test-output dependency problem; no source, project, dependency, or restore change was made.

### Release upload artifact

Command (run from `forguncy-server-api`):

```powershell
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Exit code: `0`.
- Output: `ForguncyServerApi -> ...\bin\Release\net6.0\ForguncyServerApi.dll`; `0` warnings and `0` errors.

Artifact listing command:

```powershell
Get-ChildItem .\bin\Release\net6.0 -File | Select-Object Name,Length
```

| Name | Length (bytes) |
|---|---:|
| `ForguncyServerApi.deps.json` | 443 |
| `ForguncyServerApi.dll` | 46592 |
| `ForguncyServerApi.pdb` | 27864 |

`ForguncyServerApi.dll` is present with the required custom-assembly name. The complete file listing contains no generated settings, credential, connection-string, key, or secret-bearing file.

### MySQL preflight and schema/login smoke

Read-only preflight command:

```powershell
Test-NetConnection -ComputerName 127.0.0.1 -Port 3306
```

- Exit code: `0`; `TcpTestSucceeded : True` for `127.0.0.1:3306`.
- `mysqld` processes were present, but no `mysql` command was available on `PATH`.
- The names (not values) of environment variables matching the permitted task-scoped/MySQL prefixes were checked; none were present.
- Blocker: no usable local MySQL client and no task-scoped credentials were available. `sql\001-create-database.sql` was not executed, `forguncy_auth.jwt_users` was not queried, and no real login request was sent. The schema script itself exists (`98` bytes).

### Active Forguncy designer/runtime check

- Read-only process checks initially found a Forguncy 8.0.4 designer executable, but it did not expose an independently targetable designer window.
- Windows-app inspection found two visible designer windows, both identified in their titles as Forguncy `10.0.103`, not 8.0.4. The subsequently refreshed 8.0.4 process query no longer returned a usable window.
- Blocker: no usable, active Forguncy 8.0.4 designer/app was available for a version-correct upload. The Release DLL was not uploaded to the visible 10.x projects.
- Consequently, no `/customapi/authapi/login` HTTP response, database-backed bootstrap login, or absence check for `/customapi/authapi/issue` and `/customapi/authapi/validate` was observed. These runtime checks are not passed.

### Unresolved blockers

1. MySQL listens locally, but the scoped schema/login smoke is blocked by the absence of both a usable local client and task-scoped credentials.
2. A visible, independently targetable Forguncy 8.0.4 app is unavailable; only 10.0.103 designer windows were observed, so no upload or HTTP route verification was performed.

## Forguncy 8.0.4 Release JWT test-runtime fix — 2026-08-03

All commands below were run in `D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`. No source behavior, routes, packages, credentials, production references, or upload artifacts were changed.

### Baseline and test-only fix

The original Task 7 Release test run failed with exit code `1`: total `48`, passed `41`, failed `7`. Every failure was in `JwtTokenServiceTests` because the test host could not load `System.IdentityModel.Tokens.Jwt, Version=6.8.0.0`.

`dotnet clean .\ForguncyServerApi.sln --configuration Release` exited `0` and removed only generated Release `bin`/`obj` output. The installed .NET 6 SDK rejects `--no-restore` for `dotnet clean`, so no unsupported switch was used for that cleanup command.

Only `forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj` changed. It now has an overridable `ForguncyBin` property defaulting to `D:\Program Files\Forguncy 8.0.4\Website\bin` and test-only `Private=true` references to these existing host files:

- `System.IdentityModel.Tokens.Jwt.dll`
- `Microsoft.IdentityModel.Tokens.dll`
- `Microsoft.IdentityModel.JsonWebTokens.dll`
- `Microsoft.IdentityModel.Logging.dll`

The production project's host references remain `Private=false`.

### Release unit-test rerun

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=normal"
```

- Exit code: `0`.
- Counts: total `48`; passed `48`; failed `0`; skipped `0` (the runner did not print a skipped count, and all 48 discovered tests passed).
- The seven `JwtTokenServiceTests` now execute and pass in a clean Release test output.

### Release production artifact

```powershell
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
Get-ChildItem .\bin\Release\net6.0 -File | Select-Object Name,Length
```

- Build exit code: `0` with `0` warnings and `0` errors.

| Name | Length (bytes) |
|---|---:|
| `ForguncyServerApi.deps.json` | 443 |
| `ForguncyServerApi.dll` | 46592 |
| `ForguncyServerApi.pdb` | 27864 |

The production artifact contains zero copied host IdentityModel DLLs and zero secret-named files. The added references are therefore confined to the test output.

### Remaining MySQL and designer blockers

The JWT test-output blocker is resolved. The prior runtime blockers remain unchanged: no usable local MySQL client or task-scoped credentials are available for schema/login smoke, and no independently targetable Forguncy 8.0.4 designer/app is available (only 10.0.103 designer windows were previously observed). No database action, upload, or HTTP route verification was attempted by this fix.

## Final verification after the API-boundary fix — 2026-08-03

The verified code baseline was commit `01a36d859a843f6a415fc088f9e980ef098f6d0f`
(`01a36d8 fix: cover login request read failures`). This was the code HEAD before
the documentation-only commit that records this final evidence.

### Current Release unit tests

Command (run from `forguncy-server-api`):

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=normal" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Exit code: `0`.
- Counts: total `54`; passed `54`; failed `0`; skipped `0`.

### Current Release production build and artifact

Command (run from `forguncy-server-api`):

```powershell
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Exit code: `0`.
- Result: Release production build succeeded with `0` warnings and `0` errors
  using the Forguncy 8.0.4 `ForguncyBin` path shown above.

Artifact listing command:

```powershell
Get-ChildItem .\bin\Release\net6.0 -File | Select-Object Name,Length
```

| Name | Length (bytes) |
|---|---:|
| `ForguncyServerApi.deps.json` | 443 |
| `ForguncyServerApi.dll` | 48640 |
| `ForguncyServerApi.pdb` | 28200 |

The clean current-code build contained only these three production artifact
files. The earlier `46592`-byte DLL and `27864`-byte PDB listing is retained in
the historical evidence above; it does not describe the clean `01a36d8` build.

### Repository and documentation checks

- `git diff --check` passed with exit code `0`.
- A sanitized scan of the current tree and reachable feature history found no
  user-provided credential literal. No credential value was printed or
  reproduced during the scan or in this report.
- Focused README/report phrase scans passed for the PowerShell-compatible
  database command, HTTPS/trusted-boundary warning, code baseline, test/build
  counts, artifact names, and explicit runtime blockers.

### Remaining runtime blockers

1. MySQL runtime verification at `127.0.0.1:3306` remains blocked: no usable MySQL client or task-scoped credentials are available. No schema, database-backed login, or live MySQL check was performed.
2. Upload and HTTP verification remain blocked because no usable, active Forguncy 8.0.4 designer/runtime is available. No DLL upload, live login request, direct HTTP request, or route-absence smoke check was performed.

These blockers are not passes, and the unit/build evidence above is not a claim of live MySQL, HTTP, upload, or Forguncy runtime verification.

## Forguncy config connection documentation and final verification - 2026-08-04

All commands below were run in
`D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`. No
connection string, credential, signing key, or bootstrap value was printed or
recorded.

### Documentation assertions (RED then GREEN)

Before editing `forguncy-server-api/README.md`, focused `rg` scans found the
old `FGC_AUTH_MYSQL_CONNECTION` environment-setting command, while the exact
`config.item='ssl'` and `config table` source phrases were absent. This was the
expected RED state. The generic word `value` already appeared elsewhere in the
README, so it was not treated as proof of the required config-source guidance.

After the edit, focused scans verified that the README contains the Forguncy
config table source, `item='ssl'`, `value`, and the existing HTTPS/trusted
network-boundary warning. Separate absence scans confirmed that neither the old
`FGC_AUTH_MYSQL_CONNECTION` setting command nor its former required-variable
wording remains. The documentation states that `enable` is intentionally not a
lookup condition.

### Release unit tests

Command (run from `forguncy-server-api`):

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=normal" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Exit code: `0`.
- Test runner result: total `63`; passed `63`; failed `0`.

### Release production build and artifact

Command (run from `forguncy-server-api`):

```powershell
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
Get-ChildItem .\bin\Release\net6.0 -File | Select-Object Name,Length
```

- Build exit code: `0`.
- Build result: `0` warnings and `0` errors.

| Name | Length (bytes) |
|---|---:|
| `ForguncyServerApi.deps.json` | 443 |
| `ForguncyServerApi.dll` | 49664 |
| `ForguncyServerApi.pdb` | 28424 |

### Reachable-history credential scan

A read-only scan over revisions reachable from `HEAD` searched for MySQL-style
connection strings containing a host/source and a user or password field. It
reported `22` candidate file revisions. No candidate filename content or value
was printed or recorded, and this pattern-only scan does not classify those
historical candidates as live credentials. The Task 3 README and verification
changes contain no connection-string or credential literal.

### Runtime boundaries

This evidence is limited to documentation assertions, unit tests, and the
Release artifact. No live MySQL schema, database-backed login, active Forguncy
8.0.4 designer upload, or HTTP login request was performed. The existing
blockers remain: no usable local MySQL client or task-scoped credentials, and
no usable active Forguncy 8.0.4 designer/runtime. These are not passes.

## Forguncy auth final-review cache fix - 2026-08-04

All commands below were run in
`D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`. No
connection string, credential, signing key, or bootstrap value was printed or
recorded.

### Focused RED/GREEN coverage

The initial focused Release run exited `1` with `13` tests discovered: `9`
passed and `4` failed for the expected reasons. The public `AuthOptions`
constructor assertion found the obsolete second overload, and the three cache
tests could not load the not-yet-implemented cache type.

After the implementation, the focused Release run exited `0`: `27` tests
passed, with `0` failed and `0` skipped. The selection covered `AuthOptions`,
the retryable async cache, the public auth API surface, and database context
initialization behavior.

### Full Release unit tests

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=normal" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Exit code: `0`.
- Test runner result: total `67`; passed `67`; failed `0`; skipped `0`.

### Release production build

```powershell
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Exit code: `0`.
- Result: Release production build succeeded with `0` warnings and `0` errors.

This verification did not use a live MySQL database or Forguncy runtime and
does not claim an uploaded or HTTP-observed login flow.

## Shared initialization cancellation fix - 2026-08-04

The new regression test first failed against the cached implementation: the
focused run had `1` failed and `3` passed because the cancellation-aware cache
overload did not exist. After the fix, the focused Release run passed `4/4`.
The test verifies that one canceled waiter does not cancel the shared
initialization observed by another waiter.

The full Release suite then passed `68/68` with `0` failures and `0` skipped.
The Release production build completed with `0` warnings and `0` errors, and
`git diff --check` completed successfully. No live MySQL, Forguncy designer,
upload, or HTTP verification was performed.

## c_userinfo bootstrap removal and deployment evidence - 2026-08-04

All commands below were run in
`D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`. No live
database operation, Forguncy upload, or HTTP request was performed, and no
credential or connection-string value was introduced or recorded.

### TDD RED/GREEN evidence

The unchanged focused baseline passed `16/16`. After updating the required
configuration and API/source-surface assertions, the exact focused Release
filter exited `1`: total `17`, passed `13`, failed `4`. The failures identified
the obsolete five-argument `AuthOptions` constructor, bootstrap environment
reads, the initializer type/startup schema write, and legacy database guidance.

The first GREEN rerun found one stale test fixture that still assigned the
removed `AuthUser.IsEnabled` compatibility field. The fixture was updated to
the real `c_userinfo.isopen` model. The exact focused filter then exited `0`:
total `17`, passed `17`, failed `0`, skipped `0`.

```powershell
dotnet test .\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~AuthOptionsTests|FullyQualifiedName~AuthApiSurfaceTests" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

### Final Release unit tests and build

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=minimal" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

- Final test exit code: `0`; total `62`, passed `62`, failed `0`, skipped `0`.
- Final build exit code: `0`; `0` warnings and `0` errors.

The final `bin\Release\net6.0` production artifact listing was:

| Name | Length (bytes) |
|---|---:|
| `ForguncyServerApi.deps.json` | 443 |
| `ForguncyServerApi.dll` | 43008 |
| `ForguncyServerApi.pdb` | 27484 |

### Source and repository checks

A case-insensitive scan of maintained production `*.cs`, `*.md`, and `*.sql`
under `forguncy-server-api`, excluding tests and generated `bin`/`obj` output,
found no stale legacy table, PBKDF2, initializer, schema-creation, bootstrap
environment, or deleted SQL-script guidance. `git diff --check` exited `0`;
Git printed only expected LF-to-CRLF working-copy notices and reported no
whitespace errors.

The verified deployment contract is read-only: Forguncy supplies the existing
database and `c_userinfo` table selected through `config.item='ssl'`.
`username` maps to `creditCode`, passwords use lowercase middle-16 MD5, and
`isopen` must equal integer `1`. The API does not create, alter, seed, or
initialize database content.

## c_userinfo MD5 login refactor - 2026-08-04

The Task 3 RED run was intentionally executed before removing the legacy
initializer. The focused configuration/API-surface run discovered `17` tests:
`13` passed and `4` failed on the expected obsolete constructor, bootstrap
environment reads, initializer type, and legacy deployment guidance.

After the refactor, the focused Release run was:

```powershell
dotnet test .\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~AuthOptionsTests|FullyQualifiedName~AuthApiSurfaceTests|FullyQualifiedName~AuthDbContextTests" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin' --logger "console;verbosity=minimal"
```

- Exit code: `0`.
- Result: `21` passed, `0` failed, `0` skipped.

The full Release suite then passed `62/62` with `0` failures and `0` skipped:

```powershell
dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore --logger "console;verbosity=minimal" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

The production Release build passed with `0` warnings and `0` errors:

```powershell
dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

The resulting `bin\Release\net6.0` artifact listing was:

| Name | Length (bytes) |
|---|---:|
| `ForguncyServerApi.deps.json` | 443 |
| `ForguncyServerApi.dll` | 43008 |
| `ForguncyServerApi.pdb` | 27484 |

`git diff --check` completed with exit code `0`. A source scan over production
files (excluding tests and generated `bin`/`obj`) found no
`AuthDbInitializer`, `EnsureCreated`, `jwt_users`, bootstrap environment,
`forguncy_auth`, or PBKDF2 references. No live MySQL, Forguncy upload, or HTTP
verification was performed.

## Forguncy 8.0.4 .NET Framework 4.7.2 migration - 2026-08-04

Commands run from `D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`:

- `dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release` exited `0`; 62 tests passed, 0 failed, 0 skipped.
- `dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore` exited `0`; 0 warnings and 0 errors.
- A stale API scan found no `net6.0`, `FrameworkReference`, `System.Text.Json`, `ArgumentNullException.ThrowIfNull`, `MD5.HashData`, `Convert.ToHexString`, `Task.WaitAsync`, `HasJsonContentType`, or `ServerVersion.AutoDetect` references in the production project outside generated `bin`/`obj`.
- Built metadata confirmed `ForguncyServerApi.dll` targets `.NETFramework,Version=v4.7.2`; EF Core and Pomelo target `.NETStandard,Version=v2.0`; MySqlConnector targets `.NETFramework,Version=v4.7.1`; Newtonsoft.Json targets `.NETFramework,Version=v4.5`; and the Forguncy SDK reference is version `8.0.4.0`.
- `git diff --check` exited `0`; only expected line-ending notices were emitted.
- Runtime DLL upload, live Forguncy hosting, and live MySQL/HTTP login verification were not performed.

## SqlSugar 5.1.4.111 database migration - 2026-08-05

- The focused red test first failed because `AuthSqlSugarClientFactory` did not exist.
- `dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --filter FullyQualifiedName~SqlSugarPersistenceTests` exited `0`; 3 tests passed.
- `dotnet clean .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release` exited `0` to remove the previous Release output.
- `dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore` exited `0`; 0 warnings and 0 errors.
- `dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release` exited `0`; 61 tests passed, 0 failed, 0 skipped.
- Resolved production database packages are exactly `SqlSugar 5.1.4.111` and `MySql.Data 8.0.29`; the Release output contains no EF Core, Pomelo, or MySqlConnector DLLs.
- Release assembly metadata confirmed `SqlSugar.dll` assembly/file version `5.1.4.111` and `MySql.Data.dll` assembly/file version `8.0.29.0`.
- Live Forguncy upload and live MySQL login verification were not performed.

## MySql.Data driver update - 2026-08-05

- Updated the production and test projects from `MySql.Data 8.0.29` to the requested `MySql.Data 8.0.30`; `SqlSugar` remains `5.1.4.111`.
- The Release output was cleaned and rebuilt; the resulting `MySql.Data.dll` metadata was verified as version `8.0.30.0`.
- Final serial verification: production build exited `0` with 0 warnings and 0 errors; full test run exited `0` with 61/61 tests passed; the output contained no EF Core, Pomelo, or MySqlConnector DLLs.

## Forguncy DLL version audit - 2026-08-05

- Compared all 23 managed DLLs in `forguncy-server-api\bin\Release\net472` against same-name DLLs in `D:\Program Files\Forguncy 8.0.4\Website\bin` and, where the SDK dependency is kept in the companion directory, `Website\designerBin`.
- 14 same-name DLLs matched on both AssemblyVersion and FileVersion; 0 same-name DLLs differed.
- 9 DLLs were new dependencies absent from the Forguncy directories: the custom API, `SqlSugar 5.1.4.111`, `MySql.Data 8.0.30`, and their MySQL compression/protocol dependencies. These must be uploaded with the API DLL.

## Forguncy custom API discovery compatibility fix - 2026-08-05

- Added a red reflection-surface test. Before the fix, `ForguncyServerApi.dll`
  exposed `AuthApi` plus 17 implementation types; the test failed as expected.
- Made database, JWT, configuration, and application implementation types
  internal, leaving only `ForguncyServerApi.Api.AuthApi` exported. The test then
  passed.
- Moved the logging implementation out of `AuthApi`. The API type's reflected
  fields and method signatures no longer reference
  `Microsoft.Extensions.Logging.Abstractions`, which was absent from the
  Forguncy 8.0.4 designer directory.
- Full Release test suite exited `0`; 63 tests passed, 0 failed, 0 skipped.
- Release build exited `0`; 0 warnings and 0 errors.
- An isolated reflection probe using only the rebuilt API DLL and
  `Website\designerBin\GrapeCity.Forguncy.ServerApi.dll` reported one exported
  type, successful `AuthApi` activation, a parameterless `Task Login` method,
  and the `[Post]` attribute.
- The DLL version audit still reports 23 output DLLs, 14 exact host matches,
  and 0 same-name mismatches.
- Live upload and live HTTP login verification remain pending; the designer
  process was not modified by this diagnostic run.

## Public implementation surface requested - 2026-08-05

- Restored `public` visibility for the application, configuration, domain,
  infrastructure, security, request-reader, cache, and diagnostics types.
- The compiler compatibility shim `IsExternalInit` is also public, so the
  maintained production source contains no internal type declarations.
- The focused public-surface test was red before the visibility change and
  passed afterward; the rebuilt assembly exposes 21 public types.
- Full Release test suite exited `0`; 63 tests passed, 0 failed, 0 skipped.
- Release build exited `0`; 0 warnings and 0 errors.
- A bare-DLL designer probe now correctly fails on the expected public
  dependency requirement (`Microsoft.Extensions.Logging.Abstractions 3.1.7.0`).
  A probe with the complete Release DLL bundle reports 21 exported types,
  successful `AuthApi` activation, and one `[Post]` parameterless `Task Login`
  route.

## Forguncy JWT refresh documentation and release verification - 2026-08-06

Worktree: `D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`

Scope for this cycle:

- Updated `forguncy-server-api/README.md` to document both `login` and `refresh`.
- Updated `forguncy-server-api/tests/ForguncyServerApi.Tests/Api/AuthApiSurfaceTests.cs` with README contract assertions before editing the README.
- No live Forguncy designer upload, host interaction, or HTTP round-trip was claimed or observed in this cycle.
- Secrets, connection strings, user passwords, and signing keys were not printed or recorded.

### Focused RED

Command:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~AuthApiSurfaceTests" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code: `1`

Output:

```text
  ForguncyServerApi -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
  ForguncyServerApi.Tests -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\tests\ForguncyServerApi.Tests\bin\Release\net472\ForguncyServerApi.Tests.dll
D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\tests\ForguncyServerApi.Tests\bin\Release\net472\ForguncyServerApi.Tests.dll (.NETFramework,Version=v4.7.2)的测试运行
VSTest 版本 17.14.0 (x64)

正在启动测试执行，请稍候...
总共 1 个测试文件与指定模式相匹配。
  失败 ForguncyServerApi.Tests.Api.AuthApiSurfaceTests.Readme_documents_refresh_route_request_response_and_stateless_limitations [3 ms]
  错误消息:
   Assert.Contains() Failure
Not found: POST /customapi/authapi/refresh
...
失败!  - 失败:     1，通过:    16，已跳过:     0，总计:    17，持续时间: 1 s - ForguncyServerApi.Tests.dll (net472)

有可用的工作负载更新。有关详细信息，请运行 `dotnet workload list`。
[xUnit.net 00:00:05.40]     ForguncyServerApi.Tests.Api.AuthApiSurfaceTests.Readme_documents_refresh_route_request_response_and_stateless_limitations [FAIL]
```

Observed RED reason: the README still documented only `POST /customapi/authapi/login` and explicitly said the API did not expose refresh.

### Focused GREEN

Command:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~AuthApiSurfaceTests" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code: `0`

Output:

```text
  ForguncyServerApi -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
  ForguncyServerApi.Tests -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\tests\ForguncyServerApi.Tests\bin\Release\net472\ForguncyServerApi.Tests.dll
D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\tests\ForguncyServerApi.Tests\bin\Release\net472\ForguncyServerApi.Tests.dll (.NETFramework,Version=v4.7.2)的测试运行
VSTest 版本 17.14.0 (x64)

正在启动测试执行，请稍候...
总共 1 个测试文件与指定模式相匹配。

已通过! - 失败:     0，通过:    17，已跳过:     0，总计:    17，持续时间: 1 s - ForguncyServerApi.Tests.dll (net472)

有可用的工作负载更新。有关详细信息，请运行 `dotnet workload list`。
```

### Full Release test

Command:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code: `0`

Output:

```text
  ForguncyServerApi -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
  ForguncyServerApi.Tests -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\tests\ForguncyServerApi.Tests\bin\Release\net472\ForguncyServerApi.Tests.dll
D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\tests\ForguncyServerApi.Tests\bin\Release\net472\ForguncyServerApi.Tests.dll (.NETFramework,Version=v4.7.2)的测试运行
VSTest 版本 17.14.0 (x64)

正在启动测试执行，请稍候...
总共 1 个测试文件与指定模式相匹配。

已通过! - 失败:     0，通过:   107，已跳过:     0，总计:   107，持续时间: 1 s - ForguncyServerApi.Tests.dll (net472)

有可用的工作负载更新。有关详细信息，请运行 `dotnet workload list`。
```

### Release build

Command:

```powershell
dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code: `0`

Output:

```text
  ForguncyServerApi -> D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll

已成功生成。
    0 个警告
    0 个错误

已用时间 00:00:00.80

有可用的工作负载更新。有关详细信息，请运行 `dotnet workload list`。
```

Final DLL path:

```text
D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
```

### Reflection check against the Forguncy 8.0.4 SDK assembly

Command:

```powershell
$dllDir = 'D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472'
$forguncyBin = 'D:\Program Files\Forguncy 8.0.4\Website\bin'
$forguncyAssembly = Join-Path $forguncyBin 'GrapeCity.Forguncy.ServerApi.dll'
[void][System.Reflection.Assembly]::LoadFrom($forguncyAssembly)
Get-ChildItem -LiteralPath $dllDir -Filter '*.dll' | ForEach-Object {
    [void][System.Reflection.Assembly]::LoadFrom($_.FullName)
}
$assembly = [System.Reflection.Assembly]::LoadFrom((Join-Path $dllDir 'ForguncyServerApi.dll'))
$type = $assembly.GetType('ForguncyServerApi.Api.AuthApi', $true)
Write-Output ("DLL=" + (Join-Path $dllDir 'ForguncyServerApi.dll'))
Write-Output ("TYPE=" + $type.FullName)
Write-Output ("BASE=" + $type.BaseType.FullName)
foreach ($method in ($type.GetMethods([System.Reflection.BindingFlags]'Public, Instance, DeclaredOnly') | Where-Object { $_.Name -in @('Login', 'Refresh') } | Sort-Object Name)) {
    $hasPost = [bool]($method.GetCustomAttributes($false) | Where-Object { $_.GetType().FullName -eq 'GrapeCity.Forguncy.ServerApi.PostAttribute' })
    $paramCount = $method.GetParameters().Count
    Write-Output (("METHOD={0};RET={1};PARAMS={2};POST={3}" -f $method.Name, $method.ReturnType.FullName, $paramCount, $hasPost))
}
```

Exit code: `0`

Output:

```text
DLL=D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
TYPE=ForguncyServerApi.Api.AuthApi
BASE=GrapeCity.Forguncy.ServerApi.ForguncyApi
METHOD=Login;RET=System.Threading.Tasks.Task;PARAMS=0;POST=True
METHOD=Refresh;RET=System.Threading.Tasks.Task;PARAMS=0;POST=True
```

### Diff check

Command:

```powershell
git diff --check
```

Exit code: `0`

Output:

```text
warning: in the working copy of 'forguncy-server-api/README.md', LF will be replaced by CRLF the next time Git touches it
warning: in the working copy of 'forguncy-server-api/tests/ForguncyServerApi.Tests/Api/AuthApiSurfaceTests.cs', LF will be replaced by CRLF the next time Git touches it
```

Observed result: no whitespace or patch-format errors; only Git line-ending warnings for the edited tracked files.

## 全面视觉重构验收（2026-07-31）

- 视觉范围：登录页、企业工作台、五步填报、确认提交、提交成功、错误、
  空状态、加载状态、验证码弹窗与公共页面骨架均已统一为蓝白渐变、规划插画、
  悬浮卡片和清晰步骤层级；业务仍为项目真实五步，没有加入参考图中的注册、
  忘记密码、图形验证码或附件上传。
- TDD RED：`pnpm exec vitest run tests/smoke/visual-system.test.ts` 退出 1，
  3/3 测试按预期失败，分别捕获缺少规划插画/登录文案、缺少共享视觉令牌、
  以及旧步骤名称和旧进度结构。
- TDD GREEN：同一聚焦命令退出 0，1 个文件/3 个测试通过。
- `pnpm verify` 退出 0：依次通过 `prepare`、应用与 E2E 类型检查、零警告
  `lint`、`stylelint`、35 个测试文件/133 个测试、微信小程序构建、生成产物
  契约和包体预算；主包为 753 KB。
- `pnpm test:coverage` 退出 0：35 个测试文件/133 个测试通过；语句
  85.85%、分支 77.97%、函数 81.89%、行 86.57%。
- 插画源文件经压缩后为 `src/assets/land-planning-hero.webp`（20,054 字节）；
  构建实际输出 `dist/land-planning-hero-eqexouqf.webp`，不是悬空模板路径。
- 实现阶段提交为 `55ef3da feat: redesign land demand mini program`；
  用户已有的 `skills-lock.json` 修改没有暂存或提交。

### 本轮微信开发者工具运行时结果

- `pnpm test:e2e` 退出 1：9 个串行用例中首个用例连接
  `ws://127.0.0.1:9643` 失败，1 个失败、其余 8 个未运行；错误明确要求目标
  项目窗口以自动化模式打开。
- `pnpm open` 与
  `pnpm exec wv open . --non-interactive --no-mcp --debug` 均在等待
  DevTools 时超时，现场未出现可连接的 9643 监听端口。
- `pnpm exec wv screenshot --project ./dist --page pages/login/index
  --output .tmp/login-redesign.png --json` 退出 1，报告“无法连接到当前项目的
  微信开发者工具自动化 websocket”，没有生成截图。
- 因没有新的真实运行时截图，`wv compare` 未执行，也没有创建或更新视觉基线。
  当前结论为静态、单元、类型、构建与包体门禁通过；DevTools E2E 和运行时
  截图受外部自动化连接前置条件阻塞，不能标记为通过。

## DevTools 控制台与运行时稳定性复核（2026-07-31）

- 修复 Summer Compiler 虚拟 slot wrapper、页面属性类型、空 Query 记录、
  TDesign 弹窗属性、冷启动认证恢复及 App Service 自动化连接问题；生成产物
  不再包含可执行的 `wx.getSystemInfoSync` 调用。
- 登录、工作台、五步填报、提交成功和错误页完成加载后逐页预检；产品控制台
  警告/错误关键字扫描为 0。MCP 连接预检自身触发的系统 API 弃用提示不来自
  产品产物，未计作产品通过证据。
- 独立 Automator 端口 `9651` 上运行 `pnpm test:e2e`，退出 0：9 个串行
  场景全部通过，耗时 46.8 秒；覆盖登录、草稿恢复、冷启动会话、字段显隐、
  园区/行业选择、融资校验、提交查看及修改再保存。
- E2E 完成后扫描 6 份本轮 DevTools 运行时日志，Summer Compiler、WXML
  缺失、组件属性不兼容、Query `undefined` 和产品系统 API 弃用等关键字命中
  数均为 0。
- 最终 `pnpm verify` 退出 0：`prepare`、应用与 E2E 类型检查、零警告
  `lint`、`stylelint`、35 个测试文件/149 个测试、微信小程序构建、生成产物
  契约和包体预算全部通过；主包为 749 KB。
- 登录页截图仅在页面就绪和控制台预检完成后采集；测试夹具只断开自己的
  Automator 连接，不关闭用户已打开的微信开发者工具。

## UI 修正与控制台清零复核（2026-07-31，本轮实际结果）

- 关闭并重新打开当前项目后，确认微信开发者工具服务端口为 `40637`、
  Automator 端口为 `9651`；避免使用旧的内存编译结果。
- 修正首页插画为完整铺满 hero 的 `aspectFit`，填报页使用紧凑骨架；步骤条
  改为五等分且不横向溢出，底部操作栏改为固定吸底；详情页和成功页改用
  `replace`，避免复用旧页面实例造成 `routeReady` 未初始化、详情页卡住。
- TDesign 输入、单选、行业级联和弹窗属性均提供首帧可用的字符串/数组；逐页
  Automator console/exception 扫描结果：登录页、工作台、填报页、成功页及
  填报各步骤/验证码弹窗均为 `warnings=[]`、`exceptions=[]`。成功页因当前
  测试记录为草稿而按业务守卫返回工作台，仍无警告或异常。
- `pnpm test:e2e` 退出码 0：9/9 串行场景通过，耗时 49.3 秒，包含最终验证
  提交、成功页、详情页查看及修改再保存。
- `pnpm verify` 退出码 0（71 秒）：35 个测试文件、152 个测试通过；应用与
  E2E 类型检查、零警告 lint、stylelint、生成运行时契约和包体预算均通过；
  微信小程序主包 739 KB。
- 实际检查截图：`.tmp/e2e-login.png`、`.tmp/e2e-home-latest.png`、
  `.tmp/e2e-basic-latest.png`、`.tmp/e2e-review.png`；均在页面就绪后采集。

## 首页与填报页视觉复核（2026-07-31，本轮最终结果）

- 首页 hero 使用 `aspectFill` 配合右侧定位（`left: 5%`、`width: 108%`），
  插画定位点与参考图保持右侧构图，避免原先 `aspectFit` 留白导致的错位。
- 五步进度条将圆点、连接线、文字拆分为独立布局：五等分节点、连接线不再占用
  圆点宽度，文字 `text-align: center` 且不横向溢出。
- 填报步骤组件启用 `styleIsolation: 'apply-shared'`，使共享的白色卡片、
  `32rpx` 圆角、标题蓝色竖标、卡片阴影在真实运行时生效；底部操作区继续固定吸底。
- `pnpm vitest run tests/unit/components/land-demand-wizard.test.ts tests/smoke/visual-system.test.ts`：
  2 个测试文件、18 个测试通过。
- `pnpm verify`：退出码 0，35 个测试文件、153 个测试通过；应用/E2E 类型检查、
  零警告 lint、stylelint、739 KB 主包构建、生成运行时契约和包体预算均通过，耗时
  66.5 秒。
- 构建后真实运行时逐页扫描（登录、首页、填报第 1–5 步、成功页，监听 Automator
  `console` 与 `exception`）：`warnings=[]`、`exceptions=[]`。
- 微信开发者工具服务端口 `40637`、Automator `9651`；完整 `pnpm test:e2e`
  首次因会话协议超时失败，关闭并重新打开同一端口后重试退出码 0，9/9 场景通过，
  用时 49.3 秒。
- 最终截图：`.tmp/home-final.png`、`.tmp/fill-final.png`、`.tmp/e2e-login.png`、
  `.tmp/e2e-review.png`，均在页面完成渲染后采集并人工核对。

## 登录、工作台与提交链路最终复核（2026-07-31，本轮实际结果）

- 登录页插画右移量调整为稳定的参考构图，并为用户名、密码输入补齐用户和锁图标；
  工作台移除重复规划插画，退出操作改为紧凑原生按钮，进度条使用 1–5 等分节点，
  按 Store 中的本地草稿当前步骤高亮并显示“当前第 N 步 / 共 5 步”。
- 填报页根容器为固定底栏预留 `220rpx` 底部空间；确认页“修改”改为紧凑胶囊操作，
  与标题垂直居中且不再挤出右侧空白；验证码弹窗链路由真实 E2E 覆盖。
- `pnpm stylelint`、`pnpm lint` 均退出 0；聚焦视觉/向导/确认测试为 3 个文件、
  23 个测试通过。
- 最终 `pnpm verify` 退出 0（59.3 秒）：35 个测试文件、153 个测试通过；
  应用与 E2E 类型检查、零警告 lint、stylelint、微信构建、生成运行时契约和包体预算
  全部通过，主包 743 KB。
- 构建后关闭并重开微信开发者工具（服务端口 `40637`、Automator `9651`），
  逐页扫描登录、工作台和填报第 1–5 步，运行时结果为
  `RUNTIME_BLOCKING=[]`；成功页直接访问因业务守卫返回工作台，未产生异常。
- 最终 `pnpm test:e2e` 退出 0：9/9 场景通过（48.0 秒），包含验证码弹窗出现、
  输入 `123456`、验证提交、成功页、详情查看及修改再保存。
- 页面完成渲染后采集并人工复核：`.tmp/login-visual-current.png`、
  `.tmp/home-visual-current.png`、`.tmp/fill-visual-current.png`；其中填报截图已滚动
  至底部，内容卡片与固定底栏之间可见留白。用户已有的 `skills-lock.json` 未暂存。

## UI 重构与运行时复核（2026-08-03，本轮最终结果）

- `pnpm verify` 退出 0（57.4 秒）：35 个测试文件、153 个单元测试通过；类型检查、
  零警告 lint、stylelint、微信构建、生成运行时契约和包体预算全部通过，主包 766 KB。
- 微信开发者工具服务端口为 `40637`，Automator 端口为 `9643`。构建后重新打开项目，
  扫描登录、工作台、填报第 1–5 步和成功页，控制台结果为 `RUNTIME_BLOCKING=[]`。
- 清理运行时日志后执行 `pnpm test:e2e`，退出 0：9/9 场景通过（48.1 秒），覆盖当前步骤
  必填拦截、融资条件、验证码弹窗、输入 `123456`、验证提交、成功页、详情查看和修改再保存。
- 实机截图已写入正确目录 `C:\Users\hp\.codex\worktrees\f809\weapp-vite-template\.tmp`：
  `login-visual-current.png`、`home-visual-current.png`、`fill-visual-current.png`、
  `verification-dialog-current.png`；截图确认插画、输入图标、日期区间、步骤进度、底栏留白和
  验证码弹窗正文均已渲染。
- `skills-lock.json` 为用户已有修改，未暂存。

## 登录与验证码对齐复核（2026-08-03，本轮结果）

- 登录页已移除“演示环境”角标和底部本地提示；用户名/密码图标改为固定高度的
  TDesign `prefix-icon` 插槽容器，输入文字与图标垂直居中。
- 验证码弹窗将“验”图标移入标题插槽与标题同排，验证码输入、Mock 验证码和底部操作
  使用 TDesign 内容/按钮插槽并保持等宽布局。
- `pnpm test:e2e` 退出 0：9/9 场景通过（约 1.1 分钟）。
- `pnpm verify` 退出 0（60.7 秒）：35 个测试文件、153 个测试通过，主包 766 KB。
- 构建后运行时扫描结果为 `RUNTIME_PATH=pages/home/index`、`RUNTIME_BLOCKING=[]`；
  最新截图为 `.tmp/login-visual-current.png` 与 `.tmp/verification-dialog-current.png`。

## 验证码弹窗 footer 溢出修复（2026-08-03，本轮最终结果）

- footer 的取消/确认插槽改为显式 flex 容器，内部 TDesign 按钮使用 `block` 填充各自半区，
  修复确认按钮超出弹窗右边界的问题。
- 修复后实机截图确认按钮完整位于弹窗内，验证码提交按钮仍可被自动化定位。
- `pnpm test:e2e` 退出 0：9/9 场景通过（约 1.4 分钟）。
- `pnpm verify` 退出 0（57.8 秒）：35 个测试文件、153 个测试通过，主包 766 KB。
- 构建后运行时扫描结果：`RUNTIME_PATH=pages/home/index`、`RUNTIME_BLOCKING=[]`。

## 验证码输入类 Dialog 对齐官方实现（2026-08-03，本轮最终结果）

- 验证码弹窗 footer 改为 TDesign `t-dialog` 原生 `confirm-btn` / `cancel-btn` 对象配置，
  显式使用 `button-layout="horizontal"`；输入内容继续通过 `content` slot 承载业务字段。
- 移除 footer 内嵌自定义 `t-button` 和手写 flex 宽度，避免小程序 slot 包裹层导致按钮溢出、重叠。
- 使用 TDesign `tId` 保留验证码提交的稳定运行时定位，提交事件改由 `t-dialog` 的 `confirm` 事件触发。
- `pnpm test:e2e` 退出 0：9/9 场景通过（50.1 秒）。
- `pnpm verify` 退出 0（47.8 秒）：35 个测试文件、153 个测试通过，主包 766 KB。
- 构建后运行时扫描结果：`RUNTIME_PATH=pages/home/index`、`RUNTIME_BLOCKING=[]`。
- 最新验证码弹窗截图：`.tmp/verification-dialog-native.png`。

## 首页步骤轨道与已填步骤跳转（2026-08-03，本轮最终结果）

- 首页五步进度轨道改为五列等宽布局，连接线从节点中心延伸，已填步骤增加可选中态；
  `.tmp/home-step-selection.png` 为实机截图。
- 已填进度以内的节点可点击选择；点击首页主操作会携带 `step` 查询参数，填报页解析后
  定位到对应步骤。实机验证点击第 1 步后进入 `pages/land-demand/index?step=1`，
  运行时 `currentStep=1`。
- `pnpm verify` 退出 0（58.3 秒）：35 个测试文件、154 个测试通过，类型检查、
  零警告 lint、stylelint、生成运行时契约和包体预算全部通过，主包 767 KB。
- 微信开发者工具服务端口 `40637`、Automator `9651`；最新运行时扫描结果为
  `RUNTIME_PATH=pages/home/index`、`RUNTIME_BLOCKING=[]`。
- `pnpm test:e2e` 退出 0：9/9 场景通过（42.3 秒），包含已有填报、步骤切换、融资条件、
  验证码提交、详情查看及修改再保存回归。用户已有的 `skills-lock.json` 未暂存。

## 首页已填进度与当前选择分离（2026-08-03，本轮最终结果）

- Store 新增可持久化的 `progressStep`，`currentStep` 回退到已填写步骤时不再降低最高进度；
  首页增加 `completed / selected / pending` 三种节点状态。
- 实机选择第 2 步后，运行时仍显示“已填写至第 5 步 / 共 5 步”，节点 3–5 保持完成态，
  节点 2 显示选中态；截图为 `.tmp/home-step-selection-middle.png`。
- `pnpm verify` 退出 0（76.9 秒）：35 个测试文件、155 个测试通过，生成运行时契约和包体
  预算均通过，主包 768 KB。
- `pnpm test:e2e` 退出 0：9/9 场景通过（46.6 秒）；最终运行时扫描为
  `RUNTIME_PATH=pages/home/index`、`RUNTIME_BLOCKING=[]`。用户已有的 `skills-lock.json` 未暂存。

## 直接合入 main 的验证（2026-08-10，实际结果）

- 项目级 `.codex/config.toml` 与 `.mcp.json` 改用 `scripts/weapp-vite-mcp.mjs`，绕过
  `wv mcp` 启动时写入 stdout 的引导文本，确保 stdout 仅包含 JSON-RPC。
- `pnpm exec eslint scripts/weapp-vite-mcp.mjs` 退出 0；`git diff --check` 退出 0。
- 按项目配置启动服务后，首行即为合法 `initialize` JSON-RPC 响应，stderr 为空。
- 使用 `@modelcontextprotocol/sdk` 的 `StdioClientTransport` 实测连接成功：服务端
  `@weapp-vite/mcp@2.0.0`，可列出 35 个工具。
- 主工作树首次检查发现未安装 `node_modules`；执行 `pnpm install --frozen-lockfile` 退出 0，
  `postinstall/prepare` 均成功。安装后从主工作树再次完成同样的 MCP 握手验证。
## TDesign 弹框、选择器与截图文案调整（2026-08-03，本轮实际结果）

- 清空确认改为 TDesign `t-dialog` 标准标题/描述/取消/确认属性；验证码改为 TDesign
  标题+描述+输入内容；所有单选字段统一通过共享 `SinglePicker` 使用 TDesign
  `t-cell`、`t-picker`、`t-picker-item`。多选园区的后续 Picker 改动见本报告下一节。
- 移除登录页副说明、首页 hero/`LAND DEMAND`/填报时间与“五步完成信息填报”文案，
  以及填报详情页标题下的企业提交状态副标题；生成的 WXML 中未再出现这些文案。
- `pnpm verify` 退出码 0（55.4 秒）：35 个测试文件、155 个测试通过；应用与 E2E
  类型检查、零警告 lint、stylelint、WeChat 构建、生成运行时契约和包体预算均通过，
  主包 767 KB。
- `pnpm test:e2e` 已实际尝试但退出码 1：微信开发者工具自动化端口
  `ws://127.0.0.1:11228` 未连接，首个场景连接失败，后续 8 个场景未执行；本轮没有
  截图或真实 DevTools 交互通过证据，不能将运行时视觉验收标记为通过。
- 修正 `vite.config.ts` 中既有 TDesign 兼容补丁的产物路径定位，使最终构建产物不再
  包含 `getSystemInfoSync`；用户已有的 `skills-lock.json` 修改保持未动。

## DevTools 首次启动页面缺失排查（2026-08-03，本轮实际结果）

- 复现原因：启动 `pnpm dev:open` 后，`wv dev --open` 会先打开 DevTools，再异步生成 `dist`；生成尚未完成时，`dist/pages/login/index.wxml` 和 `dist/app.json` 暂时不存在，因此模拟器显示 `pages/login/index.wxml not found`。
- 等待当前工程首次编译完成后，确认 `dist/app.json`、`dist/pages/login/index.wxml`、`dist/pages/login/index.js`、`dist/pages/login/index.json` 均已生成，时间戳为 2026-08-03 15:25:14。
- 使用微信开发者工具 CLI 重新打开 `C:\Users\hp\.codex\worktrees\1498\weapp-vite-template`，命令返回 `√ open`；Automator 真实运行时连接返回 `RUNTIME_CONNECTED`，当前页面为 `pages/login/index`。
- 结论：本次不是页面源码缺文件，而是 DevTools 在首轮构建完成前提前加载。当前工程已完成生成并重新打开；本轮未将 Automator 截图 API 超时误报为视觉验收通过。

## 可调剂园区改为 TDesign Picker（2026-08-03，本轮实际结果）

- `land-info-step.vue` 已移除 `t-checkbox-group`，改用 `MultiPicker`；组件内部使用
  TDesign `t-cell`、`t-picker` 和 `t-picker-item`。园区仍按原有数组格式保存，支持多选及
  “宁波市”与具体区域互斥规则。
- `pnpm lint` 退出码 0；`pnpm stylelint` 退出码 0；定向 Vitest 退出码 0：4 个测试文件、
  42 个测试通过；`pnpm build` 退出码 0；`pnpm verify:generated-runtime` 退出码 0。
- 构建产物 `dist/features/land-demand/components/land-info-step.wxml` 已确认包含
  `MultiPicker`，未包含 `t-checkbox-group`。本轮未宣称真实 DevTools 视觉截图验收通过。

## 页面布局回归修正（2026-08-03，本轮实际结果）

- 恢复首页顶部服务卡片及“用地需求填报”标题行原有结构；移除“当前登录企业”标签，企业名称
  与统一社会信用代码两行直接对应显示。
- 所有 TDesign `t-cell` 选择项统一设置标题区最小宽度和内容区断行规则，避免“细分方向”等长
  标题逐字竖排；真实性承诺复选框改为无底部分隔线。
- 移除验证码弹窗外部的“验证码已发送，请在弹窗中完成验证”提示；成功页两个底部按钮使用
  相同的 flex 宽度。
- `pnpm lint`、`pnpm stylelint` 均退出码 0；定向 Vitest 4 个测试文件、42 个测试通过；
  `pnpm build` 和 `pnpm verify:generated-runtime` 均退出码 0，主包 773 KB。

## 首页卡片旧运行时排查（2026-08-03，本轮实际结果）

- 当前 `src/pages/home/index.vue` 与 `dist/pages/home/index.wxml` 均包含顶部 hero 卡片、企业卡片、
  `u-card` 填报卡和标题行；`dist` 生成时间为 16:32:00。用户截图中的这些节点缺失，属于旧运行时
  页面，不是当前源码结构。
- 使用微信开发者工具 CLI 清理当前项目编译缓存退出码 0，并重新打开
  `C:\Users\hp\.codex\worktrees\1498\weapp-vite-template` 退出码 0；文件观察进程已确认监听当前
  1498 工程路径。
- `wv screenshot` 本轮因 DevTools Automator WebSocket 未连接退出码 124，未将运行时截图验收标记为通过。

## 首页红框内容与卡片保留修正（2026-08-03，本轮实际结果）

- 删除首页顶部红框区域、`LAND DEMAND`、填报卡片副标题和填报时间文字；保留企业信息卡与填报卡
  的 `u-card` 白色背景。
- “用地需求填报”继续使用 `u-section-heading`，生成的 `dist/app.wxss` 仍包含左侧蓝色竖线
  `u-section-heading::before`。
- 生成的首页 WXML 已确认包含两个 `u-card`，且不再包含 `home__hero`、`LAND DEMAND`、
  “五步完成信息填报”或“填报时间”。
- 本轮 `pnpm lint`、`pnpm stylelint`、定向 42 个单测、`pnpm build` 和
  `pnpm verify:generated-runtime` 均通过；主包 771 KB。

## DevTools 刷新流程（2026-08-03，本轮实际结果）

- `pnpm build` 退出码 0，主包 771 KB。
- 微信开发者工具 CLI 对当前工程依次执行 `close`、`cache --clean compile`，均退出码 0；随后清理了本轮超时遗留的、仅绑定当前工程的 `wv open/cli open` 进程，并启动了新的 CLI 实例。
- 清理后再次执行 `cli.bat open --project ... --trust-project`，退出码 0，实际输出 `√ open`。
- 运行时截图自动化仍因 DevTools Automator WebSocket 未连接而无法提供视觉验收证据；未将其标记为通过。当前 `dist/pages/home/index.wxml` 已确认保留企业卡片、填报卡片及 `u-section-heading`，且不含已删除的首页红框文字。
- 已启动一次 `pnpm dev` 监听进程；首次监听构建完成后，`dist/app.json` 与首页 WXML 均已生成，后续改动走热编译，不再重启 DevTools。

## 可调剂园区取消 Picker 多选（2026-08-04，本轮实际结果）

- `可调剂园区` 恢复为 TDesign `t-checkbox-group`，支持直接勾选和取消；其他单选字段继续使用 `SinglePicker`。
- 删除不再使用的 `src/components/ui/multi-picker/index.vue`，同步更新组件契约测试。
- `pnpm lint`、`pnpm stylelint` 通过；定向 2 个测试文件共 20 个测试通过。
- 开发监听生成的 `dist` 已确认包含 `t-checkbox-group` 且不含 `MultiPicker`。

## 必填星号统一到字段名称后（2026-08-04，本轮实际结果）

- 基本信息、用地需求、投资项目、融资及联系人中的普通必填标签统一为“字段名称 + 红色星号”；TDesign `required` 选择器保持同样的后置显示。
- `.field__required` 明确设置为行内显示并改用左侧间距，避免星号单独换行。
- `pnpm lint`、`pnpm stylelint` 和定向 15 个单测通过；完整 `pnpm build` 通过，主包 767 KB，生成的 `dist/app.wxss` 已包含 `.field__required { display: inline; }`。

## WXSS 缓存路径恢复（2026-08-04，本轮实际结果）

- DevTools 报错为缓存引用已不存在的 `dist/styles/tailwind.wxss`，并伴随旧 `common.js` 缓存导致的 `require_common.x is not a function`。
- 仅重启开发监听后，`dist/app.json`、`dist/app.wxss`、登录页和首页产物均重新生成，当前产物不包含 `tailwind.wxss` 引用。
- 在产物稳定后执行 `cli.bat cache --clean compile` 和 `cli.bat open --project ... --trust-project`，均退出码 0，分别输出 `√ cleancache`、`√ open`；未重启开发者工具。

## WXSS 兼容路径稳定生成（2026-08-04，本轮实际结果）

- 在 `vite.config.ts` 增加构建后兼容产物：将完整 `dist/app.wxss` 同步到 `dist/styles/tailwind.wxss`，用于兼容 DevTools 热编译残留路径，不改变实际页面引用和样式。
- `pnpm lint`、`pnpm stylelint`、定向 15 个单测和 `pnpm build` 均通过；完整构建确认兼容文件存在且与 `app.wxss` 大小一致。
- 恢复 `pnpm dev` 后首次监听构建确认 `dist/app.json` 与 `dist/styles/tailwind.wxss` 均生成；随后 `cli.bat cache --clean compile`、`cli.bat open --project ... --trust-project` 均返回成功。

## Wevu vendor 模块运行时重载（2026-08-04，本轮实际结果）

- 运行时错误指向 `weapp-vendors/wevu-template.js`，检查确认当前 `dist/weapp-vendors/wevu-template.js` 存在，且页面 JS 的相对引用正确；问题属于已运行页面未重新注册 vendor 模块。
- 对当前工程执行 `cli.bat close`、`cache --clean compile`、`open --project ... --trust-project`，均退出码 0；重新加载后 vendor 文件仍存在，开发监听和项目文件观察进程均正常。

## 星号位置与多选已选内容布局（2026-08-04，本轮实际结果）

- 普通字段星号不再使用会撑满剩余空间的 flex-grow，改为紧跟字段文字；标题使用次级文字色和较小字号，输入内容保持主文字色和更清晰的字号层级。
- `可调剂园区` 已选园区内容移动到标题下方、复选项上方；无选择时不显示空的已选内容块。
- `pnpm lint`、`pnpm stylelint`、定向 15 个单测和完整 `pnpm build` 均通过；生成 WXML/CSS 已确认顺序与样式规则正确，`cli.bat cache --clean compile` 和 `open` 均成功。

## 输入项与选择项样式对齐（2026-08-04，本轮实际结果）

- 普通输入字段的标签改为与 TDesign `t-cell` 类似的行内 flex 结构，必填星号固定为同行元素，避免星号单独换行。
- 输入字段标签统一为 32rpx/48rpx 常规字重，输入控件左右内边距统一为 32rpx；选择字段容器取消额外外层间距，统一与选择项对齐。
- `pnpm lint`、`pnpm stylelint`、定向 15 个单测、完整 `pnpm build` 和 `pnpm verify:generated-runtime` 均通过；主包 768 KB。构建后的 `dist/app.wxss` 已包含新的 `field__label`、`field--control` 与 `field__required` 规则。
- 完整构建后恢复 `pnpm dev` 监听；首次监听构建完成后再次确认 `dist/app.json`、登录页 WXML 及新的 WXSS 规则均存在。随后 `cli.bat cache --clean compile` 与 `cli.bat open --project ... --trust-project` 均返回成功。

## Wevu vendor ENOENT 缓存残留清理（2026-08-04，本轮实际结果）

- 附件日志中的 6 个缺失 vendor 文件来自微信开发者工具旧编译依赖图；当前稳定 `dist` 中的 JS 已不再引用它们，`dist/weapp-vendors` 当前仅生成 `wevu-watch.js` 与 `request-globals-wevu-web-apis-shared.js`，两者均存在。
- 官方微信开发者工具 CLI 执行 `cache --clean compile --project ...` 成功，实际输出包含 `√ IDE server has started` 与 `√ cleancache`。
- 通过当前服务端口执行 `/v2/resetfileutils` 返回 HTTP 200，随后执行 `/open?projectpath=...` 返回 HTTP 200；未重启微信开发者工具主进程。
- 最终静态检查确认 `dist` 中不存在对 `request-globals-runtime.js`、`wevu-base.js`、`wevu-computed.js`、`wevu-router.js`、`wevu-store.js`、`wevu-template.js` 的残留引用。未将本轮结果冒充为真实视觉截图验收。

## 项目启动（2026-08-04，本轮实际结果）

- 当前稳定 `dist` 已确认包含 `app.json`、登录页 `index.wxml` 和 `wevu-watch.js`。
- 执行微信开发者工具 CLI `open --project ... --trust-project --port 40637 --non-interactive` 成功，实际输出 `√ open`。
- 当前工程文件监听进程已启动并指向 `C:\Users\hp\.codex\worktrees\1498\weapp-vite-template`；本轮未重启开发者工具主进程。

## 输入与选择字段标题统一（2026-08-04，本轮实际结果）

- 原因确认：选择字段使用 TDesign `t-cell`，标题默认规格为 `32rpx / 48rpx / 主文字色`；输入字段外层使用自定义 `.field__label`，原规格为 `28rpx / 44rpx / 次文字色`。
- `.field__label` 与 `.field__required` 已统一为 TDesign 标题的 `32rpx / 48rpx`，标题改为主文字色、常规字重；输入、Picker、Cell 和多选标题现在使用同一套视觉规格。
- 先新增失败测试（15 个通过、1 个失败），再完成样式修改；修改后定向测试 16 个全部通过，`pnpm lint`、`pnpm stylelint`、`pnpm build` 和 `pnpm verify:generated-runtime` 均通过，主包 768 KB。
- 已执行微信开发者工具 `cache --clean compile` 和 `open`，均成功；本轮 Automator 连接等待 30 秒超时，未将运行时截图验收标记为通过。

## Success page action buttons (2026-08-04, actual results)

- Fixed the success-page action row in `src/pages/land-demand/success.vue`: both TDesign buttons now use the same width class; action wrappers use `width: 0`, `flex: 1 1 0`, and the second wrapper has an explicit `margin-left: 16rpx` instead of relying on flex `gap`.
- Generated `dist/pages/land-demand/success.wxss` contains the equal-width and inset rules, and generated WXML contains the shared button class twice.
- `pnpm vitest run tests/unit/components/land-demand-wizard.test.ts` passed: 17 tests; `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` all exited 0. Build main package: 768 KB.
- WeChat DevTools CLI `close` and `open --project ... --trust-project --port 40637 --non-interactive` exited 0. Automator connection was not claimed: port 40637 is occupied by the IDE CLI server, so no runtime screenshot evidence was recorded in this round.

## Success page button overflow follow-up (2026-08-04, actual results)

- The previous `class` attribute was replaced with TDesign's `t-class` so the width rule reaches the internal button node; each flex cell also clips component overflow with `overflow: hidden`.
- The generated success WXML contains `t-class="land-demand-success__button"` twice, and generated WXSS contains the explicit equal-width, 16rpx separation, 100% width, and clipping rules.
- The regression test was updated first and failed before the source fix; after the fix the focused suite passed 17 tests. `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- After build, `cli.bat cache --clean compile --project ... --non-interactive` returned `√ cleancache`, and `cli.bat open --project ... --trust-project --port 40637 --non-interactive` returned `√ open`.

## Success page button edge clipping follow-up (2026-08-04, actual results)

- Removed the action-cell `overflow: hidden` rule because it clipped the TDesign button's right rounded edge; kept `t-class` on the internal TDesign button and added `width: 100%`, `min-width: 0`, and `max-width: 100%`.
- The focused regression suite passed 17 tests; `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. Generated WXSS/WXML were checked for the final width rules and two `t-class` bindings.
- Ran `cli.bat cache --clean compile --project ... --non-interactive` and `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; both returned success. No runtime screenshot claim was made because Automator remains unavailable.

## DevTools lifecycle/404 session reset (2026-08-04, actual results)

- The current generated package still contains `dist/assets/land-planning-hero.webp`, the login WXML uses the literal `/assets/land-planning-hero.webp` path, and `node scripts/verify-generated-runtime.mjs` passed.
- Closed the project with the official CLI, ran `cache --clean compile`, and reopened the exact worktree project. All three commands returned success; the final IDE process was responsive and port `40637` was listening for the project.
- The MCP Automator connection timed out and captured zero console entries, so physical-device behavior and the full 404 URL remain unobserved. The generic `cachedata`/`LifeCycle.load` text alone does not identify which resource is returning 404.

## Real-device login hero asset packaging (2026-08-04, actual results)

- Root cause confirmed from the project configuration and generated output: `project.config.json` had `setting.ignoreUploadUnusedFiles: true`, while the hero image is bound through a runtime JS value (`src="{{landPlanningHero}}"`). The simulator can read the local `dist` file, but real-device package filtering can omit this dynamically referenced asset.
- Changed `ignoreUploadUnusedFiles` to `false` and added a regression assertion. The focused suite passed 19 tests; `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Verified `dist/land-planning-hero-eqexouqf.webp` exists and the generated runtime path is `/land-planning-hero-eqexouqf.webp`. Ran `cli.bat cache --clean compile --project ... --non-interactive` and `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; both returned success. Physical-device display was not directly observed in this environment.

## Real-device hero 404 static path fix (2026-08-04, actual results)

- Moved the hero asset into `public/assets/land-planning-hero.webp` and changed the login WXML to use the literal `/assets/land-planning-hero.webp` path; removed the hashed JS runtime asset import.
- The build now produces `dist/assets/land-planning-hero.webp` (20,054 bytes), generated login WXML contains the static path once, and the old root hashed asset is no longer generated.
- Added a static-path and asset-existence regression assertion; the focused suite passed 20 tests. `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Ran `cli.bat cache --clean compile --project ... --non-interactive` and `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; both returned success. Physical-device display was not directly observed in this environment.

## Login label aligned with prefix icon (2026-08-04, actual results)

- Adjusted `.login__field-label` from `padding-left: 0` to `padding-left: 32rpx`, aligning the `用户名` and `密码` labels with the left edge of their prefix icons without restoring the previous excessive 68rpx offset.
- Generated login WXSS contains `padding-left: 32rpx`; the focused suite passed 18 tests. `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Ran `cli.bat cache --clean compile --project ... --non-interactive` and `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; both returned success. No runtime screenshot claim was made because Automator remains unavailable.

## Login field label left alignment (2026-08-04, actual results)

- Removed the login label's extra `padding-left: 68rpx`; generated login WXSS now has `padding-left: 0`, so `用户名` and `密码` align with the form content area's left edge.
- Added the alignment assertion to the login typography contract; the focused suite passed 18 tests. `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Ran `cli.bat cache --clean compile --project ... --non-interactive` and `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; both returned success. No runtime screenshot claim was made because Automator remains unavailable.

## Login field typography aligned with form (2026-08-04, actual results)

- Updated `src/pages/login/index.vue` so username/password labels use the form title metrics: `32rpx`, `48rpx` line height, regular weight, and primary text color.
- Login TDesign inputs now use the same `16rpx 32rpx` vertical/horizontal padding and primary input text color as form control fields.
- Added a regression contract test; the focused suite passed 18 tests. `pnpm stylelint`, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` all passed; generated login WXSS was checked for the final rules.
- Ran `cli.bat cache --clean compile --project ... --non-interactive` and `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; both returned success. No runtime screenshot claim was made because Automator remains unavailable.

## Real-device hero explicit package inclusion (2026-08-04, superseded)

- The physical-device request was confirmed as `/wx491b28d7d178edbe/0/assets/land-planning-hero.webp` returning 404, while the same path worked in the simulator. This proves the path reached the runtime but the file was absent from that device package.
- Added `assets/land-planning-hero.webp` to `project.config.json` under `packOptions.include` as an explicit file entry; retained the static WXML path and `ignoreUploadUnusedFiles: false`.
- Focused Vitest passed 24 tests, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. The rebuilt `dist/assets/land-planning-hero.webp` is 20,054 bytes and its SHA-256 matches the public source asset.
- Closed the project, cleaned the DevTools compile cache, and reopened the exact worktree; all CLI commands succeeded. A fresh preview package was generated successfully (1,868,766 bytes) with QR output at `.tmp/hero-fix-preview.png`. Physical-device display still requires scanning this new preview and was not claimed as directly observed here.
- Follow-up physical-device evidence still returned 404 for the WebP URL. The explicit-include-only fix is superseded by the PNG conversion below because WebP is not in the mini-program upload suffix whitelist.

## Real-device hero PNG packaging fix (2026-08-04, actual results)

- The physical-device-only 404 was traced to the upload suffix whitelist: WebP can be read by the local DevTools filesystem but is not an uploadable mini-program package suffix, so `packOptions.include` cannot force it into the device package.
- Converted the 1000 x 562 hero to `public/assets/land-planning-hero.png`, updated the login WXML path and explicit package include entry, and removed the public WebP duplicate. The original source WebP remains available under `src/assets` as a recoverable source asset.
- Optimized the PNG to 112,005 bytes without changing dimensions. Focused Vitest passed 24 tests, `pnpm lint`, `pnpm build`, and `pnpm verify:generated-runtime` passed; generated WXML contains the PNG path once and no WebP path, while `dist/assets/land-planning-hero.png` exists and the WebP output does not.
- Closed the project, cleaned the DevTools compile cache, reopened the exact worktree, and generated a fresh preview successfully. Final preview size is 1,980,770 bytes and its QR is `.tmp/hero-png-final-preview.png`. Physical-device display requires scanning this new preview and was not claimed as directly observed here.

## Wizard and route scroll reset (2026-08-04, actual results)

- Added `src/platform/page-scroll.ts`, using the Wevu `wpi.pageScrollTo` adapter with `scrollTop: 0` and `duration: 0`; host-side scroll errors are contained so they do not break navigation.
- Land-demand step changes now wait for the Wevu render tick before returning the page to the top. The typed `navigate`, `replace`, and `replaceUrl` helpers also reset the next route's page scroll after navigation completes.
- `pnpm vitest run tests/unit/platform/page-scroll.test.ts tests/unit/components/land-demand-wizard.test.ts tests/unit/router/navigation.test.ts` passed: 24 tests. `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all exited 0. Generated `dist/weapp-vendors/wevu-watch.js` contains the scroll adapter call with `scrollTop: 0` and `duration: 0`.
- After the build, the WeChat DevTools CLI `cache --clean compile --project ...` and `open --project ... --trust-project --port 40637 --non-interactive` both returned success for this worktree.

## Save success top message (2026-08-04, actual results)

- Replaced the bottom inline `已暂存` feedback with a TDesign `t-message` using the success theme. It is fixed at the top of the screen, displays for 2 seconds, and clears on timeout or close; validation and error feedback remain unchanged.
- The generated page registers `t-message` as `tdesign-miniprogram/message/message` and contains the `save-success-message` binding. The focused suite passed 25 tests; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, and `pnpm build` passed.
- After the build, the WeChat DevTools CLI `cache --clean compile --project ...` and `open --project ... --trust-project --port 40637 --non-interactive` both returned success.

## Verification code dialog resend UX (2026-08-04, actual results)

- Removed the visible `六位验证码` label and the Mock test-code block. The TDesign input is now left-aligned and shows `请输入验证码` when empty.
- Added a right-side TDesign text button showing the 60-second resend countdown, then `重新发送验证码` when the cooldown ends. It emits a resend action that requests a fresh challenge and restarts from the repository-provided `retryAt` timestamp; the timer is cleaned up when the dialog is hidden or unmounted.
- Updated the runtime/E2E contracts to use `verification-resend` and the fixed mock input value without exposing `mockCode` in the UI. Focused tests passed 53 tests; full Vitest passed 164 tests. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. DevTools cache clean/open both returned success.

## Verification dialog width and Message runtime fix (2026-08-04, actual results)

- Shortened the resend label to `秒后重新发送` / `重新发送`, switched the TDesign resend button to `extra-small`, removed its horizontal padding, and set the text size to `22rpx`; the verification input now flexes into the recovered width.
- The attached DevTools error was traced to TDesign Message's generated `message.interface.js` import not being registered by the WeChat module loader. The build compatibility plugin now inlines the four message themes in the generated Message entry points, so the page continues using TDesign without that runtime dependency failure.
- Focused tests passed 26 tests; full Vitest passed 164 tests. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all exited 0. Generated Message entries contain no `message.interface` require.
- Closed the project, cleaned the DevTools compile cache, and reopened the exact worktree with `cli.bat open --project ... --trust-project --port 40637 --non-interactive`; all commands returned success.

## Save notification shadow and overflow fix (2026-08-04, actual results)

- The TDesign save notification was being rendered flush against the `PageShell`, whose `overflow: hidden` clipped its edge shadow. Added page-scoped spacing, width constraints, rounded corners, and an explicit shadow so the notification no longer touches the viewport edges.
- Focused wizard tests passed 21 tests; `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` exited 0. Generated `dist/pages/land-demand/index.wxss` contains the four-sided notification inset and shadow rule.
- Closed the project, cleaned the DevTools compile cache, and reopened the exact worktree on port 40637; all CLI commands returned success.

## Verification dialog cancel, reopen, and resend cooldown (2026-08-04, actual results)

- Cancel now only hides the TDesign verification dialog and keeps an unexpired challenge. Clicking `验证并提交` again reopens the existing dialog without calling `sendCode`, so the repository cooldown cannot produce `请稍后再试` or a failed resend mutation.
- The resend action reuses the challenge while `retryAt` is still in the future and only requests a new code after the cooldown ends; expired challenges or a changed phone number request a new challenge.
- The verification input keeps the full `请输入验证码` placeholder with a wider TDesign input area, and the dialog shows `N秒后可重新发送` while resend is unavailable.
- `pnpm vitest run tests/unit/features/land-demand-submit.test.ts` passed 8 tests; the focused review/wizard suite passed 26 tests; full `pnpm test` passed 166 tests. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Closed the project, cleaned the WeChat DevTools compile cache, and reopened the exact worktree on port 40637; all CLI commands returned success. Physical-device behavior was not directly observed here.

## Return to workbench with unsaved-draft protection (2026-08-04, actual results)

- Added a TDesign `t-button` in the filling page header to return to the enterprise service workbench. The button is hidden on the read-only detail page and disabled while a save is pending.
- Reused `LandDemandStore.isDirty` to detect edits that have not been explicitly saved. The return flow offers TDesign dialog actions for `继续编辑`, `不暂存，直接返回`, and `暂存并返回`; the last option runs the existing save mutation and navigates only after the Store is no longer dirty.
- Added a source contract for the return button and all dialog actions. Focused wizard/store tests passed 29 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all passed. Generated WXML contains the new header button and leave-draft dialog.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{"login":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Page-level loading states for async pages (2026-08-05, actual results)

- Added the shared `AppLoading` and `AppError` states to the workbench query branch. The workbench now shows a loading card while its private land-demand query is pending and a retryable error state if that query fails. The content is wrapped in a native default-slot view so the generated WXML retains the full workbench body.
- Rechecked the other async paths: the filling page already covers query/initialization loading and errors; the success page covers the submitted-record query; login, verification, save, submit, and return-to-workbench actions expose their TDesign loading states.
- `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/product-navigation.test.ts` passed 26 tests; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. The final build produced a 769 KB main package.
- Reopened the exact worktree in WeChat DevTools on IDE port 40637 and automator port 11228. Captured `.tmp/runtime-home-final.png` and `.tmp/runtime-land-demand-final.png`; both pages rendered after the rebuild with no fatal runtime errors. The console only reported the existing `wx.getSystemInfoSync` deprecation warning.

## Current-step return dialog and incomplete progress status (2026-08-05, actual results)

- Return validation now uses only `validateStep(form.value, currentStep.value)`. An incomplete earlier step does not block returning from a later step; the current step still opens the TDesign dialog when a required field is empty.
- The dialog content is exactly `当前还有必填项未填写，是否确认返回？`. The return handler is now parameterless, so the Wevu tap event cannot be interpreted as an internal flag that bypasses validation. The confirmation button calls the save-and-return operation separately.
- The progress rail exposes `incompleteSteps`; in the real DevTools runtime at step 5 with the step-3 investment field empty, runtime state reported `incompleteSteps: [3]` and the step-3 indicator/label rendered red.
- Replayed the screenshot case in the rebuilt DevTools project (step 3, investment empty): clicked `data-testid="land-demand-back-home"`; the active route remained `pages/land-demand/index?step=3`, `requiredReturnDialogVisible` became `true`, and the rendered TDesign dialog text was `确认返回工作台当前还有必填项未填写，是否确认返回？继续填写确认返回`. Captured `.tmp/required-return-dialog-final-after-rebuild.png`.
- The project was reopened with AppID `wx491b28d7d178edbe`, IDE control port `40637`, and automator port `11228`; this is a DevTools simulator runtime check, not a physical-device check.
- Full `pnpm test` passed 171 tests across 37 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed.

## Return prompt checks explicit save state (2026-08-04, actual results)

- Added `hasLocalDraft` to the LandDemand Store so local recovery snapshots are not mistaken for an explicit `暂存` operation. A new form, local draft, or dirty form now opens the return confirmation dialog.
- `暂存并返回` now navigates only when the existing server save mutation succeeds. `不暂存，直接返回` removes the local draft before returning, while a successfully persisted record returns directly without prompting.
- Focused wizard/store tests passed 29 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` all passed.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{"login":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Restore wizard action-bar appearance (2026-08-04, actual results)

- Reverted the unintended wrapper/`block` changes to `src/features/land-demand/components/wizard-actions.vue`; the original TDesign button markup, variants, sizing, and fixed-bar layout are restored.
- Kept only the requested behavior fix in the page: changing steps clears a stale `暂存成功` notification, while step navigation remains local-draft persistence rather than an explicit server save.
- Focused tests passed 29 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all passed.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{"login":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Wizard previous-step button hit area and stale notice fix (2026-08-04, actual results)

- Wrapped each fixed action-bar TDesign button in its own equal-width flex item and made each button `block`, so `上一步`, `暂存`, and `下一步` have separate, non-overlapping tap regions.
- Step changes now clear any earlier `暂存成功` message before moving, so local draft persistence during navigation is not presented as an explicit save success.
- Focused wizard/store/step-controller tests passed 32 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all passed. Generated WXML contains the previous button inside its dedicated action item.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{"login":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## TDesign nullable property warnings (2026-08-04, actual results)

- The pasted runtime log contained nullable TDesign properties: dialog `content`, cell `title`/`note`, picker `title`/`value`, picker-item `options`, and the custom SinglePicker `value` prop.
- SinglePicker now has optional runtime props with concrete defaults, normalizes option/value data, passes empty string/array fallbacks, and only mounts the hidden picker after it is opened. All parent SinglePicker bindings normalize nullable form values before crossing the component boundary.
- VerificationDialog now avoids mounting an empty dialog and passes an empty string when its description is not ready. The generated WXML contains the fallback expressions and conditional picker/dialog mounting.
- Focused wizard/review tests passed 26 tests; full `pnpm test` passed 170 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all exited 0.
- Closed the project, cleaned the DevTools compile cache, and reopened the exact worktree on port 40637; `islogin` returned `{"login":true}`. The two `__dev__/WAAutoService.js` and `__dev__/WAServiceMainContext.js` preload messages are DevTools-injected resource timing warnings, not project component warnings.
- The `wv ide logs` bridge remained waiting and timed out after 19 seconds, so no live-console-cleared claim is made from the log bridge; the code/build and DevTools CLI results above are independently verified.

## Login underline and land-demand bottom spacing (2026-08-04, actual results)

- Removed the outer `.login__field` border so each login TDesign input keeps only its own underline; the generated login WXSS no longer contains a second field border.
- Reduced the edit wizard's bottom reservation from `220rpx` to the fixed action bar's calculated height, including the safe-area inset. The read-only detail route now applies `padding-bottom: 0`, leaving only the compact PageShell bottom padding instead of reserving an unused action bar.
- Focused wizard/review tests passed 26 tests; full `pnpm test` passed 170 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` all exited 0.
- Closed the project, cleaned the DevTools compile cache, and reopened the exact worktree on port 40637; `islogin` returned `{"login":true}`. A live screenshot was not claimed because the DevTools runtime bridge is not available in this session.

## Verification code placeholder width fix (2026-08-04, actual results)

- Shortened the active resend indicator to only show the remaining seconds, such as `58秒`, so it no longer consumes the verification input's width.
- Added an explicit TDesign input class with `width: 100%` and changed the flex basis to `0` with `min-width: 0`; generated WXML retains the full `请输入验证码` placeholder.
- Focused tests passed 26 tests; `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` exited 0. Closed the project, cleaned the DevTools compile cache, and reopened the exact worktree on port 40637 successfully.

## Verification dialog single-line input layout (2026-08-04, actual results)

- Removed the duplicate `N秒后可重新发送` line below the input. The right side now keeps only the compact TDesign countdown or resend action.
- The input wrapper and native TDesign input control now explicitly occupy the remaining row width; the resend area has a fixed right-aligned width, and the dialog content has reduced horizontal padding so the input no longer collapses on the left or leaves an unexplained gap on the right.
- Focused review/submit tests passed 13 tests; full `pnpm test` passed 166 tests across 36 files; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Closed the project, cleaned the WeChat DevTools compile cache, and reopened the exact worktree on port 40637; all CLI commands returned success. Physical-device behavior was not directly observed here.
- `wv screenshot --page pages/land-demand/index --json` timed out after 30 seconds, so no runtime screenshot claim is made.

## Verification dialog description spacing (2026-08-04, actual results)

- Changed the dialog description from `验证码已发送至 ${phone}` to `已发送至 ${phone}`, removing the redundant three-character label.
- Added a `16rpx` top margin before the verification input row so the third line is visually separated from the description.
- The focused review contract passed 5 tests; `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. DevTools close, cache clean, and reopen on port 40637 all returned success.

## Verification code alignment and submission time format (2026-08-04, actual results)

- Restored matching horizontal padding between the TDesign input value and its underline so entered digits align with the line.
- Added `src/platform/date-time.ts` to format ISO timestamps as `YYYY-MM-DD HH:mm:ss`; the success page now uses it for `提交时间`, removing the `T`, milliseconds, and `Z` suffix.
- Full `pnpm test` passed 168 tests across 37 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. DevTools close, cache clean, and reopen on port 40637 all returned success.

## Verification resend after a successful submission (2026-08-04, actual results)

- Successful verification now removes the consumed challenge from storage instead of leaving its old `retryAt` cooldown behind. After returning to edit a submitted record, the next verification request can send immediately.
- Unsuccessful challenges still retain the 60-second resend limit and invalid-attempt protection.
- Repository and submit tests passed 17 tests; full `pnpm test` passed 168 tests across 37 files; `pnpm lint`, `pnpm stylelint`, `pnpm typecheck`, `pnpm build`, and `pnpm verify:generated-runtime` passed. DevTools close, cache clean, and reopen on port 40637 all returned success.

## Verification mutation failure recovery (2026-08-04, actual results)

- Active, non-invalidated challenges inside the 60-second resend interval are now returned from storage instead of throwing `please wait`; this lets a page reopened after cancel or reload reuse the existing challenge and reopen the dialog.
- Legacy challenges without the new `createdAt` marker, including old successful or exhausted records, are treated as stale and replaced immediately. New challenges invalidated after five incorrect attempts remain locked until their retry interval ends.
- Focused repository/submit tests passed 19 tests; full `pnpm test` passed 170 tests across 37 files. `pnpm lint`, `pnpm stylelint`, `pnpm typecheck`, `pnpm build`, and `pnpm verify:generated-runtime` all exited 0.
- Closed the project, cleaned the WeChat DevTools compile cache, and reopened the exact worktree on port 40637; all CLI commands returned success. Physical-device behavior was not directly observed here.

## Direct save-and-return notification (2026-08-04, actual results)

- Removed the return confirmation dialog. `返回工作台` now runs the existing server-side temporary-save mutation directly and only navigates after the save succeeds; save validation or mutation errors keep the user on the filling page.
- Successful return navigation passes `notice=saved` to the workbench. The workbench reads that route notice and renders a top-positioned TDesign success message with `暂存成功`, including an inset shadow so it is not clipped by the page edge.
- The focused wizard contract passed 22 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` all passed. The build produced a 757 KB main package.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Submitted-edit progress and verification-submit loading (2026-08-05, actual results)

- The TDesign verification dialog now passes an object to `confirm-btn`; its `loading` and `disabled` values follow the page's pending verification/save mutations, so the `确认提交` button shows a loading state while submission is running.
- When a submitted record is opened for editing, Store initialization treats the record as having reached step 5. Returning to any earlier step therefore keeps steps 2–5 active blue; the current valid step can still render green and an incomplete current step can render red. Step 5 is never marked incomplete.
- Focused land-demand review/store/wizard/navigation tests passed 39 tests across 4 files; the full suite passed 172 tests across 37 files with Vitest limited to one thread after the default fork pool emitted an unrelated worker-exit error. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` all passed. The final build reported a 769 KB main package, and generated `dist/features/land-demand/components/verification-dialog.wxml` binds `confirm-btn` to the loading-aware object.
- Runtime recheck was blocked after the build because IDE port 40637 was listening but project automator port 11228 was not. Stale automator wrappers for this project were closed; one clean MCP reconnect still timed out after 45 seconds. No new runtime screenshot or DevTools interaction is claimed for this change.

## Required-field confirmation before returning to the workbench (2026-08-05, actual results)

- The `返回工作台` action now runs full submission validation before starting the save/loading flow. When required fields are missing, it opens a TDesign confirmation dialog; `继续填写` closes the dialog and stays on the current page, while `确认返回` proceeds with the existing temporary-save-and-return flow. Invalid formats and mutation failures continue to block navigation and show the existing error message.
- The generated `dist/pages/land-demand/index.wxml` contains `required-return-dialog`, the confirmation text, and the `继续填写` / `确认返回` buttons.
- The focused wizard contract passed 22 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` all passed. The build produced a 760 KB main package.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Return loading animation before success notification (2026-08-04, actual results)

- Added a TDesign button loading state for `返回工作台`. The state starts before the temporary-save mutation, disables repeat taps, and remains active through the route replacement.
- The return path suppresses the filling-page success message and passes `notice=saved` only after the save succeeds. The workbench then displays `暂存成功` after navigation; save or navigation failures clear the loading state and keep the user informed on the current page.
- `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, full `pnpm test` (171 tests across 37 files), `pnpm build`, and `pnpm verify:generated-runtime` all passed. The build produced a 757 KB main package.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Ensure visible return loading animation (2026-08-04, actual results)

- The Mock repository resolves immediately, so a button-only loading state could be replaced before the WeChat renderer painted it. Added a TDesign fullscreen `t-loading` overlay, yielded one render tick before saving, and enforced a 500 ms minimum loading display.
- The success notice remains suppressed during the return operation and is still emitted only through the workbench route notice after navigation.
- Full `pnpm test` passed 171 tests across 37 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Generated `dist/pages/land-demand/index.json` registers `t-loading` and generated WXML contains the conditional fullscreen loader.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Remove artificial loading delay, fix message inset, and restore draft progress (2026-08-04, actual results)

- Removed the artificial 500 ms minimum loading duration. The return flow keeps only one render tick before the fast Mock save so the loading overlay can paint without adding a fixed wait.
- Replaced ineffective page-level Message width overrides with TDesign Message's `offset: [16, 16]` on both filling and workbench notifications, giving the success message visible left/right margins and shadow.
- Temporary saves now retain local step metadata while final submitted records still remove it. Returning from step 4 therefore restores step 4 and the workbench progress rail instead of resetting to step 1.
- Full `pnpm test` passed 171 tests across 37 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Preserve maximum progress and block invalid return (2026-08-05, actual results)

- Returning from step 3 after previously reaching step 5 now preserves `progressStep=5` in the local draft metadata, so the workbench rail and label remain at step 5 while the editable page can stay on step 3.
- The return action validates the full form before navigation. If a value cannot be temporarily saved, it stays on the filling page, jumps to the first invalid step, keeps field errors visible, and shows a TDesign error message: `当前填报内容存在问题，请先修正后再返回工作台`.
- Full `pnpm test` passed 171 tests across 37 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Wizard previous-step tap fix (2026-08-05, actual results)

- Changed the fixed action bar to use explicit `handlePrevious`, `handleSave`, and `handleNext` event handlers instead of inline emits. All three TDesign buttons now use `block` and `min-width: 0`, giving each button an independent full hit area while preserving the existing order and labels.

## Preserve blue future steps and color the current step (2026-08-05, actual results)

- Both the filling-page wizard rail and workbench card now distinguish the current step from the maximum reached step. Reaching step 5 and returning to step 3 keeps steps 4–5 blue instead of gray.
- A valid current step renders green; a current step with a missing required value renders red. The remaining reached steps stay blue in both progress rails.
- Fixed a Wevu runtime edge case where a transient `null` incomplete-step prop caused the whole dynamic class object to fall back to the gray base style. Progress classes now use null-safe expressions and preserve the current-step fallback.
- WeChat DevTools runtime verification on IDE port 40637 / automator port 11228, iPhone 12/13 Pro simulator, SDK 3.17.1: captured `.tmp/progress-current-step3.png` (current step green, later steps blue), `.tmp/progress-current-step3-incomplete.png` (current step red, later steps blue), `.tmp/home-progress-final-restored.png` (workbench green state), and `.tmp/home-progress-incomplete-final.png` (workbench red state). Test data was restored to the original investment value `43` after the red-state check.
- Full `pnpm test` passed 171 tests across 37 files; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Final build main package: 763 KB.
- Focused wizard and step-controller tests passed 25 tests; full `pnpm test` passed 171 tests across 37 files. `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed.
- Closed the project, cleaned the WeChat DevTools compile cache, reopened the exact worktree on port 40637, and confirmed `islogin` returned `{\"login\":true}`. No live screenshot claim was made because the DevTools runtime bridge is not available in this session.

## Restore verification dialog confirm button (2026-08-05, actual results)

- The dynamic `confirm-btn` object was not recognized by the Wevu-generated TDesign Dialog at runtime, leaving only the cancel button. Replaced it with the Dialog's `confirm-btn` slot containing a TDesign Button, preserving the `确认提交` label and binding its loading/disabled states to the submission mutation.
- Focused review/store tests passed 13 tests; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Generated WXML contains `data-testid="verification-confirm"` and `loading="{{props.loading}}"`.
- IDE port 40637 is listening, but project automator port 11228 is not; no new runtime screenshot claim was made.

## Restore native verification dialog actions and guard incomplete codes (2026-08-05, actual results)

- Reverted the custom `confirm-btn` slot and restored TDesign Dialog's native `confirm-btn="确认提交"`, `cancel-btn="取消"`, and `button-layout="horizontal"`; generated WXML now contains the native footer actions and no custom confirmation button slot.
- Added a six-digit guard in both the page handler and submit controller. Typing one character or tapping confirm early now only shows `请输入6位验证码` and never calls the verification mutation.
- Added a dedicated fullscreen TDesign loading state for verification submission and route transition, without reusing the draft-save loading state.
- Focused review/wizard/submit tests passed 36 tests; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Build main package: 770 KB.
- IDE port 40637 is listening, but project automator port 11228 is not; no new DevTools runtime screenshot or interaction is claimed.

## Contextual loading for page transitions and submissions (2026-08-05, actual results)

- Added the shared `usePageTransitionLoading` guard and `PageTransitionLoading` TDesign fullscreen loader. User-triggered transitions now cover login, workbench entry/view/edit/logout, wizard step changes, detail navigation, success-page actions, invalid-record redirects, and the error-page return action.
- Loading text is contextual: `正在登录`, `正在加载`, `正在暂存`, `正在发送验证码`, `正在提交`, `正在返回工作台`, and `正在返回首页`. The success page shows `正在提交` only while its submission result is still loading; `已提交` remains a completed status after the record is loaded.
- Draft save, verification-code sending, final verification submission, and route transitions disable duplicate actions. The fixed wizard action bar also receives the transition state so step buttons cannot be tapped repeatedly.
- Focused tests passed 33 tests; full Vitest passed 175 tests across 38 files with one thread. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, `pnpm analyze:budget`, and `git diff --check` passed. Build main package: 777 KB.
- IDE port 40637 is listening, but project automator port 11228 is not; no new DevTools runtime screenshot or interaction is claimed.

## Restore clickable verification submit button (2026-08-05, actual results)

- The native TDesign Dialog `@confirm` event was present in generated WXML but did not produce a response in the current Wevu runtime. Restored the previously runtime-verified TDesign `cancel-btn` and `confirm-btn` slots, each containing a real TDesign `t-button` with explicit `@tap` handlers.
- Changed the confirmation label to `提交`. The submit button is disabled until six digits are entered, and the page/controller six-digit guard remains in place so partial input cannot trigger a verification mutation.
- Focused review/wizard/submit tests passed 36 tests; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. Generated WXML contains `data-testid="verification-submit"`, `@tap` dispatch, and the `提交` label.
- A new DevTools automator connection was attempted on project port 11228 after the rebuild and timed out after 30 seconds; IDE port 40637 remains listening. No live click or screenshot is claimed.

## Preserve submitted state during unchanged edits and show last submission time (2026-08-05, actual results)

- Editing a submitted record now keeps a form signature for the original submitted snapshot. Local step saves no longer erase the comparison state, so returning without a real field change does not downgrade the record to `草稿待完善`.
- A changed submitted record is still saved as a draft status, while a verified final submission restores status `已提交`.
- Added `lastSubmittedAt` to the Mock record. Draft updates preserve it, final submissions refresh it, and the workbench card displays `上次提交：YYYY-MM-DD HH:mm:ss`. Existing submitted records fall back to their historical `updatetime` when the new field is absent.
- Focused tests passed 47 tests across 4 files; full Vitest passed 177 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, `pnpm analyze:budget`, and `git diff --check` passed. The build reported a 780 KB main package.
- IDE port 40637 is listening, but project automator port 11228 is not; no live DevTools screenshot or interaction is claimed for this change.

## Fix home workbench dynamic data rendering (2026-08-05, actual results)

- Moved the home page shell markup into `src/pages/home/index.vue` so the enterprise card, status, progress, submission time, and action labels are owned by the page's main WXML instead of a generated scoped-slot sidecar.
- `dist/pages/home/index.wxml` now contains the home dynamic bindings directly, and `dist/pages/home` contains no generated scoped-slot sidecar files.
- `pnpm test` passed 177 tests across 38 files; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, and `git diff --check` passed. The preceding build completed successfully with a 781 KB main package.
- Real WeChat DevTools window observation: `.tmp/devtools-after-focus-click.png` displayed `宁波示范智造有限公司`, `91330200MA2DEMO001`, `已提交`, completed progress, last submission time, and both action buttons after the rebuild.
- MCP automator connection was retried and timed out. IDE port 40637 is listening, but project automator port 11228 is not, so MCP page-state/screenshot calls remain unavailable; the screenshot evidence above was captured from the actual DevTools window rather than claimed as MCP output.

## Login form validation and loading cleanup (2026-08-05, actual results)

- Changed the username placeholder and empty-field validation message to `请输入统一社会信用代码`.
- Removed the demo account/password hint card below the form.
- Bound TDesign input error status and tips to the existing field validation refs, so tapping login with empty fields now shows feedback in both inputs.
- Removed the button-level loading prop from login. The page-level TDesign transition loading remains the single `正在登录` indicator, while the button stays disabled during the request.
- Focused tests passed 8 tests; full Vitest passed 177 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, and `pnpm verify:generated-runtime` passed. Build main package: 781 KB.

## Remove duplicate button loading indicators (2026-08-05, actual results)

- Removed `loading` bindings from all TDesign buttons in the login, workbench, filling, detail, success, review, verification-dialog, and wizard-action views.
- Kept the existing disabled guards so repeated taps remain blocked while the corresponding page-level transition, save, verification, or submit loader is visible.
- Full Vitest passed 177 tests across 38 files; `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Build main package: 780 KB.

## Scroll to the first invalid field on Next (2026-08-05, actual results)

- The Next handler now validates the current step, renders its field errors, and scrolls the first invalid field into view. The scroll query uses the existing `data-testid` hooks, reads the field and viewport positions through the Mini Program selector query, and keeps the target 32px below the top header.
- Validation failures remain on the current step; only a valid step transitions to the next step. The selector query and page-scroll adapter fail safely when the host runtime is not ready.
- Added unit coverage for selector-query scroll calculation and the page-level first-error mapping. Full Vitest passed 179 tests across 38 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Build main package: 784 KB.
- WeChat DevTools automator is not available in this session, so no live-device click or screenshot is claimed for this change.

## Fix nested-step selector scope for invalid-field scrolling (2026-08-05, actual results)

- The first implementation queried child-field `data-testid` values from the page context. Generated WXML confirms those controls live inside the `BasicInfoStep`, `LandInfoStep`, `ProjectInfoStep`, and `FinanceContactStep` component WXML, so the page-level selector could return no node.
- Each step component now creates its own Wevu `useSelectorQuery()` factory and watches the current step errors. It locates that component's first invalid field after the error state renders, then uses the shared page-scroll adapter to move the viewport.
- Full Vitest passed 179 tests across 38 files; `pnpm lint`, `pnpm typecheck`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check` passed. Build main package: 784 KB.
- WeChat DevTools automator was retried after rebuilding but timed out after 10 seconds; no live-device click or screenshot is claimed.

## Use native field wrappers as scroll anchors (2026-08-05, actual results)

- The screenshot showed the error feedback appearing while the viewport stayed at the bottom of step 3. The scroll target was changed from TDesign component hosts to native outer `view` wrappers such as `area-field`, `investment-field`, and `phone-field`, which are directly queryable inside each step component.
- Rebuilt WXML contains the native wrapper anchors in every step component. Full build completed with a 785 KB main package; focused wizard tests passed 23 tests after adding anchor coverage.
- The DevTools automator connection remains unavailable, so live-device scroll verification still requires a manual DevTools Compile/Refresh and click test.

## Use page-level cross-component scroll selectors (2026-08-06, actual results)

- Replaced the child-component `createSelectorQuery().in(component)` plus `selectViewport()` calculation with the WeChat page-level `pageScrollTo({ selector, offsetTop, duration })` API. This avoids mixing a component-scoped field query with the page viewport scroll position.
- Added native `id` anchors to all 29 required-field wrappers and targets them with selectors such as `#project-info-step >>> #investment-field`. The invalid-field watcher and step-switch top-scroll path now wait for a native render turn before scrolling.
- Focused scroll/wizard tests passed 26 tests; full `pnpm test` passed 179 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build`, and `git diff --check` passed. The rebuilt main package is 785 KB and generated WXML contains both the step component IDs and field anchor IDs.
- A live MCP reconnect timed out after 10 seconds because the project automator port is unavailable; the two stale `cli.bat auto --auto-port 11228` wrappers created by that attempt were stopped. No live-device scroll result is claimed.

## Remove duplicate step-validation feedback banner (2026-08-06, actual results)

- Removed the bottom green `请先完成第 X 步的必填项` feedback assignment from Next-step validation and submission-target redirects. The field-level required errors and first-invalid-field scrolling remain unchanged.
- Kept the shared feedback area for actual send-code failures, verification progress, and return-to-workbench failures; only the duplicate validation summary is suppressed.
- Focused wizard tests passed 24 tests; full Vitest passed 180 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build`, and `git diff --check` passed. The rebuilt main package is 785 KB.
- WeChat DevTools automator remains unavailable in this session, so no new live-device screenshot or interaction is claimed.

## Remove doubled field separators (2026-08-06, actual results)

- Removed the generic `.field` bottom border. TDesign `t-input`, `t-cell`, and `t-checkbox` controls already render their own separators, so the outer border was drawing a second line at the same boundary.
- Added a contract test to prevent the outer field separator from being reintroduced.
- Focused wizard tests passed 25 tests; full Vitest passed 181 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build`, and `git diff --check` passed. The rebuilt main package is 785 KB.
- No live WeChat DevTools screenshot or interaction is claimed for this change.
## Task 4 final review repair - 2026-08-06

This repair round addressed the two Important review findings in the isolated
worktree `D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`.
No runtime implementation or dependency was changed. No secret, connection
string, password, or signing key was printed or recorded. No live Forguncy
designer upload, host interaction, or HTTP round-trip was observed.

Repair implementation commit:

```text
524bdfe63cd81d1857f3bb08b08baca74f3da483 docs: address JWT refresh review findings
```

The README now requires both `login` and `refresh` routes to be exposed only
through the Forguncy HTTPS endpoint or an equivalent trusted network boundary.
The surface test now scopes contract assertions to the `## Refresh contract`
section through the next same-level heading, checks JSON and form request
examples, checks the five token fields and exact-response/no-user wording,
parses the refresh success JSON to require exactly those five properties, and
checks `FGC_JWT_REFRESH_EXPIRES_MINUTES`/`10080`, `stateless`, and
`cannot be revoked before expiry`.

### TDD repair evidence

The first focused attempt after adding `JObject` parsing exited `1` with the
test-only compile error `CS0103: The name 'JObject' does not exist in the
current context`. Adding `using Newtonsoft.Json.Linq` corrected that test
setup before the intended RED run.

Focused RED command:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~AuthApiSurfaceTests" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code `1`; actual failure was the expected missing HTTPS wording:

```text
Assert.Contains() Failure
Not found: Expose both the login and refresh routes only through the Forguncy site's HTTPS endpoint or an equivalent trusted network boundary.
失败: 1，通过: 16，已跳过: 0，总计: 17
```

After the README update and whitespace-tolerant HTTPS assertion, the same
focused command exited `0`:

```text
已通过! - 失败:     0，通过:    17，已跳过:     0，总计:    17
```

### Release verification

Full Release test command:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code `0`; `107` passed, `0` failed, `0` skipped.

Release build command:

```powershell
dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code `0`; `0` warnings and `0` errors. The final DLL was:

```text
D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
```

The Release DLL reflection probe exited `0` and reported:

```text
TYPE=ForguncyServerApi.Api.AuthApi
BASE=GrapeCity.Forguncy.ServerApi.ForguncyApi
METHOD=Login;RET=System.Threading.Tasks.Task;PARAMS=0;POST=True
METHOD=Refresh;RET=System.Threading.Tasks.Task;PARAMS=0;POST=True
```

`git diff --check` exited `0`. Its only output was the expected LF-to-CRLF
working-copy warnings for edited tracked files; no whitespace errors were
reported.

Post-repair commit status showed only the pre-existing user-owned item:

```text
?? forguncy-server-api/.vs/
```

The `.vs` directory was not staged, removed, or modified.

## JWT HTTP security and contract hardening - 2026-08-06

This repair round addressed the three Important findings and the requested
Minor regression tests in worktree
`D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login`.
No dependency version, schema, `review-final.diff`, or `.vs` content was
changed. No secret, connection string, password, or signing key was printed
or recorded. No live Forguncy designer upload or HTTP round-trip was observed.

Implementation commit:

```text
e130e25b4ec15cc4d48155f05937d57f7de198bd fix: harden JWT HTTP contracts
```

### TDD focused RED/GREEN

Tests were added first. Focused RED command:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~LoginRequestReaderTests|FullyQualifiedName~AuthApiSurfaceTests|FullyQualifiedName~AuthOptionsTests" -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code `1`; actual summary was `6` failed, `48` passed, `0` skipped, `54`
total. Failures were the expected absent cache headers on the login and
refresh HTTP write paths and the existing JSON coercion of numeric/boolean
fields. The boundary tests also include null/object/array values.

The same command after the minimal implementation exited `0`:

```text
已通过! - 失败:     0，通过:    54，已跳过:     0，总计:    54
```

The implementation sets `Cache-Control: no-store` and `Pragma: no-cache` in
the shared `WriteJsonAsync`; actual response tests cover both login and refresh
request-read-failure paths. JSON request fields are accepted only when their
`JToken.Type` is `String`. Refresh expiration `0`, `-1`, and `not-a-number`
have independent AuthOptions regression coverage.

### Release test/build

Full Release test:

```powershell
dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code `0`; `119` passed, `0` failed, `0` skipped.

Release build:

```powershell
dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'
```

Exit code `0`; `0` warnings and `0` errors. Final DLL:

```text
D:\WorkProject\weapp-vite-template\.worktrees\forguncy-jwt-login\forguncy-server-api\bin\Release\net472\ForguncyServerApi.dll
```

### Reflection and repository checks

The net472/Forguncy 8.0.4 reflection probe exited `0`:

```text
TYPE=ForguncyServerApi.Api.AuthApi
BASE=GrapeCity.Forguncy.ServerApi.ForguncyApi
METHOD=Login;RET=System.Threading.Tasks.Task;PARAMS=0;POST=True
METHOD=Refresh;RET=System.Threading.Tasks.Task;PARAMS=0;POST=True
```

`git diff --check` exited `0` before commit; it emitted only expected
LF-to-CRLF working-copy warnings for the seven edited tracked files and no
whitespace errors. The protected `review-final.diff` SHA-256 remained:

```text
6BC34B2FCE7E090CD05840DE8EE5ED46CFDCF1771FDF4FA0848008E15AB11AAD
```

Post-commit status contained only the pre-existing user-owned item:

```text
?? forguncy-server-api/.vs/
```

## origin/main merge verification - 2026-08-07

- `git fetch origin main` exited `0`; `MERGE_HEAD` and `origin/main` both resolved
  to `5daf8e43fcc918a73685e7674491c2ca2fd56378`.
- Resolved the only unmerged path, `reports/verification.md`, by preserving both
  the local MCP handshake record and the remote JWT verification records. No
  conflict markers remain; `git diff --check` exited `0`.
- `pnpm lint` exited `0` with zero warnings.
- `pnpm test` exited `0`: 36 test files and 159 tests passed.
- `pnpm typecheck` exited `0` for both the app and E2E projects.
- `pnpm stylelint` exited `0`.
- `pnpm build` exited `0`; the WeChat Mini Program build completed with a 768 KB
  main package.
- The Forguncy API test command was not executed because the repository's
  `forguncy-server-api/global.json` requires .NET SDK `6.0.400`, while this
  machine has only SDK `9.0.302`. The local Forguncy 8 dependency was present
  at `C:\Program Files\Forguncy 8\Website\bin` and its ServerApi DLL reported
  version `8.0.4.0`.
## Enterprise land-demand API delivery - 2026-08-07

This cycle implemented and verified the explicit enterprise auth API
(login/refresh/getinfo), the shared composition root, and the land-demand
filing API (getlanddemand/addlanddemand/updatelanddemand) against Forguncy
8.0.4 / .NET Framework 4.7.2 in worktree
`C:\Users\18556\.codex\worktrees\e919\weapp-vite-template`. All commands below
are the actually observed results of this cycle; nothing was fabricated.

No secret, connection string, password, or signing key was printed or
recorded. The read-only database preflight received the task-scoped local
database password only through the process environment.

### Task 4 - EnterpriseApi and shared composition root

Commit `3ed091f810a8c63c646789fe97400fdb41673cf3`
(`fix: share enterprise composition root cache`).

| Command | Exit | Result |
| --- | ---: | --- |
| Focused `AuthApiSurfaceTests` (Release, `-p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'`) | 0 | 51 passed, 0 failed |
| Full Release tests | 0 | 176 passed, 0 failed |
| `dotnet build ... --configuration Release` | 0 | 0 warnings, 0 errors |
| SDK reflection probe | 0 | `EnterpriseApi` derives from `GrapeCity.Forguncy.ServerApi.ForguncyApi`; exactly `Login`/`Refresh`/`GetInfo` parameterless handlers with Post/Post/Get attributes |

### Task 5 - LandDemandApi request parsing and routes

Commits `08d79b2c3c3847fc5e609681fac0bd9578817543`
(`feat: add land demand web api`) and
`db46aef88ea05043ea8b8659d60c7b39346ec3d5`
(`fix: propagate land demand cancellation`).

| Command | Exit | Result |
| --- | ---: | --- |
| Focused `LandDemandRequestReaderTests|LandDemandApiSurfaceTests` (initial) | 0 | 40 passed, 0 failed |
| Focused same filter after cancellation fix | 0 | 42 passed, 0 failed |
| Full Release tests after cancellation fix | 0 | 218 passed, 0 failed |
| `dotnet build ... --configuration Release` | 0 | 0 warnings, 0 errors |
| `git diff --cached --check` | 0 | No whitespace errors; only expected LF-to-CRLF warnings |

The write body is read with a `CancellationToken`-aware streaming loop; Add
and Update cancellation during body reads is covered by regression tests and
never becomes a 500 response.

### Task 6 - Documentation, final surface assertions, release verification

Documentation contract tests were written first. Focused RED command
(`FullyQualifiedName~AuthApiSurfaceTests|FullyQualifiedName~LandDemandApiSurfaceTests`)
exited `1` with 3 failed / 44 passed; the failures were the expected README
assertions (six-route list, error-contract rows, response/write whitelist
examples) against the then-current README.

After updating `forguncy-server-api/README.md`:

| Command | Exit | Result |
| --- | ---: | --- |
| Focused `AuthApiSurfaceTests|LandDemandApiSurfaceTests` | 0 | 47 passed, 0 failed |
| Full Release tests | 0 | 223 passed, 0 failed |
| `dotnet build .\ForguncyServerApi.csproj --configuration Release --no-restore -p:ForguncyBin='D:\Program Files\Forguncy 8.0.4\Website\bin'` | 0 | 0 warnings, 0 errors |
| `git diff --check` | 0 | No whitespace errors |

SDK reflection probe (loaded with the Forguncy 8.0.4
`GrapeCity.Forguncy.ServerApi.dll`):

```text
TYPE=ForguncyServerApi.Api.EnterpriseApi BASE=GrapeCity.Forguncy.ServerApi.ForguncyApi
METHOD=GetInfo;PARAMS=0;ATTRS=AsyncStateMachineAttribute,GetAttribute
METHOD=Login;PARAMS=0;ATTRS=AsyncStateMachineAttribute,PostAttribute
METHOD=Refresh;PARAMS=0;ATTRS=AsyncStateMachineAttribute,PostAttribute
TYPE=ForguncyServerApi.Api.LandDemandApi BASE=GrapeCity.Forguncy.ServerApi.ForguncyApi
METHOD=AddLandDemand;PARAMS=0;ATTRS=AsyncStateMachineAttribute,PostAttribute
METHOD=GetLandDemand;PARAMS=0;ATTRS=AsyncStateMachineAttribute,GetAttribute
METHOD=UpdateLandDemand;PARAMS=0;ATTRS=AsyncStateMachineAttribute,PostAttribute
AUTHAPI ABSENT
PROBE=PASS
```

### Read-only MySQL preflight (local development database, no writes)

Connection used `mujunbigdata` with the task-scoped password supplied only
through the process environment. Only read-only queries ran; no
`INSERT`/`UPDATE`/`DELETE`, DDL, or schema change was executed.

| Check | Result |
| --- | --- |
| Tables | `landusedemand_info`, `m_preliminary_list`, `yj_regioninfo` all exist as BASE TABLE |
| Column counts | `landusedemand_info` 44, `m_preliminary_list` 113, `yj_regioninfo` 4 |
| Enterprise/region join | 8215 enterprise rows, 8215 county matches (100% coverage via `yj_regioninfo.id = m_preliminary_list.county`) |
| Filing keys | `landusedemand_info`: PRIMARY (`id`) and unique `crd` (`creditcode`) |

### Acceptance boundary

Unit, build, reflection, and read-only database checks passed locally. No live
Forguncy Designer upload, no real HTTP round-trip, and no real land-demand
database write was performed or claimed in this cycle. Deployment to the
Forguncy 8.0.4 site and end-to-end HTTP acceptance remain separate, unverified
steps.

## Enterprise getinfo region extension - 2026-08-07

This cycle extended the public `GET /customapi/enterpriseapi/getinfo`
response with the authenticated enterprise `region` field. The response
whitelist is now `businessname`, `creditcode`, `county`, and `region`.

| Command | Exit | Result |
| --- | ---: | --- |
| `dotnet restore .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj` | 0 | Server and test project assets restored successfully |
| `dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore --filter FullyQualifiedName~AuthApiSurfaceTests --logger "console;verbosity=normal"` | 1 | Compilation stopped before test discovery because the Forguncy 8.0.4 SDK path is absent; no test pass claimed |
| `pnpm test` | 0 | 35 test files, 155 tests passed |
| `pnpm typecheck:app` | 0 | Passed |
| `git diff --check` | 0 | No whitespace errors; only expected LF-to-CRLF warnings |

The failed .NET command could not resolve `GrapeCity.Forguncy.ServerApi` and
IdentityModel references from the configured
`D:\Program Files\Forguncy 8.0.4\Website\bin` path. No live Forguncy
Designer upload, HTTP round-trip, database write, or SMS integration was
performed in this cycle.

## Bundle Forguncy references - 2026-08-07

The five requested assemblies were copied from the installed Forguncy 8.0.4
runtime into `forguncy-server-api/lib/` and both project files now resolve
them from that repository directory by default. The copied files and SHA-256
hashes are:

```text
GrapeCity.Forguncy.ServerApi.dll|20992|22F73426BE998AD7C7D4511ECBDA72D80E8E8C2639FBFFE3A2C39EE3EC75F54A
Microsoft.IdentityModel.JsonWebTokens.dll|62840|D60426410E7E647253135AC26B75C9BEA07121B95D487BDF0365D8D033702EEE
Microsoft.IdentityModel.Logging.dll|30072|D1AFB987FD12CB057B0E995DAFBA9EFC931FD6CA09705DE61A767B6B1850256E
Microsoft.IdentityModel.Tokens.dll|917408|01E783FE73D241F4B1AF1A5361BE93D3AE0F8E07B6DB499DDD0CF7396AD5AE68
System.IdentityModel.Tokens.Jwt.dll|81784|B173D50731F91A4ACEC60EF575C94290852ED71D894D7880ECFCFF6EAC6882DC
```

| Command | Exit | Result |
| --- | ---: | --- |
| `dotnet restore .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj` | 0 | Server and test assets restored successfully |
| `dotnet test .\forguncy-server-api\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore` | 0 | 223 passed, 0 failed |
| `dotnet build .\forguncy-server-api\ForguncyServerApi.csproj --configuration Release --no-restore` | 0 | 0 warnings, 0 errors |
| `git diff --check` | 0 | No whitespace errors; only expected LF-to-CRLF warnings |

The test assembly resolver and README route assertion were updated to work
without the former machine-specific `D:\Program Files\Forguncy 8.0.4` path.
No live Designer upload, HTTP round-trip, database write, or SMS integration
was performed in this cycle.

## Enterprise SMS verification API - 2026-08-07

This cycle added sendcode and verifycode to EnterpriseApi, the
one-row-per-enterprise enterprise_sms_verification table script, Forguncy
config/message-log repositories, and replaceable HTTP clients for the SMS
authentication and send calls. The HTTP and service tests use in-memory mocks;
the internal SMS endpoints were not contacted.

Because the restricted local SDK process cannot read
C:\Users\hp\AppData\Local\Microsoft SDKs, the .NET Framework commands below
pass empty TargetPlatform* properties to use the repository-bundled
references without probing that denied SDK location.

| Command | Exit | Result |
| --- | ---: | --- |
| Focused SMS service tests (FullyQualifiedName~SmsVerificationServiceTests) | 0 | 6 passed, 0 failed |
| Focused SMS HTTP/request tests (FullyQualifiedName~SmsHttpClientsTests\|FullyQualifiedName~VerificationCodeRequestReaderTests) | 0 | 9 passed, 0 failed |
| Focused API surface tests (FullyQualifiedName~AuthApiSurfaceTests) | 0 | 33 passed, 0 failed |
| Full Release tests | 0 | 240 passed, 0 failed |
| Release server build with the restricted-SDK workaround | 0 | 0 warnings, 0 errors |
| git diff --check | 0 | No whitespace errors; only expected LF-to-CRLF warnings |

No live Forguncy deployment, real HTTP round-trip, database write, or SMS
integration was performed in this cycle.

## API quick-test HTML - 2026-08-07

Added forguncy-server-api/api-test.html as a dependency-free browser page
for the eight custom routes. It keeps test tokens in sessionStorage, does
not persist the login password, and does not make any request until a button
is clicked.

| Check | Exit | Result |
| --- | ---: | --- |
| Extract the inline script and compile it with Node new Function | 0 | HTML_SCRIPT_SYNTAX_OK |
| Extract unique route declarations with rg | 0 | Exactly 8 routes: login, refresh, getinfo, sendcode, verifycode, getlanddemand, addlanddemand, updatelanddemand |

No browser-to-Forguncy request was performed in this cycle; CORS or same-origin
behavior remains dependent on the deployment host.

## Safe API error diagnostics - 2026-08-07

Unexpected `500` responses now accept the opt-in `diagnostics=1` query
parameter. All eight routes report their operation code, exception type, and
safe detail code; only explicitly allow-listed messages are returned. The
default response remains `{"error":"server_error"}` and sensitive exception
text is covered by tests.

| Check | Exit | Result |
| --- | ---: | --- |
| Full Release tests | 0 | 242 passed, 0 failed |
| Release server build with the restricted-SDK workaround | 0 | 0 warnings, 0 errors |
| Inline HTML script compilation with Node | 0 | HTML_SCRIPT_SYNTAX_OK; diagnostics enabled by default |
| `git diff --check` | 0 | No whitespace errors; only expected LF-to-CRLF warnings |

No live Forguncy HTTP request, database write, or SMS integration was
performed in this cycle.

## SMS persistence data-access boundary - 2026-08-07

After deployment testing showed that the physical verification table existed
but the `IDataAccess` lookup still failed, the SMS persistence adapters were
aligned with the confirmed project boundary. `config` remains on Forguncy
`IDataAccess`; `enterprise_sms_verification` and `m_message_log` now use the
existing SqlSugar/MySQL client factory. Enterprise and land-demand tables
already used that same SqlSugar path.

| Check | Exit | Result |
| --- | ---: | --- |
| Full Release tests | 0 | 246 passed, 0 failed |
| Release server build with the restricted-SDK workaround | 0 | 0 warnings, 0 errors |
| SqlSugar mapping/query tests | 0 | Verification table and message-log column/table/update mappings passed |

No live SMS request or database write was performed in this cycle.

## Local HTTP Repository integration - 2026-08-10

The mini-program now configures HTTP adapters at application startup with the
local base URL `http://localhost:17163/`. Authentication calls login, refresh,
and getinfo; land-demand reads and writes call the three listed land-demand
routes.
The sendcode and verifycode routes intentionally remain on the deterministic
local Mock Repository, so no SMS service is contacted. The write adapter sends
only the backend's 26 writable fields and converts form numeric strings to JSON
numbers.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused HTTP client and repository tests | 0 | 3 files, 8 tests passed |
| `pnpm prepare` | 0 | Generated support files refreshed |
| `pnpm typecheck:app` | 0 | Passed |
| `pnpm typecheck:e2e` | 0 | Passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 39 files, 167 tests passed |
| `pnpm test:coverage` | 0 | 39 files, 167 tests passed; 74.85% statements, 68.04% branches |
| `pnpm build` | 0 | WeChat build passed; main package 784 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| `Test-NetConnection localhost -Port 17163` | 0 | Reachable: `True` |
| Read-only `GET /customapi/enterpriseapi/getinfo` without token | 0 | HTTP `401`, confirming the local route is reachable and protected |

No valid enterprise login credentials were used. No real SMS request, land-
demand write, database write, or WeChat DevTools E2E/screenshot was performed
in this cycle. The local API root was reachable during verification, but
authenticated end-to-end acceptance remains pending a valid test account and
runtime acceptance in WeChat Developer Tools.

## HTTP adapter compatibility follow-up - 2026-08-10

The response mapper now accepts the backend's numeric `1/0` representation for
the yes/no fields and the application explicitly keeps the local Mock code at
`123456`, matching the existing offline test flow.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused HTTP client and repository tests | 0 | 3 files, 8 tests passed |
| `pnpm typecheck:app` | 0 | Passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm build` | 0 | WeChat build passed; main package 784 KB |
| `Test-NetConnection localhost -Port 17163` | 0 | Reachable: `True` |
| Read-only `GET http://localhost:17163/` | 0 | HTTP `200` |

Authenticated requests and WeChat DevTools runtime acceptance still require a
valid enterprise test account and a logged-in Developer Tools service port.

## Unify dialogs on native TDesign actions (2026-08-06, actual results)

- Restored the verification dialog's native TDesign `cancel-btn` and `confirm-btn` objects with the same horizontal footer layout as the destructive-clear and required-return dialogs. The verification input, resend countdown, six-digit guard, and loading lock remain unchanged.
- Removed the verification dialog's custom cancel/confirm button slots and their custom action styles. All three application confirmation dialogs now explicitly use `button-layout="horizontal"`.
- Updated the dialog contract tests to require native action props and reject the old custom footer slots. Focused dialog tests passed 31 tests; full Vitest passed 182 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build`, and `git diff --check` passed. The rebuilt main package is 785 KB.
- No live WeChat DevTools screenshot or interaction is claimed for this change.

## Compact workbench return button (2026-08-06, actual results)

- Styled the filling-page `返回工作台` action as a compact 220rpx TDesign extra-small round button with a light outline and subtle shadow, while keeping its existing tap, disabled, and return logic unchanged.
- Focused wizard tests passed 26 tests; full Vitest passed 182 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build`, and `git diff --check` passed. The rebuilt main package is 785 KB.
- No live WeChat DevTools screenshot or interaction is claimed for this change.

## Restore visible native verification actions (2026-08-06, actual results)

- Replaced the verification dialog's dynamic `cancelButton`/`confirmButton` object bindings with native string props `cancel-btn="取消"` and `confirm-btn="提交"`, which are reliably rendered by the current Wevu/TDesign runtime.
- Kept the six-digit guard in `confirm()`: the native 提交 action is visible, but partial codes still cannot emit submit; custom footer slots remain removed.
- Generated WXML contains both native action props and no `slot="cancel-btn"` or `slot="confirm-btn"`. Focused dialog tests passed 31 tests; full Vitest passed 182 tests across 38 files. `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build`, and `git diff --check` passed. The build reported a 785 KB main package.
- WeChat DevTools MCP reconnect timed out after 30 seconds because the project automator session was unavailable; no live screenshot or interaction is claimed.

## origin/main merge verification (2026-08-10, actual results)

- Fetched `origin/main` and merged it into `codex/land-demand-ui-fixes` with merge commit `26f32a9` (`merge: integrate latest origin main`).
- The only merge conflict was `reports/verification.md`; local Mini Program verification records and the main-branch Forguncy API verification records were both preserved. No conflict markers or unmerged paths remain.
- The pre-existing local UI changes were restored after the merge and remain uncommitted in the same five files; no local source change was overwritten.
- Post-merge checks passed: `pnpm test` (39 files, 186 tests), `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm verify:generated-runtime`, `pnpm build` (785 KB main package), and `git diff --check`.

## Latest main sync and UI/API compatibility verification (2026-08-10, actual results)

- Fetched the latest `origin/main` (`359aa2e`) and merged it into
  `codex/enterprise-api-integration` with merge commit `5a150de`. The only
  merge conflict was this verification report; both histories were retained.
- Preserved the user-configured AppID and DevTools project settings. The
  effective mini-program root is `dist/`.

| Command / check | Exit | Result |
| --- | ---: | --- |
| `pnpm install --frozen-lockfile` | 0 | Lockfile up to date; install and prepare completed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 194 tests passed |
| `pnpm test:coverage` | 0 | 42 files, 194 tests; 75.71% statements, 70.00% branches, 77.77% functions, 76.26% lines |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| Focused HTTP adapter tests | 0 | 3 files, 8 tests passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Live DevTools verification of workbench progress (2026-08-13, actual results)

- Connected to the current `e50c` checkout through WeChat DevTools automation, using AppID `wx491b28d7d178edbe`, page `pages/home/index`, SDK `3.17.0`, and the iPhone 12/13 Pro simulator.
- Before clearing the DevTools compile cache, the runtime page data showed `progressLabel=已填写至第 1 步 / 共 5 步`, step 1 active, and steps 2-5 pending even though the loaded form contained step 1 and step 2 values plus `investment=8000` and `project_hydm=2110`.
- Cleared only the target project's DevTools `compile` cache, closed and reopened only `C:\Users\hp\.codex\worktrees\e50c\weapp-vite-template`, then started one automation session on port `10107`.
- After the reload, the live runtime showed `progressLabel=已填写至第 3 步 / 共 5 步`, step 1 and step 2 `home__step--completed`, step 3 `home__step--current home__step--incomplete`, steps 4-5 `home__step--pending`, and the button label `进入第 3 步`.
- This confirms the remaining gray-step report was caused by a stale WeChat DevTools compile cache, not by the API record or progress derivation source. Live screenshot: `.tmp/devtools-home-progress.png`.

| Command / check | Exit | Result |
| --- | ---: | --- |
| `cli.bat cache --clean compile --project <e50c>` | 0 | Target project compile cache cleared; Storage was not cleared |
| `cli.bat close/open --project <e50c>` | 0 | Only the target project was closed and reopened |
| `cli.bat auto --project <e50c> --auto-port 10107` | 0 | Automation session started with AppID `wx491b28d7d178edbe` |
| Direct Automator live page read | 0 | Home runtime classes and progress label matched expected step-3 state |
| Direct Automator screenshot | 0 | `.tmp/devtools-home-progress.png` created |

## Restore step five from a complete server draft after logout (2026-08-12, actual results)

- The logout flow intentionally clears local drafts. After a fresh login, a server-side draft (`landusedemand=2`) therefore has no local `currentStep` metadata and previously defaulted to step 1 even when all submission fields were already saved.
- The land-demand Store now derives step 5 from a complete server draft using the existing `validateSubmission` source of truth. Submitted records continue to open at step 5, and incomplete drafts retain the existing step-1 fallback unless local metadata is available.
- The local API record for the user-provided test account was inspected without recording credentials or tokens: status was `2` and all submission-required fields were present, matching the reported failure mode.
- The generated Mini Program build is ready for manual DevTools compile. Live click-through was not claimed.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused Store/service tests | 0 | 2 files, 24 tests passed |
| `pnpm test` | 0 | 43 files, 214 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Allow incomplete draft return to workbench (2026-08-13, actual results)

- Returning to the workbench saves with `landusedemand=2`. The server now permits missing required and conditional fields for draft saves; final submission still validates them.
- The frontend sends `expect_time` as an Excel/OLE serial, so server validation now accepts both the UI form `YYYY-MM` and the serialized date value. The database storage format remains unchanged.
- Focused server validation tests: 15 passed; focused frontend tests: 40 passed.
- `dotnet test .\ForguncyServerApi.sln --configuration Release --no-restore`: 245 tests passed.
- `pnpm test`: 43 files passed, 216 tests passed.
- `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check`: passed. The last command emitted only expected LF-to-CRLF warnings.
- Server DLL built at `forguncy-server-api/bin/Release/net472/ForguncyServerApi.dll`; no deployment or CustomApi restart was performed.
- Live WeChat Developer Tools click-through was not run in this check.

## Derive workbench progress from entered values (2026-08-13, actual results)

- The workbench previously treated stale local `progressStep=1` as authoritative, so later steps remained gray even when their fields were already populated.
- Added `resolveProgressStep` to derive reached progress from the actual form values; a complete form reaches step 5, and partial values advance to their corresponding step.
- Workbench progress now considers the canonical server record when one exists, while the Store continues to preserve explicit navigation progress and red validation states.
- Enterprise profile defaults for contact/phone do not alone mark step 4 as reached; explicit navigation or a complete form still does.
- Focused validation/store/navigation tests: 3 files, 27 tests passed.
- `pnpm test`: 43 files passed, 219 tests passed.
- `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check`: passed. The last command emitted only expected LF-to-CRLF warnings.
- Live WeChat Developer Tools click-through was not run in this check.

## Derive draft progress from a complete form (2026-08-13, actual results)

- A complete draft could retain stale local `currentStep/progressStep=1`, so the workbench displayed only step 1 even though all fields were valid.
- The Store now promotes `progressStep` to 5 when the persisted or restored draft passes the full submission validation; the currently viewed step is preserved.
- Drafts with missing or invalid fields continue to use their saved progress metadata and keep the existing red-step validation behavior.
- Focused Store/navigation tests: 2 files, 18 tests passed.
- `pnpm test`: 43 files passed, 218 tests passed.
- `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check`: passed. The last command emitted only expected LF-to-CRLF warnings.
- Live WeChat Developer Tools click-through was not run in this check.

## Normalize generic field validation text (2026-08-11, actual results)

- A generic runtime message of `error` is now normalized to `此项必填` before
  it is rendered by any of the four editable land-demand steps.
- Numeric-format and other specific validation messages remain unchanged.
- The rebuilt vendor bundle contains the normalization helper and the required
  field message; DevTools must compile the rebuilt current-root `dist/` before
  the change is visible.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused validation/wizard tests | 0 | 2 files, 37 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 808 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Developer Tools compile-cache clean/open | 0 | Current `e50c` project reopened with AppID `wxf24f20c5412e64f7` |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

### Local HTTP API compatibility

The local service at `http://localhost:17163/` was reachable. Read-only
authenticated compatibility checks passed for the supplied local test account:

| Request | Result |
| --- | --- |
| `POST /customapi/enterpriseapi/login` | HTTP 200; access and refresh token fields returned |
| `GET /customapi/enterpriseapi/getinfo` | HTTP 200; enterprise information returned |
| `POST /customapi/enterpriseapi/refresh` | HTTP 200; refreshed token fields returned |
| `GET /customapi/landdemandapi/getlanddemand` | HTTP 200; land-demand record fields returned |
| Unauthenticated `GET /customapi/enterpriseapi/getinfo` | HTTP 401 with `invalid_token`, confirming protection |

No add/update land-demand request, SMS request, or production write was made.
Captcha send/verify remains on the deterministic local Mock as required.

### WeChat Developer Tools runtime compatibility

- Official DevTools CLI login status was true and the project was opened with
  the configured AppID and `dist/` root.
- Direct runtime inspection connected successfully. The live flow reached
  `pages/login/index` → `pages/home/index` and then
  `pages/land-demand/index` after authenticated login.
- Runtime nodes for the login form, wizard actions, and verification dialog
  were found. Generated WXML included the three TDesign dialog native action
  props (`cancel-btn` and `confirm-btn`); no missing `index.wxml` or AppID
  error appeared in the current runtime session.
- `.tmp/e2e-login.png` was generated by the current E2E run and visually
  inspected as a rendered login page with the form and login button visible.
- Runtime console output contained no error-level entries. Remaining warnings
  were the deprecated `wx.getSystemInfoSync` notice and an iOS date-format
  compatibility warning.

The full `pnpm test:e2e` suite is not green yet: it started 9 tests, the first
failed after 16.9 seconds waiting for `/pages/home/index`, and the remaining
8 were not run. `e2e/land-demand.spec.ts` still uses the old `demo` /
`demo123` fixture while the application is configured for the local HTTP
authentication adapter. The real authenticated read-only flow passed through
the DevTools runtime, but the stale fixture must be replaced with a dedicated
non-production test account before write-path E2E tests can run safely.

The shared-launch helper could not run because the repository has no `tsx`
package, `wv ide info` timed out, and the separate `wv screenshot` command
timed out while connecting to its automator WebSocket. Official CLI plus the
direct runtime connection did succeed, so these are tooling-path limitations,
not a claim that the full E2E suite passed.

## Continue-filling navigation runtime fix (2026-08-10, actual results)

- Reproduced the reported flow in the current WeChat Developer Tools project:
  authenticated login succeeded, the home page query finished, and the
  `land-demand-primary` node was not disabled, but tapping it left the app on
  `pages/home/index`.
- The generated WXML and event dispatcher were present. A differential runtime
  check showed that the target page could be opened with native `navigateTo`,
  while the home page's typed `navigate`/router `push` path did not complete in
  this DevTools runtime session.
- Changed only `src/pages/home/index.vue`: the primary “继续填写” action now
  uses the existing typed `replace` navigation (native `redirectTo` path),
  preserving the existing query parameter and transition guard.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused navigation and transition tests | 0 | 3 files, 8 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm typecheck` | 0 | App and E2E checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 194 tests passed |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |

After the rebuild and DevTools refresh, the same authenticated account flow
reached `pages/land-demand/index?step=1` by tapping the real TDesign button.
The filling page reported `ready=true`, `currentStep=1`, and a successful
read-only land-demand query. No add/update, SMS, or other write request was
made during this fix verification. The runtime screenshot was saved at
`.tmp/continue-filling-fixed.png` and visually confirmed the first-step form,
enterprise fields, and `下一步` action.

The prior full E2E limitation remains unchanged: `e2e/land-demand.spec.ts`
still contains the old `demo` / `demo123` credentials, so it must be given a
dedicated non-production test account before the write-path suite can be
accepted as fully green.

## Remove login prefill and input/button coverage audit (2026-08-10, actual results)

- Removed the login page's prefilled username and password. Both reactive
  values now initialize to empty strings in `src/pages/login/index.vue`.
- Kept `demo` / `demo123` only inside the Mock Repository and legacy E2E
  fixture for offline tests; they are no longer displayed or submitted by the
  login page on initial render.
- Added source-contract assertions preventing either login field from
  regressing to the old defaults.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused product-navigation test | 0 | 1 file, 4 tests passed |
| `pnpm typecheck` | 0 | App and E2E checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 194 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |

The generated `dist/pages/login/index.js` was checked and contains empty
initial values. The current DevTools App Service still reported the old
`demo` values after `reLaunch`; closing/reopening/auto-connecting the IDE did
not refresh that in-memory session, and the explicit cache-clean compile
command timed out. Therefore no live DevTools claim is made for the blank
initial state until the user clicks “编译”/refreshes the current project.

Coverage boundary: the source contains 96 stable `data-testid` hooks and the
E2E suite references 41 locators. Unit/static tests cover field contracts,
validation, conditional visibility, event forwarding, wizard navigation,
dialogs, and the main button actions. Real DevTools checks previously verified
the username/password input controls, login button, authenticated home query,
“继续填写” button, and first-step rendering. The full E2E suite has not
completed with the HTTP account because its fixture still uses the old demo
credentials and later cases perform writes; consequently every input and
button has not been individually accepted through a live DevTools click.

## Authenticated entry redirect and session refresh-path fix (2026-08-10, actual results)

- The application entry remains `pages/login/index`, so a cold app start or
  Developer Tools refresh can initially resolve to the login route even when
  `land-demand.auth` contains a valid session. The login page now checks
  `ensureActiveSession()` during both `onLoad` and `onShow`, then replaces the
  route with the validated `returnTo` target (default `/pages/home/index`).
- The global router guard now also redirects an already authenticated request
  for `/pages/login/index` to `/pages/home/index`. The page-level check remains
  as a fallback for direct native page launches that bypass the router guard.
- Expired sessions are still cleared by `ensureActiveSession()` and are not
  treated as authenticated. The existing refresh repository remains available
  for the separate token-refresh flow; this change addresses the reported
  entry-route redirect and does not claim automatic refresh-token renewal.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused auth/navigation tests | 0 | 4 files, 16 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 194 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| Generated artifact scan | 0 | `dist/pages/login/index.js` contains the page redirect; `dist/app.js` contains the login-route guard |

The initial automated `weapp_devtools_connect` attempt for this worktree
timed out after 30 seconds. The user subsequently confirmed that the compiled
runtime now works. No additional live DevTools claim is made beyond that user
confirmation; the generated artifacts and automated checks above are recorded
as independently verified evidence.

## Clear land-demand draft on logout and re-query after re-login (2026-08-10, actual results)

- Logout now calls `LandDemandStore.clearForLogout()` before clearing the auth
  session. It removes local `draft:land-demand:*` entries and resets the
  in-memory form, step, progress, record and dirty flags.
- `useLandDemandQuery` now accepts a string or a credit-code resolver. The home,
  wizard and success pages resolve the current authenticated enterprise code at
  query-option time, so clearing the session disables the old private query
  instead of refetching it with a stale code; a later login creates the new
  account-scoped query and fetches again.
- Server-side saved records are not deleted on logout. A record already saved as
  a server draft or submitted record can still be returned by the next login;
  only the local editable draft cache is cleared.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused store/query/navigation tests | 0 | 3 files, 24 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 196 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 802 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Raise the WeChat preview source-size limit (2026-08-11, actual results)

- The reported `80051` error was caused by WeChat Developer Tools enforcing the
  2MB preview/real-device-debug source limit: the current preview reported
  `2071KB`.
- Set `setting.bigPackageSizeSupport` to `true` in
  `project.private.config.json`. This enables the Developer Tools 4MB preview
  limit without changing application runtime code or the generated package.
- The current build still reports an 810KB main package. The 2MB error is the
  Developer Tools preview source check, not a missing-page or API error.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Private config JSON parse | 0 | `bigPackageSizeSupport=true`, `libVersion=3.17.0` |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget check passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| `pnpm exec wv preview --project . --qr-format terminal` | blocked | Timed out after 64 seconds without a QR/result; live preview remains unverified |

After reopening or refreshing the current repository root in Developer Tools,
compile once and preview again. The corresponding UI option is “详情 → 本地
设置 → 预览及真机调试时主包、分包体积上限调整为 4M”.

## Expand verification resend button width (2026-08-11, actual results)

- Increased the verification input's reserved right space from `96rpx` to
  `136rpx`.
- Increased the resend button wrapper from `88rpx` to `128rpx`, so the four
  Chinese characters in `重新发送` render completely without covering the
  verification input.
- The generated WXSS contains both updated dimensions.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused review component test | 0 | 1 file, 5 tests passed |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |

## Remove verification-error popup flash (2026-08-11, actual results)

- The send-code and verify-code failures are handled by the existing
  verification dialog. Their expected errors no longer reach the global Query
  mutation error logger as `console.error`, so an invalid or expired code does
  not create a second runtime-error surface.
- The verification dialog now disables TDesign popup and overlay transitions
  (`--td-popup-transition: none` and
  `--td-overlay-transition-duration: 0ms`). Updating the error text therefore
  keeps one dialog mounted instead of showing a short entering/leaving dialog.
- The generated component WXML contains the fixed transition styles and the
  page still contains one `VerificationDialog` instance. `dist/pages/login/index.wxml`
  and `dist/pages/land-demand/index.wxml` both exist after the build.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused verification/query tests | 0 | 3 files, 37 tests passed |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Current-root WeChat DevTools automator connect | blocked | Timed out after 15 seconds; live interaction remains unverified |

## Stabilize the verification dialog error state (2026-08-11, actual results)

- Short-code validation, incorrect-code responses, and expired-code responses
  now update the dialog error state without passing the transient
  `verificationSubmitting` value into the dialog input.
- The error message node is always rendered with a fixed one-line height and
  only toggles visibility/color. This prevents the TDesign center popup from
  recalculating its size and position when the error state changes.
- The page still guards duplicate verification/resend actions in script, so
  removing the visual loading binding does not allow concurrent submissions.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused verification/review/wizard tests | 0 | 2 files, 35 tests passed |
| `pnpm test` | 0 | 43 files, 207 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| `mcp__weapp_vite__weapp_devtools_connect` | blocked | Timed out after 15 seconds; live click-through not verified |

## Open the verification dialog when sending the code fails (2026-08-11, actual results)

- The `mutation.failed` event in this path comes from the send-verification-code
  mutation. Its previous catch branch only wrote page feedback, so no dialog
  was opened when the Mock send-code operation rejected.
- The failure branch now opens `VerificationDialog` as well as the success
  branch, clears the stale code, and displays the mutation error inside the
  dialog. The local verification-code Mock boundary is unchanged.
- The generated page bundle contains `verificationVisible.value = true` in the
  send-code failure branch and still binds `VerificationDialog` to the page.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused verification/review/wizard tests | 0 | 3 files, 44 tests passed |
| `pnpm test` | 0 | 43 files, 207 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 809 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| `mcp__weapp_vite__weapp_devtools_connect` | blocked | Timed out after 15 seconds; live click-through not verified |

## Remove the verification-code error flash (2026-08-11, actual results)

- The verification submit path no longer mounts a full-screen `t-loading`
  overlay. That overlay was visible for the short time between setting
  `verificationSubmitting` and receiving an incorrect-code response, which
  caused the page to flash.
- The extra `nextTick()`/`setTimeout(0)` render yield before verification was
  removed. The dialog remains open on an incorrect code, keeps its error
  message, and only disables the input/resend controls while the request is
  pending.
- The generated WXML contains the verification dialog loading binding but no
  `verification-submit-loading` full-screen node.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused verification/review/wizard tests | 0 | 3 files, 43 tests passed |
| `pnpm test` | 0 | 43 files, 206 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 809 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

Live WeChat Developer Tools click-through was not verified in this run; the
current generated `dist/` must be compiled in the Developer Tools project
bound to this repository root.

## Show the short-code validation message on submit (2026-08-11, actual results)

- The verification dialog no longer suppresses its submit event based on code
  length or unrelated page mutation state. The page owns the submitting lock
  and displays `请输入6位验证码` for short input.
- The six-digit guard remains in the page and submit controller, so an invalid
  code still never calls the verification API or persists the record.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused review/submit/wizard tests | 0 | 3 files, 43 tests passed |
| `pnpm test` | 0 | 43 files, 206 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 809 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Put selector validation feedback inside its control (2026-08-10, actual results)

- Input controls keep one external error node between the field label and the input, with `tips=""` so TDesign cannot render a second message below the input divider.
- Selector and date controls now render their error through the `t-cell` description slot. The message is therefore below that control's title and above the control's own bottom divider, rather than between two adjacent controls.
- Updated `SinglePicker` with an `error` prop and applied the same cell-description placement to park, transfer, special-use, financing, date, and industry selectors. Financing amount also now uses a dynamic error status.
- The latest generated WXML was audited: `SinglePicker` errors are inside its description slot, direct `t-cell` errors use `field__error--inside-cell`, and the deploy-park checkbox has no accidental error prop.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused selector/source-contract tests | 0 | 2 files, 34 tests passed |
| `pnpm test` | 0 | 42 files, 205 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 809 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Scroll only after failed Next validation (2026-08-11, actual results)

- Conditional required-field validation now follows the visual order of the
  land-demand step: `deploy_park` is emitted before `is_specialuse` and its
  dependent `deploy_landtype` field.
- Invalid-field scrolling is now driven by an explicit `scrollRequest` from
  `goNext()`. Updating any input, picker, or conditional choice does not
  trigger scrolling. A missing required field scrolls only after the user
  clicks “下一步”.
- Rebuilt `dist/` from the current `e50c` worktree. A fresh connection attempt
  for this exact project path timed out after 15 seconds, so live Developer
  Tools click-through remains unavailable; compile/refresh the current
  repository root before checking the behavior.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused validation/scroll/wizard tests | 0 | 3 files, 36 tests passed |
| `pnpm test` | 0 | 43 files, 206 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

The current Developer Tools window title is `weapp-vite-wevu-template`, and its
file watcher is bound to the current `e50c` worktree. The live automator
connection still times out; 37 stale `cli.bat auto` wrappers for this same
worktree were identified and stopped without closing the Developer Tools main
process. A manual Compile/Refresh is still required for runtime screenshot
acceptance.

## Place all validation feedback before its control (2026-08-10, actual results)

- Runtime evidence showed that TDesign's dynamic `tips` appears below the
  input separator. When another required field was also empty, the two
  `此项必填` messages were adjacent and looked duplicated.
- Removed dynamic field-level `tips` bindings. Every form error now renders
  once before its matching input, picker, date picker, checkbox, textarea,
  verification input, or confirmation checkbox. TDesign `status` remains
  dynamic for input error styling.
- The generated land-demand WXML now emits `tips=""` and a conditional
  `field__error--before-control` block before each affected control.
- The active `e50c` WXML was rebuilt and audited: the building-area block has
  one error block before `t-input` and no error block after it. The old
  `1498` and Desktop generated bundles still contain the previous after-control
  error nodes and must not be loaded by Developer Tools.
- A source audit covered all 29 validated form fields across basic information,
  land demand, investment project, and finance/contact steps. Each field has
  exactly one conditional error node, all use `field__error--before-control`,
  and no maintained UI source has a dynamic `tips` binding.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused component tests | 0 | 2 files, 33 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 204 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 811 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

Live WeChat Developer Tools click-through remains unverified because the
automator connection timed out. Compile/refresh the current worktree to load
the rebuilt `dist/` output.

## Attach land-demand validation feedback to its control (2026-08-10, actual results)

- The screenshot was from `land-info-step.vue`, which still rendered the
  validation text after the TDesign input or cell. Its bottom separator made
  `此项必填` appear to belong to the following field.
- Required numeric inputs now use TDesign's native `status="error"` and
  `tips` properties, so the message is rendered inside the matching input
  before its separator.
- Picker, date-picker, and checkbox validation text now renders immediately
  before the matching control with shared spacing. The same placement rule was
  applied to the basic-information and finance-contact steps.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused component tests | 0 | 2 files, 33 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 204 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 803 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

Live WeChat Developer Tools click-through remains unverified because the
automator connection timed out. Compile/refresh the current worktree to load
the rebuilt `dist/` output.

## Attach project validation feedback to its control (2026-08-10, actual results)

- The red `此项必填` text was rendered as a separate node after the TDesign
  control, so it appeared below the control's bottom separator and could be
  mistaken for feedback for the next field.
- Numeric project fields now pass validation feedback through TDesign's native
  `status="error"` and `tips` properties, keeping the message inside the
  corresponding input component.
- Picker and textarea validation feedback now renders immediately before its
  corresponding control, with shared spacing for the error block.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused project validation tests | 0 | 2 files, 32 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 203 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 803 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

Live WeChat Developer Tools click-through remains unverified because the
automator connection timed out. Compile/refresh the current worktree to load
the rebuilt `dist/` output.

Live Developer Tools verification was not repeated in this cycle. The user
reported that the runtime was usable after the preceding login-entry fix; the
logout/draft-reset path still needs a manual click-through after compiling the
current `dist` output.

## Clear all local session cache before re-login (2026-08-10, actual results)

- The logout boundary now removes `land-demand.auth` instead of leaving a
  `{ session: null }` marker in WeChat Storage.
- `LandDemandRepository.clearDrafts()` removes the current draft and enumerates
  all `draft:land-demand:*` keys when the platform exposes storage keys. This
  covers drafts left by an older account or an older runtime bundle.
- The HTTP adapter delegates this cleanup to its local-draft adapter. It does
  not delete `mock:land-demand:*` or server records: the real HTTP GET remains
  the source of server-side saved data after the next login.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused storage/persistence/store/repository tests | 0 | 4 files, 29 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 196 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 803 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Generated artifact scan | 0 | `dist/app.js` contains `clearDrafts`; vendor runtime contains storage-key enumeration and draft cleanup |

The current automated WeChat Developer Tools connection attempt timed out after
15 seconds, so the logout/login click-through remains a manual acceptance step:
compile the current repository root after this build, log in, log out, and
confirm that `land-demand.auth` and every `draft:land-demand:*` key disappear.

## Refresh an existing local draft from the fresh login response (2026-08-10, actual results)

- The login redirect now appends a one-time `freshLogin=1` marker.
- Home and editable land-demand pages use that marker only for the first query
  after login. When an existing `draft:land-demand:{creditcode}` is present,
  `LandDemandStore.initializeFromLocalDraft()` replaces its `form` with the
  just-fetched `getlanddemand` form and writes the same key back with a new
  `savedAt`; `currentStep` and `progressStep` are preserved.
- Ordinary refreshes and normal navigation still restore local drafts, so
  unsaved edits are not overwritten outside the fresh-login path.
- The regression fixture reproduces `area: "1"` in Storage and
  `area: "1fsafsaffa"` from `getlanddemand`; after fresh-login initialization
  both the Store and Storage contain `area: "1fsafsaffa"`.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused draft/login-navigation/persistence tests | 0 | 3 files, 20 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 198 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 804 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Generated artifact scan | 0 | Login marker and server-refresh logic are present in generated page/vendor files |

The automated Developer Tools connection remains unavailable due to its
connection timeout. Manual acceptance still requires compiling this current
worktree and confirming the existing draft key changes from the old form value
to the latest `getlanddemand` response.

## Fix home page stuck loading after login (2026-08-10, actual results)

- The home, editable wizard and success pages no longer bind nested Query
  `ComputedRef` values directly in templates. Query pending/error flags are
  exposed as top-level page refs (`queryPending` and `queryFailed`); the
  verification-code pending flag is exposed as `sendCodePending`.
- The generated WXML now binds `wx:if` and button/overlay state to those
  serializable top-level values. This prevents the home `AppLoading` branch
  from remaining truthy after the `getlanddemand` query has completed.
- A host-side login followed by the authenticated `getlanddemand` request
  returned the expected enterprise record, including the current credit code,
  area and `landusedemand` fields. No access token was written to the report.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused page/source-contract tests | 0 | 2 files, 30 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 200 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 805 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Generated WXML scan | 0 | Home uses `queryPending/queryFailed`; wizard uses `queryPending/queryFailed/sendCodePending`; success uses `queryPending/queryFailed` |

The automated WeChat Developer Tools connection still timed out, so live
click-through confirmation remains unavailable in this environment. Compile
the current repository root and refresh once to load the rebuilt `dist/`
output.

## Guard validation during the start-filling transition (2026-08-10, actual results)

- Fixed `hasValue()` so transient `undefined`/`null` fields and malformed
  array fields are treated as empty values instead of reading `.length` from
  `undefined`.
- This covers the short interval where the authenticated land-demand Query
  has completed but the Store form has not yet been initialized, as well as
  the cleared form that exists briefly during logout.
- Added a regression test that runs draft and step validation against an empty
  transient form and verifies the required step-one fields are returned.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused validation/page tests | 0 | 2 files, 32 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 201 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 805 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

Live WeChat Developer Tools inspection remains unavailable because the
automator connection and `pnpm open` both timed out. Compile/refresh the
current worktree so the new `dist` output is loaded.

## Runtime bundle path audit for the login validation error (2026-08-10, actual results)

- The active source and generated bundle in `C:\Users\hp\.codex\worktrees\e50c\weapp-vite-template` contain the guarded implementation:
  `Array.isArray(value) && value.length > 0`.
- The old `C:\Users\hp\.codex\worktrees\1498\weapp-vite-template\dist` and the saved Desktop checkout still contain the old implementation that directly evaluates `value.length`.
- The reported `getmainpackagebundle.js` stack therefore matches a stale or differently bound Developer Tools project, not the rebuilt `e50c` output. The `project.config.json` in the current root points its Mini Program root to `dist/` and uses appid `wxf24f20c5412e64f7`.

| Check | Result |
| --- | --- |
| Current generated `hasValue` guard | Present in `dist/weapp-vendors/wevu-watch.js` (2026-08-10 15:38:47) |
| Old worktree bundle audit | `1498` and Desktop checkout still have direct `value.length` |
| `mcp__weapp_vite__weapp_devtools_connect` for current root | Timeout after 15 seconds; live binding not verified |
| DevTools console capture | No active MCP session |

## Empty land-demand record and progress-state colors (2026-08-10, actual results)

- A GET response with HTTP status `404` is now treated as an empty land-demand record even when the response does not include the `land_demand_not_found` error code. This preserves the new-account flow; the network panel can still display the server's 404 status because the backend uses 404 to represent a missing record.
- Progress state is now scoped to the reached range. Completed steps are green, the current unreached/active step is blue, reached incomplete steps are red, and steps after `progressStep` are gray. A new account starts at step 1, so step 1 is blue and steps 2–5 are gray.
- The home page and the editable wizard use the same reached-range rule.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused HTTP/progress/navigation tests | 0 | 3 files, 34 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 202 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 803 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| Generated artifact scan | 0 | Status-only 404 handling and reached-range progress bindings are present in `dist/` |

## Keep the read-only first step blue (2026-08-10, actual results)

- Unsubmitted progress no longer treats step 1 as a completed step when later steps have been reached. The first step remains blue because it contains authenticated read-only identity information; only steps 2–4 can become green completed steps before submission.
- The generated home page and wizard component both contain the `step > 1` completion guard, and the home generated WXSS contains the gray pending-node styling.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused progress/navigation tests | 0 | 2 files, 30 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm test` | 0 | 42 files, 202 tests passed |
| `pnpm build` | 0 | WeChat build passed; main package 803 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Keep only the current complete step green (2026-08-11, actual results)

- The filling-page progress rail no longer marks every step before
  `progressStep` as green. Reached but non-current steps remain blue.
- The current step is green only when it has no validation errors; an
  incomplete current step remains red. Step 1 remains blue because it is the
  read-only identity step.
- The workbench progress card uses the same rule for its resume step, while a
  submitted record continues to show all five steps as complete.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard/progress/store tests | 0 | 3 files, 44 tests passed |
| `pnpm test` | 0 | 43 files, 206 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget passed |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Guard transient validation props before TDesign rendering (2026-08-11, actual results)

- The Developer Tools warning showed TDesign `input.status` and the custom
  `SinglePicker.error` receiving `null` during the land-demand step's initial
  or transition render.
- The four editable step components now accept a transiently missing/null
  `errors` prop, use `props.errors ?? []` for invalid-field scrolling, and use
  `props.errors?.find(...)?.message ?? ''` for all string bindings. This keeps
  the downstream TDesign and picker properties concrete instead of allowing a
  failed template expression to become `null`.
- The rebuilt generated component JavaScript contains both null-safe forms in
  all four steps. The live DevTools console could not be re-read because the
  current-root automator connection timed out after 15 seconds.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component contract | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated null-safety scan | 0 | All four step bundles contain `props.errors?.find` and `props.errors ?? []` |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Current-root WeChat DevTools automator connect | blocked | Timed out after 15 seconds; live warning recheck remains unverified |

## Keep wizard steps mounted during previous/next transitions (2026-08-11, actual results)

- The latest runtime stack identifies `goPrevious -> goToStep` as the trigger.
  The page used `v-if / v-else-if` for the five step components, so Wevu
  destroyed the outgoing step and briefly propagated `null` into its typed
  `SinglePicker.error` and TDesign `input.status` bindings.
- All five step components now remain mounted and are hidden with native
  `hidden` bindings. This removes the destroy/recreate boundary while keeping
  only the current step visible. The four invalid-field scroll hooks accept an
  active-step guard, so hidden steps cannot scroll to stale errors.
- The generated page WXML contains five `hidden` step wrappers and no
  step-switching `wx:if` boundary. Developer Tools was closed and reopened for
  the current `e50c` project and compiled the new package at 11:45.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard and invalid-field-scroll tests | 0 | 2 files, 31 tests passed |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 811 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Refresh the Forguncy CustomApi runtime after invalid-request reports (2026-08-12, actual results)

- The running local service was loading `C:\ProgramData\Forguncy\hp\8543\WebSite\CustomApi\ForguncyServerApi.dll` from 2026-08-07, while the current source had a different Release DLL built on 2026-08-12. This explains why the Mini Program could still receive the old `invalid_request` behavior after the frontend was rebuilt.
- The old deployed DLL was backed up to `.tmp/ForguncyServerApi.before-update-20260812-154221.dll`, the current Release DLL was copied into the active Forguncy CustomApi directory, and the service was restarted.
- The restarted service loaded the updated DLL path; the target SHA-256 matched the Release build. An unauthenticated probe returned the expected `401 {"error":"invalid_token"}`. No credentials or tokens were recorded.

| Command / check | Exit | Result |
| --- | ---: | --- |
| `dotnet test forguncy-server-api/ForguncyServerApi.sln --configuration Release --no-restore -p:ForguncyBin="C:\\Program Files\\Forguncy 8\\Website\\bin"` | 0 | 244 tests passed, 0 failed, 0 skipped |
| Deployed DLL hash comparison | 0 | Active CustomApi DLL matches `bin\\Release\\net472\\ForguncyServerApi.dll` |
| `GET http://localhost:17163/customapi/landdemandapi/getlanddemand` without token | 0 | Expected HTTP 401 `invalid_token` |
| Live WeChat Developer Tools submit click-through | not run | The user must recompile the current project in DevTools and retry the verification dialog |
| Developer Tools CLI close/open | 0 | Current `e50c` project reopened and compiled |
| Current-root WeChat DevTools automator connect | blocked | Timed out after 10 seconds; interactive tap recheck remains unavailable |

## Reopen the current DevTools project after compile-cache invalidation (2026-08-11, actual results)

- The exact compile-cache directory for the current `e50c` project was moved
  to a timestamped `-stale-20260811-1128` backup; no source or user data was
  deleted. The original cache directory was then recreated by Developer Tools.
- The current project was reopened through the installed Developer Tools CLI
  with `open --project C:\Users\hp\.codex\worktrees\e50c\weapp-vite-template`.
  The current cache was recreated at 11:33 and again at 11:37; its cached
  `SinglePicker` and parent land-demand bundles contain the nullable error
  contract and all seven `|| ""` picker error fallbacks.
- This proves that the Developer Tools cache now contains the latest generated
  package. An interactive warning recheck still requires the Developer Tools
  window to compile and exercise the page; the MCP automator connection timed
  out before it could read the runtime console.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Developer Tools CLI `open --project ...` | 0 | Current `e50c` project opened; main window title `weapp-vite-wevu-template` |
| Current compile-cache scan | 0 | Recreated cache contains `error: [String, null]`, `errorText`, and seven parent `|| ""` bindings |
| Current-root WeChat DevTools automator connect | blocked | MCP timed out after 20 seconds; runtime warning recheck remains unverified |

## Force concrete picker error bindings for DevTools incremental builds (2026-08-11, actual results)

- The supplied runtime capture at 11:03 contained both the old
  `SinglePicker.error` and TDesign `input.status` null warnings. The current
  source and generated bundle now normalize the four-step `errors` prop, the
  `SinglePicker.error` prop itself, and all seven parent picker bindings before
  they reach a child component.
- Developer Tools logs show the active project path is
  `C:\Users\hp\.codex\worktrees\e50c\weapp-vite-template` and that it rebuilt
  the current `dist/` package at 11:11. The runtime console could not be
  queried through MCP because the automator service timed out after 20 seconds.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component contract | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated parent-binding scan | 0 | 7 picker error bindings normalize `null` to `""`; nullable picker and step-1 progress contracts present |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Current-root WeChat DevTools automator connect | blocked | Timed out after 20 seconds; live warning recheck remains unverified |

## Normalize nullable picker errors and mark step 1 complete (2026-08-11, actual results)

- `SinglePicker.error` now accepts the transient `null` value that Wevu can
  provide during component initialization and normalizes it to an empty string
  before rendering. This removes the custom component's String/null type
  mismatch without displaying a duplicate error message.
- The current step 1 progress node is now green. Later steps retain the
  existing rule: they become green only when their current validation state is
  complete; incomplete current steps remain red.
- When step 1 is active, its incomplete class is suppressed so a transient
  step-one validation result cannot override the green complete class.
- The generated `dist` bundle contains `error: { type: [String, null] }`, the
  `errorText` normalization, and the step-1 completion condition.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component contract | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 810 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated artifact scan | 0 | Nullable picker prop/normalization and step-1 completion are present in `dist/` |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Current-root WeChat DevTools automator connect | blocked | Timed out after 15 seconds; live warning recheck remains unverified |

## Make typed validation props concrete during first attachment (2026-08-11, actual results)

- The new runtime capture still showed `tdesign-miniprogram/input.status` and
  `SinglePicker.error` receiving `null` from the initial Wevu attachment path;
  the previous keep-mounted change alone did not prevent this path.
- All TDesign input `status` bindings in login, the four editable steps, and
  the verification dialog are now literal `"default"` strings. Validation
  messages remain rendered as the existing red text beside each control.
- Picker validation messages are projected through a named `error` slot inside
  `SinglePicker`'s cell description. Current parents no longer bind a dynamic
  `error` prop, so the native custom component receives its default empty
  string instead of a transient null.
- The generated WXML contains literal `status="default"` values and slot-based
  picker errors; the current-root Developer Tools project was closed and
  reopened after the build. The live automator connection still timed out, so
  the warning-free runtime result remains pending manual compile/interactions.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard/navigation tests | 0 | 2 files, 34 tests passed |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 807 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated typed-prop scan | 0 | Source has no dynamic `status` bindings or picker `error` bindings; generated WXML uses literal status values |
| Developer Tools CLI close/open | 0 | Current `e50c` project reopened after the rebuild |
| Current-root WeChat DevTools automator connect | blocked | Timed out after 15 seconds; live warning recheck remains unverified |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Remove financing fields from the filing UI and API contract (2026-08-12, actual results)

- Step 4 remains available as 联系人信息; the financing selector, financing
  amount, and financing time controls are removed from the form model, review
  groups, validation, progress label, and E2E field bridges.
- The HTTP repository and payload serializer no longer write or map the three
  fields. Store/default boundaries remove the same keys from drafts created by
  older builds before they can re-enter the form or request body.
- Forguncy request/response DTOs, request whitelist, validation, service
  mapping, update command, examples, and API contract tests no longer expose
  the fields. The legacy database-mapped columns remain in `LandDemandRecord`
  for schema compatibility but are not read or written by the API boundary.

| Command / check | Exit | Result |
| --- | ---: | --- |
| `pnpm test` | 0 | 43 files, 208 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 800 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `pnpm analyze:budget` | 0 | Package budget check passed |
| `dotnet restore forguncy-server-api/ForguncyServerApi.sln` | 0 | Both Forguncy projects restored |
| `dotnet test forguncy-server-api/ForguncyServerApi.sln --no-restore` | 0 | 243 tests passed, 0 failed, 0 skipped |

## Keep office as optional free-form text in step 4 (2026-08-12, actual results)

- `office` is an optional job-title field and is explicitly excluded from numeric validation, even if the numeric field set changes in a future form revision.
- The generated runtime contains the same guard, and the step-4 office input is not emitted with `type="digit"`.
- If the old numeric message remains visible, the active WeChat Developer Tools project is using stale generated output or another worktree; rebuild and compile the current repository root, not `dist/`.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused validation and wizard tests | 0 | 2 files, 38 tests passed |
| `pnpm test` | 0 | 43 files, 209 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 800 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated office-field scan | 0 | Explicit office text guard present; office input has no `type="digit"` |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Diagnose invalid land-demand status from the local API (2026-08-12, actual result)

- A local login using the user-provided enterprise account succeeded; no password or token was recorded.
- `GET /customapi/landdemandapi/getlanddemand` returned HTTP 200, but the top-level `landusedemand` value was the string `"0"`.
- The current contract accepts only `"2"` for a draft and `"1"` for a formal submission. The error is therefore caused by the existing record's status value, not by a missing record or a network failure.

| Check | Exit | Result |
| --- | ---: | --- |
| Local login followed by authenticated get-land-demand request | 0 | HTTP 200; `landusedemand="0"`, rejected by the client status guard |

## Treat legacy land-demand status 0 as unsubmitted (2026-08-12, actual results)

- Read-only responses with `landusedemand="0"` are now accepted as legacy unsubmitted records instead of raising a status error.
- The home page displays `尚未填报` and `开始填报` for that record. Because the row still exists, the first save or submission uses the update route and writes only the supported status `"2"` or `"1"`.
- Write payload types remain restricted to `"2"` (draft) and `"1"` (formal submission); invalid write statuses are unchanged.
- The current-root WeChat build is ready for manual Developer Tools compile. No live Developer Tools click-through was claimed in this verification.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused HTTP repository and navigation tests | 0 | 2 files, 9 tests passed |
| `pnpm test` | 0 | 43 files, 210 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 800 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated status scan | 0 | `dist/app.js` accepts `landusedemand="0"`; generated home page shows the unsubmitted start state |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Live WeChat Developer Tools compile/click-through | not run | Manual runtime confirmation remains pending |

## 正式环境登录成功重测（2026-08-19，实际结果）

- 使用当前工作树和已启用的微信开发者工具服务端口 `40637`，通过 Automator 端口 `10149` 连接并执行登录页到首页的最小运行时验证。
- 登录成功后实际跳转到 `pages/home/index?freshLogin=1`；首页运行时数据为 `authorized=true`、`queryFailed=false`、`submitted=true`。
- 服务端返回企业名称“宁波市测试有限公司”，页面状态为“已提交”，上次更新时间为 `2026-05-06 10:48:59`。这证明正式接口登录及登录后的企业信息、用地需求查询链路已在微信开发者工具运行时打通。
- 未执行任何填报修改或提交操作；未将账号、密码、token 或完整请求体写入仓库或报告。

| 命令 / 检查 | 结果 | 实际证据 |
| --- | --- | --- |
| `weapp_devtools_connect` | 通过 | 连接到当前 `a07f` 项目，初始页面为 `pages/login/index`。 |
| 正式环境登录点击 | 通过 | 登录页跳转至 `pages/home/index?freshLogin=1`。 |
| 首页运行时状态 | 通过 | `authorized=true`、`queryFailed=false`、`submitted=true`，服务端企业信息已展示。 |

## 正式接口验证重跑（2026-08-19，实际结果）

本次重跑未修改源码。首次构建后重新生成产物，TDesign 兼容性补丁已生效，生成运行时校验由失败恢复为通过。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm test` | 1 | 42 个文件通过、221 个测试通过；同一个 `land-demand-wizard.test.ts` CRLF/LF 源码字符串断言失败。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 807 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified. |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 正式 API / 微信开发者工具运行时验证 | 未执行 | 未使用真实账号，未声称正式接口可达。 |

## 启动正式环境测试（2026-08-19，实际结果）

- 已从当前工作树 `C:\Users\hp\.codex\worktrees\a07f\weapp-vite-template` 构建并打开微信开发者工具项目；`wxfilewatcher_x64.exe` 观察到的项目路径为当前 `a07f` 工作树，不再是旧的 `e50c` 工作树。
- 生成产物中的默认 API 基地址为 `http://183.134.232.143:8082/components/nx/yz/`。
- 正式接口主机的无账号 `GET /customapi/enterpriseapi/login` 探测返回 HTTP 404；登录契约为 POST，因此该结果只证明主机可达，不代表登录失败或接口不可用。
- DevTools 自动化连接到当前项目超时，自动端口 `10148` 未监听；未执行真实账号登录、页面点击或小程序运行时请求断言。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm build` | 0 | 微信小程序构建通过；主包 807 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified. |
| `pnpm open` | 手动终止等待进程 | 当前项目监听路径已切换到 `a07f` 工作树，DevTools 项目已启动。 |
| `weapp_devtools_connect` | 超时 | DevTools 自动化服务端口未连通。 |
| `curl.exe` 无账号 GET 探测 | 0 | HTTP 404；仅作主机连通性证据，未发送真实凭据。 |

## 正式环境登录运行时测试（2026-08-19，实际结果）

- 已检测到微信开发者工具服务端口 `40637` 已启用；通过官方 `auto` 命令为当前项目建立 Automator 端口 `10149`。
- DevTools 运行时连接成功，确认项目路径为 `C:\Users\hp\.codex\worktrees\a07f\weapp-vite-template`，当前页面为 `pages/login/index`。
- 使用用户提供的测试账号执行一次登录。页面保持在登录页，运行时 `errorMessage` 为“企业信息不存在”，没有建立会话或进入首页。该结果确认请求已到达正式接口并收到业务错误响应；不能视为登录成功。
- 测试结束后已清空运行时中的用户名和密码；没有将账号、密码、token 或完整请求体写入仓库或报告。

| 命令 / 检查 | 结果 | 实际证据 |
| --- | --- | --- |
| `detectWechatDevtoolsServicePort()` | 通过 | `servicePort=40637`、`servicePortEnabled=true`。 |
| 官方 `cli.bat auto --project <current> --auto-port 10149` | 通过 | 返回 `auto`，端口 `10149` 监听。 |
| `weapp_devtools_connect` | 通过 | 连接到当前 `a07f` 项目，页面为登录页。 |
| 正式环境登录点击 | 业务失败 | 页面显示“企业信息不存在”；未进入首页。 |

## 接入正式环境 API（2026-08-19，实际结果）

- 正式环境统一基地址改为 `http://183.134.232.143:8082/components/nx/yz/`；登录、刷新、企业信息和用地需求 Repository 继续使用原有相对路由，验证码与本地草稿仍保持 Mock/Storage 边界。
- TDD RED：新增默认登录 URL 断言后，聚焦测试退出 1；实际收到的 URL 仍为 `http://localhost:17163/customapi/enterpriseapi/login`。
- TDD GREEN：切换基地址后，正式 URL 聚焦测试退出 0，1 个文件、4 个测试通过。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/platform/http-client.test.ts`（切换前 RED） | 1 | 1 个测试失败；默认 URL 仍指向本地地址。 |
| 同一聚焦命令（切换后 GREEN） | 0 | 1 个文件、4 个测试通过。 |
| `pnpm typecheck:app` | 0 | App TypeScript 检查通过。 |
| `pnpm typecheck:e2e` | 0 | E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 零警告产品 lint 通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 1 | 42 个文件通过、221 个测试通过；既有 `tests/unit/components/land-demand-wizard.test.ts` 的 1 个源码字符串断言因 Windows `core.autocrlf=true` 产生的 CRLF/LF 差异失败，与本次 API 变更无关。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 807 KB。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `pnpm verify:generated-runtime` | 1 | 既有 TDesign 生成产物仍包含 `getSystemInfoSync`，被运行时兼容性断言阻断；与本次 API 变更无关。 |
| 生成产物正式 URL 检查 | 0 | `dist/weapp-vendors/wevu-watch.js` 已包含正式环境基地址。 |
| `git diff --check` | 0 | 无空白错误，仅有 Windows LF→CRLF 转换警告。 |
| 正式 API / 微信开发者工具运行时验证 | 未执行 | 未使用真实账号发起登录，也未声称网络可达或 DevTools 交互通过。 |

## Open submitted edits at the first invalid step (2026-08-13, actual results)

- The workbench `修改填报` action no longer defaults to step 5. When no step was explicitly selected, it now uses the existing `resumeStep`, which is the first step returned by the submitted-record validation.
- An explicitly selected progress step remains respected, so intentional step navigation is unchanged.
- Focused navigation test: 1 file, 4 tests passed.
- `pnpm test`: 43 files passed, 216 tests passed.
- `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check`: passed. The last command emitted only expected LF-to-CRLF warnings.
- Live WeChat Developer Tools click-through was not run in this check.

## Store and display last update time as OLE serial (2026-08-13, actual results)

- The workbench label is now `上次更新时间` and reads `landusedemand_info.updatetime` for both draft and submitted records.
- The CustomApi service generates a new Excel/OLE Automation serial on every add, draft save, edit, and submit operation. Existing legacy timestamp strings remain readable by the frontend adapter.
- The success page now labels the same field `更新时间`.
- No database migration or CustomApi restart was performed by this check.

## Keep Excel timestamp conversion inside the HTTP adapter (2026-08-13, actual results)

- The reported runtime error `require_common.readExcelDateTime is not a function` was caused by the generated page depending on a public vendor export that was not available in the runtime vendor loaded by WeChat Developer Tools.
- Timestamp conversion is now local to `src/features/land-demand/http-repository.ts`; generated `dist/app.js` contains the local converter and no longer references `require_common.readExcelDateTime`.
- `pnpm test`: 43 files passed, 216 tests passed.
- `pnpm typecheck`, `pnpm lint`, `pnpm stylelint`, `pnpm build`, `pnpm verify:generated-runtime`, and `git diff --check`: passed. The last command emitted only expected LF-to-CRLF warnings.
- Live WeChat Developer Tools recompile/click-through was not run in this check.

| Command / check | Exit | Result |
| --- | ---: | --- |
| `pnpm test` | 0 | 43 files, 216 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 805 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| CustomApi `dotnet test` | 0 | 244 tests passed, 0 failed, 0 skipped |
| CustomApi `dotnet build` | 0 | Release DLL built with 0 warnings and 0 errors |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Live WeChat Developer Tools/API click-through | not run | Manual runtime confirmation remains pending |

## Keep completed workbench progress blue (2026-08-12, actual results)

- The workbench previously mapped a submitted record (`landusedemand="1"`) to all five `completedSteps`, which applied the green success style to every progress number.
- Submitted records now keep all five steps reached and blue by leaving `completedSteps` empty; submitted records also skip incomplete-step coloring so a valid completed filing cannot be overlaid with red status.
- Draft and partially completed records retain their existing green/blue/red/gray behavior. This change only affects the submitted-record branch on the workbench.
- No live WeChat Developer Tools click-through was run; the rebuilt runtime is ready for manual compile from the current repository root.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component tests | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 214 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Live WeChat Developer Tools compile/click-through | not run | Manual runtime confirmation remains pending |

## Validate database values against current picker options (2026-08-14, actual results)

- Frontend validation now checks every visible dictionary-backed field against
  the same options used by the UI: intended park, expected month (2020-01
  through 2040-12), yes/no choices, special land type, national-industry leaf,
  industry track, and track direction.
- Multi-select deploy parks reject unknown values and the invalid combination
  of Ningbo city with a concrete area. Hidden conditional fields are skipped,
  so stale values under `is_deploy=否` or `is_specialuse=否` do not create an
  error for controls that are not visible.
- An old database value such as an unknown `expect_park` now produces a field
  error and makes step 2 incomplete instead of treating the field as complete.
- The current worktree built successfully. Live runtime click-through could
  not be completed: the DevTools CLI auto command succeeded on HTTP port
  40637, but the MCP/Automator WebSocket connection on port 10107 timed out.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused validation test | 0 | 11 tests passed |
| `pnpm test` | 0 | 43 files, 221 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 807 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| WeChat DevTools CLI auto setup | 0 | Current project/AppID accepted on HTTP port 40637 |
| Live WeChat Developer Tools compile/click-through | not run | Automator connection to port 10107 timed out |

## Convert expected land time Excel serial values (2026-08-13, actual results)

- Forguncy/Excel OLE Automation serial `45992` represents `2025-12-01`; the
  month picker continues to use the frontend value `2025-12`.
- The HTTP adapter now sends the serial as the string `"45992"` so it remains
  compatible with the current CustomApi request reader, while reads accept both
  numeric and string serial responses and map them back to `YYYY-MM`.
- No server restart or database migration was performed. Live WeChat Developer
  Tools and the local API were not connected during this check.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused HTTP repository test | 0 | 1 file, 9 tests passed |
| `pnpm test` | 0 | 43 files, 215 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm build` | 0 | WeChat build passed; main package 804 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated adapter scan | 0 | `dist/app.js` contains serial read/write conversion |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Validate submitted workbench progress from the server record (2026-08-13, actual results)

- The workbench previously derived `incompleteSteps` from `landDemandStore.form`, which may be a retained local draft and not the latest submitted `getlanddemand` record. This could leave all submitted progress numbers blue even when the server record contained a missing or malformed field.
- Submitted records now construct a validation form from the current authenticated enterprise profile plus the Query record returned by `getlanddemand`; unsubmitted records continue to validate the editable Store form.
- Submitted error steps remain red through the submitted-card red override. A submitted record with no errors remains blue; unsubmitted complete-current, invalid, and unreached step colors remain unchanged.
- The generated home runtime contains `validationForm`, the server-record form construction, and the submitted red override. The WeChat DevTools MCP connection timed out twice, so no live compile/click-through result is claimed.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused navigation and wizard tests | 0 | 2 files, 34 tests passed |
| `pnpm test` | 0 | 43 files, 214 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 803 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated home runtime scan | 0 | Server-record validation form and submitted red selectors present in `dist/pages/home/index.js`/`index.wxss` |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| WeChat DevTools MCP connect/active-page | blocked | Timed out; live runtime confirmation remains pending |

## Show validation errors for submitted records on the workbench (2026-08-12, actual results)

- Submitted records now continue through the same `validateStep` path on the workbench instead of unconditionally returning an empty incomplete-step list.
- A submitted record with missing or malformed values keeps the affected step red, including its connector. A submitted record with no validation errors remains blue for all five steps.
- The draft-only green classes remain guarded by `!submitted`; unsubmitted records therefore keep the existing rule that a complete current step may be green while invalid reached steps are red and unreached steps are gray.
- The filling page already applies the same step validation to submitted records; no separate validation path was introduced. No live WeChat Developer Tools click-through was run.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component tests | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 214 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 802 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated home runtime scan | 0 | Submitted records retain incomplete-step classes and red override styles |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Live WeChat Developer Tools compile/click-through | not run | Manual runtime confirmation remains pending |

## Keep submitted workbench progress blue without removing draft red/green states (2026-08-12, actual results)

- The previous workbench fix removed the submitted record from `completedSteps`, but the page still exposed a separate `home__step--completed` class for every reached step. The submitted branch now explicitly suppresses all draft-only completed/incomplete classes and adds a submitted-card blue override for both step numbers and connectors.
- The color rules remain available for unsubmitted records: missing or invalid fields still mark the affected reached step red, and a reached current step with no validation errors can still be green. Unreached steps remain gray.
- The rebuilt generated runtime contains the submitted blue override and the guarded class expressions. No live WeChat Developer Tools click-through was run.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component tests | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 214 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 802 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated home runtime scan | 0 | Submitted class guards and blue override present in `dist/pages/home/index.js`/`index.wxss` |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Live WeChat Developer Tools compile/click-through | not run | Manual runtime confirmation remains pending |

## Return saved enterprise phone from getinfo (2026-08-12, actual results)

- The previous contract returned only business name, credit code, county, and
  region from `getinfo`. The frontend therefore initialized `enterprise.phone`
  as an empty string after a fresh HTTP login.
- `EnterpriseRepository` now reads the saved phone from
  `landusedemand_info.phone`; the authenticated `getinfo` response includes a
  `phone` field and returns an empty string when the enterprise has no filing
  record yet.
- The frontend accepts the new field, uses the server value when present, and
  keeps an unsaved previous value only when the server has no phone. The field
  remains editable and the existing land-demand save/update payload continues
  to write `phone` to `landusedemand_info.phone`.
- No production credentials, phone numbers, or tokens were recorded in this
  report. Live WeChat Developer Tools interaction was not run.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused HTTP auth repository test | 0 | 2 tests passed |
| Forguncy API Release tests | 0 | 244 tests passed, 0 failed, 0 skipped |
| `pnpm test` | 0 | 43 files, 210 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 800 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated phone scan | 0 | `dist/app.js` reads `getinfo.phone` and maps it into the auth profile |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Do not parse an empty verification-submit write response as a land-demand record (2026-08-12, actual results)

- The verification dialog is only the final confirmation UI. After the local
  six-digit Mock verification succeeds, the page intentionally submits the
  completed filing through `addlanddemand` or `updatelanddemand`.
- Some deployed Forguncy versions return a successful empty body, success
  marker, or response envelope from that write route. The old HTTP adapter
  passed the acknowledgement to the land-demand record mapper, which produced
  the misleading `用地需求数据格式不正确` error.
- The adapter now always GETs the canonical record after a successful write and
  also unwraps `data`, `record`, or `result` response envelopes for GET results.
  The verification dialog remains open only for actual verification or write
  failures.
- No live WeChat Developer Tools interaction was run; the generated runtime
  contains the fallback GET and envelope handling.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused repository/wizard tests | 0 | 2 files, 38 tests passed |
| `pnpm test` | 0 | 43 files, 213 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| Generated fallback scan | 0 | `dist/app.js` GETs the record after an empty write response and unwraps envelopes |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |

## Show loading state while submitting verification code (2026-08-12, actual results)

- The verification dialog now receives `verificationSubmitting` as its loading state, so the code input and resend action remain locked while the verification and filing request is in flight.
- A dedicated fullscreen `PageTransitionLoading` layer displays `正在提交` during the submit request. `nextTick()` yields once before starting the request so Wevu can render the loading state first; the overlay is cleared in the existing `finally` path on both success and failure.
- The submit state is also included in the page-level `submitting` computed value, keeping other submit controls disabled during verification submission.
- No live WeChat Developer Tools click-through was run; the generated runtime is ready for manual compile from the current repository root.

| Command / check | Exit | Result |
| --- | ---: | --- |
| Focused wizard component tests | 0 | 1 file, 30 tests passed |
| `pnpm test` | 0 | 43 files, 214 tests passed |
| `pnpm typecheck` | 0 | App and E2E TypeScript checks passed |
| `pnpm lint` | 0 | Zero warnings |
| `pnpm stylelint` | 0 | Passed |
| `pnpm build` | 0 | WeChat build passed; main package 801 KB |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified |
| `git diff --check` | 0 | No whitespace errors; expected LF-to-CRLF warnings only |
| Live WeChat Developer Tools compile/click-through | not run | Manual runtime confirmation remains pending |
## 修复正式上传包体超限（2026-08-19，实际结果）

- 通过微信开发者工具官方 CLI 复现了上传失败：`80051`，上传源包 `3358KB`，上限 `2MB`。
- 原因不是正式 API 或端口不可达，而是 `project.config.json` 的 `setting.ignoreUploadUnusedFiles=false` 让未被运行时引用的构建文件也进入上传源包；`pnpm analyze:budget` 统计的实际主包仍为约 `807KB`。
- 已将 `ignoreUploadUnusedFiles` 改为 `true`，并保留 `packOptions.include` 对登录页背景图的显式上传白名单，避免图片因未被脚本引用而被过滤。
- `project.private.config.json` 中的 `bigPackageSizeSupport=true` 仅用于预览/真机调试的 4MB 选项，不能替代正式上传的未使用文件过滤。
- 本次未直接发布新版本；未指定上传版本号和描述，避免产生新的线上版本。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| 微信开发者工具 CLI 上传复现（修复前） | 10 | 稳定复现 `source size 3358KB exceed max limit 2MB`。 |
| 新增包体配置契约测试 | 0 | 1 个测试通过；确认过滤未使用文件且保留登录页背景图。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 `807KB`。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 完税证明上传改用 TDesign 默认样式（2026-08-27，实际结果）

- 保留 TDesign `t-upload` 及 `source="messageFile"`、单文件限制、文件事件和数据同步逻辑。
- 删除业务组件上的 `field--upload` 自定义内边距、上传提示文字和显式 `grid-config`，由当前安装版本的 TDesign 默认主题、默认网格尺寸和默认文件卡片样式负责渲染。
- 未修改其它字段样式、上传数据结构或微信文件选择行为；`source="messageFile"` 仍会进入微信会话文件选择，这是 TDesign/微信小程序的既有行为。
- 当前验证属于静态构建和单元测试；未执行微信开发者工具真机视觉验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-tax-annex.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、247 个测试通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 838 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| 生成 WXML 核对 | 0 | `basic-info-step.wxml` 仅保留 TDesign `t-upload` 必要属性，未发现 `field--upload`、`tax-annex-upload__hint` 或 `grid-config`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 填报信息初始化与旧草稿兼容（2026-08-27，实际结果）

- 定位到上一版多文件完税证明解析对缺失 `tax_annex` 的旧草稿直接执行 `trim()`，导致 Wevu 组件运行期表达式异常；确认页的四组信息因此可能整块不渲染。
- `storedTaxAnnexFiles` 现在对缺失或非字符串值安全返回空数组；Store 初始化时以默认表单/服务端记录补齐旧本地草稿缺失的新字段，同时继续用认证企业信息覆盖身份字段。
- 未执行微信开发者工具真机数据恢复验收；静态检查不能证明当前设备本地草稿或服务端接口实际返回内容。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/land-demand-tax-annex.test.ts tests/unit/stores/land-demand.test.ts tests/unit/components/land-demand-review.test.ts tests/unit/components/land-demand-wizard.test.ts` | 0 | 4 个测试文件、65 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、254 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 844 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明多文件与响应式网格（2026-08-27，实际结果）

- 将完税证明从单文件恢复为不限总数；移除 `max=1` 和 `config.count=1`，TDesign `source="messageFile"` 继续使用图片/视频数组触发微信 `all` 文件选择，可选图片、Office、PDF 等文件。
- 上传成功事件现在保留全部文件，移除事件只删除对应索引；`tax_annex` 仍使用现有字符串字段，多文件引用以 JSON 数组序列化，历史单文件路径继续兼容读取。
- 使用 Wevu `useBoundingClientRect` 实测上传内容父容器宽度，按四列和显式 `16rpx` gutter 计算卡片宽高；不再固定 `160rpx`，也不依赖会造成裁切的固定 `25%` 与卡片尺寸组合。
- 未执行微信开发者工具真机文件选择和视觉截图验收；静态/构建结果不能替代设备端验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/land-demand-tax-annex.test.ts tests/unit/components/land-demand-wizard.test.ts tests/unit/components/land-demand-review.test.ts` | 0 | 3 个测试文件、48 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、251 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 844 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| 生成 WXML 核对 | 0 | `basic-info-step.wxml` 使用 `grid-config`、`gutter`、`source="messageFile"` 和事件绑定；未生成 `max` 或 `config.count` 限制。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明图片与字段标题左对齐（2026-08-27，实际结果）

- 在完税证明上传组件外增加 `field__upload-control` 布局容器，使用与字段标题相同的 `32rpx` 左间距。
- 未修改 TDesign `t-upload` 的图片尺寸、圆角、背景或组件内部样式。
- 未执行微信开发者工具真机视觉验收；已通过针对性测试、小程序构建和生成运行时校验。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-tax-annex.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 839 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明与最近年度税收字段左对齐（2026-08-27，实际结果）

- 修正 `tax-annex-field` 的父级 class，使其与 `tax-year-field` 一样使用 `field field--control`。
- 该 class 统一应用标题和错误提示的左侧 `32rpx` 内边距；未修改 TDesign 上传组件、尺寸、圆角或上传行为。
- 未执行微信开发者工具真机视觉验收；已通过源码测试和小程序构建校验。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-tax-annex.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 839 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 登录输入状态诊断与 change 兜底（2026-08-26，实际结果）

- 用户真机截图再次确认：原生输入框显示手机号和密码，但页面校验仍显示两项为空；这表示校验读取的响应式状态没有收到输入事件值，并不表示用户没有输入。
- 登录页原生输入增加 `change` 事件兜底，并增加不记录账号、密码内容的诊断日志：输入日志仅输出事件形状、字段名和长度；提交日志仅输出账号长度、密码长度及 `valid` 结果。
- 诊断逻辑放在 `src/platform/event-detail.ts`，页面不直接读取 `.detail`，保持生成运行时事件解包契约。
- 最终生成包已确认包含 `bindinput`、`bindchange` 和诊断日志；尚未在用户小米真机上重新编译并读取新日志，因此真机验收仍待执行。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/platform/event-detail.test.ts tests/unit/features/product-navigation.test.ts` | 0 | 2 个测试文件、10 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过，主包 836 KB。 |
| `pnpm verify:generated-runtime`（最终） | 0 | Generated runtime contract verified。 |
| `pnpm verify:generated-runtime`（诊断代码首次放在页面层） | 1 | 契约检测到生成页面直接出现 `.detail`；已将诊断逻辑移入事件适配层后重新通过。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 登录原生输入值与校验状态不同步修复（2026-08-26，实际结果）

- 真机截图显示输入框中已有账号和密码，但提交校验仍提示两项为空。
- 根因为原生微信 `input` 事件传入完整事件对象，值位于 `detail.value` 或 `target.value`；原取值函数只读取已解包对象的 `value`，导致响应式 `username`、`password` 仍为空，而原生输入控件继续显示用户已输入的内容。
- `readStringDetail` 现在兼容已解包值、`detail.value`、`target.value` 和 `currentTarget.value`，不改变密码掩码或安全键盘逻辑。
- 本轮没有执行微信开发者工具真机操作；重新编译当前工作区生成的 `dist` 后再验证截图中的登录行为。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/platform/event-detail.test.ts`（RED） | 1 | 新增原生事件结构断言按预期失败，确认旧逻辑无法读取 `detail.value`。 |
| `pnpm exec vitest run tests/unit/platform/event-detail.test.ts`（GREEN） | 0 | 1 个测试文件、5 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过，已重新生成 `dist`。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 登录页账号切换密码键盘兼容修复（2026-08-26，实际结果）

- 定位为登录页使用 TDesign `t-input` 包装微信原生 `<input>` 时，账号文本框切换到密码框会触发 iOS 微信输入框同层状态切换；`always-embed` 默认关闭，首次点击可能只完成焦点/输入层切换，键盘没有立即弹出。
- 为用户名和密码两个 `t-input` 都启用 `always-embed`，让两个输入框保持一致的原生同层行为；未修改登录请求、密码校验、微信手机号登录或服务端逻辑。
- 构建后的 `dist/pages/login/index.wxml` 已确认用户名和密码节点均生成 `always-embed`；未执行微信开发者工具实时点击或真机键盘验收，静态结果不替代设备验证。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（RED） | 1 | 新增的两个 `always-embed` 回归断言按预期失败。 |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（GREEN） | 0 | 1 个测试文件、4 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm typecheck:e2e` | 0 | E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建完成；主包 830 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成登录页 WXML 核对 | 0 | 两个 `t-input` 均包含 `always-embed`。 |

## 完税证明文件选择与预览元数据修复（2026-08-26，实际结果）

- 根因是选择文件后父表单同步触发了 `tax_annex` 监听器，监听器按临时路径重新构造文件项，丢失了原始文件名和扩展名；TDesign 因此无法显示 Excel/PDF/Word 对应图标。
- 已将完税证明文件解析提取到 `src/features/land-demand/tax-annex.ts`，兼容直接事件、嵌套事件以及 `url/path` 两种路径字段，并在同一路径回写时保留当前文件元数据。
- 上传卡片提示改为明确说明从微信聊天文件中选择；微信小程序文档选择本身不能打开手机文件管理器。当前仓库也没有独立文件上传接口，选择结果仍是本机临时文件路径，不能据此宣称服务端已永久保存文件。
- 未执行微信开发者工具真机文件选择和视觉截图验收；静态构建、生成产物和单元测试不能替代该运行时验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/land-demand-tax-annex.test.ts tests/unit/components/land-demand-wizard.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 830 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 验证码弹窗手机号脱敏（2026-08-26，实际结果）

- 验证码弹窗仅将手机号第 4–7 位替换为 `*`；例如 `18205744555` 显示为 `182****4555`。
- 完整手机号仍保留在验证挑战和提交调用中，仅改变界面文案，不影响短信验证或后端校验。
- 非 11 位字符串保持原样，避免对异常数据进行错误拼接。
- 未执行微信开发者工具真机视觉验收；需要重新构建并在当前导入的工作区中编译后确认弹窗截图。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/land-demand-phone.test.ts tests/unit/components/land-demand-review.test.ts` | 0 | 2 个测试文件、7 个测试通过。 |
| `pnpm test` | 0 | 44 个测试文件、240 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 830 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 主分支同步与合并（2026-08-26，实际结果）

- 已拉取 `origin/main` 至 `479414b`，当前手机号登录诊断分支从 `3339cfe` 合并主分支。
- 合并仅在本文件产生冲突；已保留手机号登录诊断记录与主分支后续验证记录。
- 本地 `project.config.json` 的测试 AppID 保持为未提交改动，未纳入合并提交。
- 未执行微信开发者工具、真机或远程 API 验收；以下结果仅代表本地合并后的静态、单元和构建检查。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `git fetch origin main` | 0 | 已更新 `origin/main`。 |
| `pnpm test` | 0 | 43 个测试文件、238 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `dotnet test forguncy-server-api/tests/ForguncyServerApi.Tests/ForguncyServerApi.Tests.csproj --no-restore` | 0 | Forguncy 后端 257 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 830 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows 换行转换提示。 |
| `pnpm typecheck` / `pnpm lint` / `pnpm stylelint` | 0 | 全部通过。 |
| `pnpm test` | 1 | 42 个文件、221 个测试通过；仍为既有 Windows CRLF/LF 源码字符串断言失败，与本次上传配置无关。 |

## 补齐正式上传优化开关（2026-08-19，实际结果）

- 修复前的未使用文件过滤已将上传源包从 `3358KB` 降至 `2067KB`，但仍超过 `2MB`；同时微信开发者工具报告 JS 压缩和组件按需注入未通过。
- 已将 `project.config.json` 的 `setting.minified` 设为 `true`，并在 `src/app.vue` 的应用级 JSON 中加入 `lazyCodeLoading: 'requiredComponents'`。
- 未调整页面路由、Repository、正式 API 地址或分包边界；登录页背景图的显式上传白名单保持不变。
- 本次只完成构建和静态门禁，未使用未指定的版本号/描述直接创建线上上传版本。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| 上传优化配置契约测试 | 0 | 1 个测试通过；确认 JS 压缩、组件按需注入和背景图白名单配置存在。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 `807KB`。 |
| 生成配置检查 | 0 | `minified=true`、`ignoreUploadUnusedFiles=true`、`dist/app.json.lazyCodeLoading=requiredComponents`，背景图存在。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `pnpm typecheck` / `pnpm lint` / `pnpm stylelint` | 0 | 全部通过。 |
| 正式上传成功验证 | 未执行 | 需先由用户确认上传版本号和描述；当前只完成上传前配置修复。 |

## Main worktree local verification record retained during merge (2026-08-10)

- 从 `origin/codex/land-demand-ui-fixes` 合入 `main`，生成合并提交 `359aa2e`；主分支原有的本地报告修改已保留，未覆盖。
- `pnpm test` 退出码 `0`：39 个测试文件、186 个测试全部通过。
- `pnpm typecheck`、`pnpm lint`、`pnpm stylelint` 均退出码 `0`；lint 无警告。
- `pnpm build` 退出码 `0`，微信小程序主包 785 KB；重新构建后 `pnpm verify:generated-runtime` 退出码 `0`。
- `pnpm analyze:budget` 和 `git diff --check` 通过；本次未进行微信开发者工具实时交互验证。

## 登录区县路由切换（2026-08-20，实际结果）

- 登录页新增所属区县单选按钮，默认鄞州区；12 个区县选项统一由
  `src/platform/api-config.ts` 管理。
- 登录成功返回的认证会话保存 `districtCode`。应用初始化的同一个 HTTP Client
  根据当前会话动态选择 `/hs/`、`/jb/`、`/bl/`、`/zh/`、`/yz/`、`/fh/`、`/xs/`、
  `/nh/`、`/gxq/`、`/yy/`、`/cx/` 或 `/qw/` 前缀；验证码和本地草稿仍保持 Mock/Storage。
- 生成产物静态检查确认登录页包含 `login-district`、`districtCode`，vendor 产物包含
  `http://183.134.232.143:8082/components/nx` 及区县前缀配置（域名切换前构建）。没有进行真实账号、短信、
  微信开发者工具点击或真实后端写入验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm prepare` | 0 | 生成 `.weapp-vite` 支持文件。 |
| 聚焦类型检查 `pnpm typecheck:app` | 0 | Vue 应用类型检查通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| 聚焦区县/认证测试 | 0 | 4 个文件、16 个测试通过。 |
| `pnpm exec vitest run --exclude tests/unit/components/land-demand-wizard.test.ts` | 0 | 42 个文件、193 个测试通过。 |
| `pnpm lint` | 0 | 零警告产品 lint 通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 812 KB。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `pnpm test` | 1 | 43 个文件中 42 个通过、222 个测试通过；唯一失败是未修改的 `src/pages/home/index.vue` 被 `tests/unit/components/land-demand-wizard.test.ts` 以 LF 字符串匹配，当前 Windows CRLF 内容未匹配。 |
| `pnpm verify:generated-runtime` | 1 | 现有 `dist/weapp-vendors/wevu-watch.js` 含 `getSystemInfoSync`，触发既有生成运行时断言；与本次区县路由代码无关。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 正式接口域名切换（2026-08-20，实际结果）

- 公共 API Origin 已从旧 IP 改为
  `https://zzqs.jxj.ningbo.gov.cn:10088/components/nx`，区县路由结构保持不变。
- 重启 `pnpm dev` 后初次编译成功，耗时 45196ms；`dist/common.js` 已静态包含新 HTTPS
  域名。开发监听进程保持运行，未进行真实账号或后端接口写入请求。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm test tests/unit/platform/http-client.test.ts` | 0 | 1 个文件、5 个测试通过，新鄞州区登录 URL 断言通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 零警告产品 lint 通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm dev` | 持续运行 | 初次编译成功，`dist/app.json`、登录页 WXML/JS 和 `dist/common.js` 已生成。 |
| `pnpm open` | 未完成 | 微信开发者工具打开阶段无新窗口输出，已停止该命令；不影响 `pnpm dev` 监听。 |

## 本地开发与体验/测试构建 API 分流（2026-08-24，实际结果）

- `src/platform/api-config.ts` 现在按 Vite 模式选择 API Origin：`development` 使用不拼接区县前缀的
  `http://localhost:17163`；其他构建模式（包括体验版、测试版构建）继续使用
  `https://zzqs.jxj.ningbo.gov.cn:10088/components/nx` 并拼接区县前缀。
- 区县选择、登录会话和 HTTP Repository 分层均未改变；只有本地路径不拼接区县前缀。
- `pnpm dev` 初次构建成功，最终 `dist` 静态检查只发现本地地址且未发现 `localhost:17163/{district}/`；
  `pnpm build` 成功，最终 `dist` 静态检查只发现正式域名，未发现本地地址。
- 没有进行微信开发者工具登录、真实账号登录或真实后端写入验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm test tests/unit/platform/http-client.test.ts` | 0 | 1 个文件、6 个测试通过。 |
| `pnpm dev` | 持续运行 | 初次构建成功；`dist/common.js` 包含 `http://localhost:17163`，不包含正式域名。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 812 KB；`dist` 包含正式域名，不包含 `http://localhost:17163`。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 零警告产品 lint 通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm exec vitest run --exclude tests/unit/components/land-demand-wizard.test.ts` | 0 | 42 个文件、194 个测试通过。 |
| `pnpm test` | 1 | 43 个文件中 42 个通过、223 个测试通过；唯一失败仍是既有 Windows CRLF/LF 源码字符串断言，与本次 API 环境分流无关。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 微信手机号自动登录（2026-08-25，实际结果）

- 登录页新增原生 `open-type="getPhoneNumber"` 按钮。小程序只提交微信回调中的一次性动态 `code`；服务端使用 Forguncy `config` 表中的 `WECHAT_MP_APP_ID`、`WECHAT_MP_APP_SECRET` 换取手机号，再精确匹配 `scale=1` 企业并签发既有 JWT 会话。密码登录仍保留为兜底路径，AppSecret 不进入小程序包。
- 已兼容原生微信事件的 `{ detail: { code, errMsg } }` 包装层；Wevu 组件已解包和原生按钮未解包两种事件形态都能读取动态码。
- 后端新增 `POST /customapi/enterpriseapi/wechatphonelogin`，无法获取微信配置时返回固定 `wechat_phone_unavailable`，动态码失效、手机号未匹配或企业账号关闭时返回 `invalid_credentials`；不记录动态码、手机号或 AppSecret。
- 当前按区县部署的 API 路由需要将该认证接口部署在当前默认区县或统一认证网关；若直接部署到某个区县实例，该实例只能匹配自己的数据库。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/auth.test.ts tests/unit/features/auth-http-repository.test.ts tests/unit/features/product-navigation.test.ts tests/unit/platform/event-detail.test.ts` | 0 | 4 个测试文件、15 个测试通过。 |
| `pnpm test` | 0 | 43 个测试文件、228 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 类型检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建完成，主包 818 KB。 |
| 生成登录页静态检查 | 0 | `dist/pages/login/index.wxml` 包含 `open-type="getPhoneNumber"`、`bindgetphonenumber` 和手机号登录按钮。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `dotnet restore .\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --verbosity minimal` | 0 | 后端测试及主项目依赖还原成功。 |
| `dotnet build .\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-restore` | 0 | Forguncy 后端及测试程序集 Release 编译通过，0 警告、0 错误。 |
| `dotnet test .\tests\ForguncyServerApi.Tests\ForguncyServerApi.Tests.csproj --configuration Release --no-build --no-restore --blame-hang-timeout 30s` | 0 | 后端 xUnit 256/256 通过。 |
| `pnpm verify:generated-runtime` | 1 | 既有 `dist/weapp-vendors/wevu-watch.js` 包含 `wx.getSystemInfoSync`，触发仓库脚本的禁止正则断言；不是本次手机号登录代码生成的调用。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows 工作区 LF→CRLF 转换提示。 |

本轮没有执行微信开发者工具、真实微信授权、真实 HTTP/短信或真机验收；构建和静态测试不能替代真实 `getPhoneNumber` 回调、微信 AppID 配置、合法域名和后端数据库匹配验证。

## 微信手机号回调诊断日志（2026-08-25，实际结果）

- 登录页在 `getPhoneNumber` 回调处增加了脱敏诊断日志：只输出回调形态、字段名、`code` 是否存在、`codeLength`、微信 `errMsg`、`errno` 和旧版加密数据标记，不输出动态码、手机号、token、AppSecret 或完整授权 payload。
- 如果回调包含 `code`，日志会继续标记后端请求开始、成功或失败，并只输出已脱敏的错误消息。
- 当前微信开发者工具自动化会话无法由 MCP 连接；进程侧的 `wxfilewatcher_x64.exe` 已确认监听当前工作区 `C:\Users\hp\.codex\worktrees\2525\weapp-vite-template`，但未取得真机回调证据。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm vitest run tests/unit/platform/event-detail.test.ts` | 0 | 1 个测试文件、5 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用类型检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过；诊断日志使用局部 `no-console` 豁免。 |
| `pnpm build` | 0 | 微信小程序构建完成，主包 819 KB。 |
| 生成产物静态检查 | 0 | `dist/pages/login/index.js` 已包含回调、提交、成功和失败诊断日志；vendor 已包含脱敏摘要函数。 |
| `weapp_devtools_connect` | 超时 | 当前环境未取得可用的微信开发者工具自动化会话，未冒充真机运行时通过。 |

重新编译当前 `dist` 并点击“微信手机号一键登录”后，应以真机控制台的 `[wechat-phone-login] getPhoneNumber callback` 日志作为下一步根因证据。
## 镇街中文展示与企业税收字段接入（2026-08-26，实际结果）

- 已修复镇街代码展示链路：服务端将 `m_preliminary_list.region` 关联
  `yj_regioninfo.id`，通过认证信息新增 `region_name` 返回中文；原始 `region`
  代码仍用于企业归属保护和服务端落库。
- 基本信息新增“最近年度税收（元）”数字输入和“完税证明”TDesign
  `t-upload` 消息文件选择组件，分别接入 `tax_year` 与 `tax_annex` 的默认值、草稿、
  HTTP 读写、服务端 JSON/SqlSugar 映射和确认页展示。
- 当前仓库没有文件二进制上传 API，`tax_annex` 按现有 `text` 字段边界保存 TDesign
  选择出的文件引用；如需把微信临时文件真正上传到服务器，还需要提供 multipart/文件上传接口及地址，未在本轮臆造接口。
- 未执行微信开发者工具实时编译、文件选择或真机点击验收；生成产物检查仅证明组件已编译并注册。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、227 个测试通过。 |
| `dotnet restore` | 0 | 服务端及测试项目依赖还原完成。 |
| `dotnet build --no-restore` | 0 | Forguncy 服务端和测试程序集构建通过，0 警告、0 错误。 |
| `dotnet test --no-build` | 0 | 服务端 246 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 819 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified；生成的基本信息组件已注册 `t-upload`。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明上传控件与必填校验修复（2026-08-26，实际结果）

- 定位到 TDesign MiniProgram 1.15.3 的 `t-upload` 在 `theme="list"` 且传入字符串 `add-content` 时只输出普通文字；改为 `theme="grid"`，使用默认上传卡片和图标，并保留单文件、消息文件选择能力。
- `tax_year` 与 `tax_annex` 在基本信息中显示必填标记；下一步和正式提交校验均要求填写税收金额、上传完税证明，暂存仍允许保存不完整草稿。
- 服务端 `LandDemandValidation` 同步要求正式提交请求包含 `tax_year` 和 `tax_annex`；上传组件当前保存选择出的文件引用，仓库仍没有 multipart 二进制上传接口。
- 未执行微信开发者工具实时编译、文件选择或真机点击验收；生成产物检查证明上传组件已按可见 `grid` 主题编译注册，但不替代运行时验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/land-demand-validation.test.ts tests/unit/features/land-demand-submit.test.ts tests/unit/components/land-demand-wizard.test.ts` | 0 | 3 个测试文件、53 个测试通过。 |
| `dotnet test forguncy-server-api/tests/ForguncyServerApi.Tests/ForguncyServerApi.Tests.csproj --no-restore --filter FullyQualifiedName~LandDemandValidationTests` | 0 | 15 个后端必填/格式测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、229 个测试通过。 |
| `dotnet build forguncy-server-api/ForguncyServerApi.sln --no-restore` | 0 | 服务端和测试程序集构建通过，0 警告、0 错误。 |
| `dotnet test forguncy-server-api/ForguncyServerApi.sln --no-build` | 0 | 服务端 246 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 819 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成基本信息组件核对 | 0 | `basic-info-step.json` 注册 `t-upload`；WXML 使用 `theme="grid"`、`grid-config` 和 `bindadd/bindremove`，未再使用字符串 `add-content`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 登录页与工作台视觉层级调整（2026-08-26，实际结果）

- 本轮只把用户附图作为视觉参考，不把图片中的标注当作仓库指令；未改变登录、鉴权、查询或填报业务逻辑。
- 登录页将“企业用地需求服务”提升为 hero 主品牌标题，并将“欢迎登录”和在线填报说明降为辅助层级；工作台将同一系统名作为主品牌标题，“企业服务工作台”作为场景副标题，修正原先的主次关系。
- 构建产物静态检查确认新的 `login__brand-name`、`home__brand-name` 和 `home__workspace-title` 已生成到对应 WXML/WXSS。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/smoke/visual-system.test.ts tests/unit/features/product-navigation.test.ts` | 0 | 2 个测试文件、8 个测试通过；新增品牌层级断言通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、225 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 813 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |
| `pnpm exec wv ide info` | 未完成 | 开发者工具探测约 40 秒无输出后中止；未执行并未声称截图、点击或真机视觉验收。 |

## 登录页文案与输入提示调整（2026-08-26，实际结果）

- 登录页第二行改为“企业用地需求填报服务”，英文同步为 `ENTERPRISE LAND DEMAND FILING SERVICE`。
- 删除 hero 区重复的“企业用地需求在线填报服务”副行；用户名输入上方改为“法人手机号/统一社会信用代码”，输入框内提示缩短为“请输入”，空值错误文案同步使用斜杠表达。
- 本轮未修改用户已有的 `project.config.json` 与 `project.private.config.json` 变更；未改变登录请求、鉴权或表单业务逻辑。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/smoke/visual-system.test.ts tests/unit/features/product-navigation.test.ts` | 0 | 2 个测试文件、8 个测试通过；新登录文案和输入提示断言通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、225 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 813 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成登录页 WXML 文案核对 | 0 | `dist/pages/login/index.wxml` 已包含新英文、中文品牌名、短提示，且不再包含重复副行。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |
| 微信开发者工具运行时截图/点击 | 未执行 | 本轮未取得新的 DevTools 运行时证据，未将静态产物当作视觉验收。 |

## 登录页标题与输入框文案最终调整（2026-08-26，实际结果）

- 用户名字段标题恢复为“用户名”。
- 输入框内部提示改为“法人手机号/统一社会信用代码”；登录逻辑、校验流程和其它页面未改变。
- 保留用户已有的 `project.config.json` 与 `project.private.config.json` 修改。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/smoke/visual-system.test.ts tests/unit/features/product-navigation.test.ts` | 0 | 2 个测试文件、8 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、225 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 813 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明上传卡片尺寸调整（2026-08-26，实际结果）

- 保持 TDesign `t-upload` 的 `grid` 主题，将完税证明上传卡片调整为 `160rpx × 160rpx` 正方形；保留单文件选择、必填校验和文件引用保存逻辑。
- 重新构建后的 `basic-info-step.wxml` 已包含 `theme="grid"`、`column: 4`、`width: 160`、`height: 160`；`basic-info-step.json` 仍注册 `t-upload`。
- 未执行微信开发者工具实时编译、文件选择或真机点击验收；静态生成产物检查不替代运行时视觉验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts` | 0 | 1 个测试文件、32 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 819 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成基本信息组件核对 | 0 | `basic-info-step.json` 注册 `t-upload`；WXML 使用正方形 `grid-config`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 可调剂园区底部弹出层调整（2026-08-26，实际结果）

- “可调剂园区”改为 TDesign `t-cell` 选择入口，园区选项放入 `placement="bottom"` 的 `t-popup` 中展示。
- 弹层使用临时多选值，点击“确定”后才回写表单；取消或点击遮罩会放弃本次选择；保留“宁波市”与其它区域互斥规则。
- 生成的 `land-info-step.json` 已注册 `t-popup`、`t-button` 和 `t-checkbox-group`；WXML 已确认底部弹层结构生成。
- 未执行微信开发者工具实时编译、弹层点击或真机视觉验收；静态构建检查不替代运行时验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-visibility.test.ts` | 0 | 2 个测试文件、36 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、229 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 登录页密码输入一次点击唤起键盘修复（2026-08-26，实际结果）

- 上一版仅给 TDesign `t-input` 增加 `always-embed` 后，用户真机仍需点击两次；本轮移除登录页账号和密码字段的 TDesign 输入组件包装，改用微信原生 `<input>` 节点，避免首次点击停留在自定义组件焦点同步阶段。
- 密码字段使用原生 `password` 属性并保留 `always-embed`；账号和密码均通过原生 `@input` 回写现有 Wevu Store/表单状态，未修改登录接口、密码校验、微信手机号登录或服务端逻辑。
- 构建后的登录页 WXML 已确认生成两个直接的原生输入节点，均包含 `bindinput="__weapp_vite_inline"`；密码节点包含 `password`。未执行本轮微信开发者工具实时点击或真机键盘验收，因此静态结果不能替代设备验证。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（RED） | 1 | 原生输入回归断言按预期失败。 |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts tests/unit/components/land-demand-wizard.test.ts`（GREEN） | 0 | 2 个测试文件、41 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm typecheck:e2e` | 0 | E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建完成；主包 830 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成登录页 WXML 核对 | 0 | 账号、密码均为原生 `<input>`；密码包含 `password`，未发现 `<t-input>`。 |
| 生成用地需求组件核对 | 0 | `land-info-step.json` 注册底部弹层依赖；WXML 使用 `placement="bottom"`、临时选项组和确认/取消按钮。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 可调剂园区弹层入口事件修复（2026-08-26，实际结果）

- 定位到 TDesign MiniProgram 1.15.3 的 `t-cell` 对外派发 `click` 事件，而入口监听了 `tap`；已将可调剂园区入口改为监听 `click`。
- 同步修正通用 `SinglePicker`、预计用地时间和国民经济行业的 `t-cell` 入口；TDesign `t-button` 对外仍派发 `tap`，弹层按钮保持原绑定。
- 重新构建后的 WXML 已确认可调剂园区入口生成 `bindclick`，弹层依旧使用 `placement="bottom"`。
- 未执行微信开发者工具实时点击或真机验收；静态事件绑定检查不替代运行时验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-visibility.test.ts` | 0 | 2 个测试文件、37 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、230 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成事件绑定核对 | 0 | `land-info-step.wxml` 的 `t-cell` 入口使用 `bindclick`；TDesign 按钮使用 `bindtap`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 可调剂园区单行展示与多选确认修复（2026-08-26，实际结果）

- 已选园区摘要改为普通正文色；内容超出单行宽度时使用省略号，不再换行。
- “选择可调剂园区”弹层标题固定单行显示，空间不足时使用省略号。
- 弹层确认改为提交完整多选快照；保留“宁波市”与其它区域互斥规则，修复多选只保存第一项的问题。
- 重新构建后的 `land-info-step.wxss` 已包含摘要和弹层标题的 `text-overflow: ellipsis`、`white-space: nowrap`；WXML 已保留底部弹层和 `bindclick` 入口。
- 未执行微信开发者工具实时编译、弹层点击或真机视觉验收；静态构建检查不替代运行时验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-visibility.test.ts` | 0 | 2 个测试文件、40 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm test` | 0 | 43 个测试文件、233 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 824 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成样式与结构核对 | 0 | `land-info-step.wxss` 已生成普通正文色、单行省略样式；`land-info-step.wxml` 使用底部弹层、`bindclick` 入口及完整选项组。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 可调剂园区运行时报错与颜色修复（2026-08-26，实际结果）

- 已将已选园区值改为与 TDesign 其它选择器右侧值一致的 `$color-text-placeholder` 灰色，不再使用深色或蓝色。
- 已移除页面对新增共享导出的运行时依赖，完整多选快照在页面内直接处理；生成页面不再调用 `require_common.normalizeDeployParkSnapshot`，避免公共产物不同步导致 `is not a function`。
- 重新构建后的页面仍保留多选快照提交、宁波市互斥规则及单行省略样式。
- 未执行微信开发者工具实时重新编译或真机操作；使用当前工作区重新构建后的 `dist` 时，应从包含 `project.config.json` 的工作区重新编译。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm test` | 0 | 43 个测试文件、233 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成产物错误调用核对 | 0 | `dist` 中不存在 `normalizeDeployParkSnapshot`；页面使用内置完整快照处理逻辑，园区值颜色生成为 `#9aa6ba`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明字段对齐修复（2026-08-26，实际结果）

- 定位为基本信息 Wevu Vue SFC 的布局问题：普通输入字段的内容基线由 `32rpx` 左右内边距提供，完税证明上传块此前直接贴近卡片内容边缘。
- 仅为完税证明字段补齐 `32rpx` 左右内边距，使标题、TDesign 正方形上传卡片和提示文字与其它字段对齐；错误提示清除重复的内边距，避免校验信息二次缩进。
- 未修改 `t-upload` 组件、文件上传逻辑、字段值、必填校验或其它页面样式。
- 未执行微信开发者工具实时编译、文件选择或真机视觉验收；生成产物检查不替代运行时视觉验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm test -- tests/unit/components/land-demand-wizard.test.ts` | 0 | 1 个测试文件、36 个测试通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成 WXSS 核对 | 0 | `basic-info-step.wxss` 已生成上传字段左右 `32rpx` 内边距，并将错误提示左右内边距置为 `0`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 用地需求累计改动交付前检查（2026-08-26，实际结果）

- 当前提交包含本轮累计的企业用地需求前后端、界面、测试和验证记录改动。
- `project.private.config.json` 与仅有换行差异的 `project.config.json` 未纳入提交；主工作区原有的 `skills-lock.json` 修改也未触碰。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm test` | 0 | 43 个测试文件、234 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `dotnet test ... --filter "FullyQualifiedName~AuthApiSurfaceTests|FullyQualifiedName~SqlSugarPersistenceTests"` | 0 | 后端相关测试 51 项全部通过。 |

## 可调剂园区颜色、长度与弹层布局修复（2026-08-26，实际结果）

- 已对照“是否接受跨区域调剂”字段的实现，将可调剂园区改为同样使用 TDesign `t-cell` 的 `note` 属性；颜色继续由 TDesign 的 `--td-text-color-placeholder` 统一提供，不再在园区文字上单独指定颜色。
- `t-cell` 右侧备注外层增加单行溢出处理，多个园区过长时在末尾显示省略号，不再挤压或覆盖左侧标题。
- 弹层顶部仅保留 TDesign `t-button` 的“取消”和“确定”；“选择可调剂园区”与多选提示归入下方同一内容区域。
- 选项仍使用 TDesign `t-checkbox-group`，弹层仍使用 TDesign `t-popup`，未引入其它组件库。
- 未执行微信开发者工具实时重新编译或真机视觉验收；使用当前工作区重新构建后的 `dist` 时，应从包含 `project.config.json` 的工作区重新编译。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-visibility.test.ts` | 0 | 2 个测试文件、40 个测试通过。 |
| `pnpm test` | 0 | 43 个测试文件、233 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成 WXML/WXSS 核对 | 0 | `land-info-step.wxml` 使用 TDesign `t-cell` `note`、`t-popup`、`t-button`、`t-checkbox-group`；WXSS 包含单行省略样式；未发现 `normalizeDeployParkSnapshot` 引用。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 项目建设内容占位符调整（2026-08-26，实际结果）

- 仅将“项目建设内容”输入框的占位符改为“项目拟新增**、**等设备，采用***的生产工艺，形成年产**件（套、台）的**（主要产品）的生产能力。”。
- 未修改该组件的样式、布局、输入逻辑或数据结构。
- 重新构建后的 `project-info-step.wxml` 已生成新占位符。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts` | 0 | 1 个测试文件、36 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| 生成 WXML 文案核对 | 0 | `dist/features/land-demand/components/project-info-step.wxml` 已包含新占位符。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 所在镇街代码改为中文名称（2026-08-26，实际结果）

- 保留企业归属校验使用的原始 `region` 代码，后端在获取企业信息时显式按 `m_preliminary_list.region` 查询 `yj_regioninfo.id`，并将对应的 `name` 返回为 `region_name`。
- 前端基本信息仍只读展示认证资料：优先显示 `regionName`，仅在接口没有名称时才回退显示原始代码。你截图中的代码说明当前运行时没有拿到中文 `region_name`，所以还需要部署最新后端并重新登录/重新编译验证。
- 未执行微信开发者工具实时重新编译、网络接口抓包或真机视觉验收；本次静态检查不能替代运行时验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `dotnet test forguncy-server-api/tests/ForguncyServerApi.Tests/ForguncyServerApi.Tests.csproj --no-restore --filter "FullyQualifiedName~AuthApiSurfaceTests\|FullyQualifiedName~SqlSugarPersistenceTests"` | 0 | 后端相关测试 51 项全部通过，无编译警告。 |
| `pnpm test -- tests/unit/components/land-demand-wizard.test.ts tests/unit/features/auth-http-repository.test.ts` | 0 | 2 个测试文件、38 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 823 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 小米 Android 密码安全键盘首次焦点修复（2026-08-26，实际结果）

- 用户反馈确认：用户名一次点击正常，密码字段进入微信安全键盘时仍需两次点击；因此上一版 `always-embed` 并未覆盖 Xiaomi Android 的密码焦点交接场景。
- 为密码原生 `input` 增加点击后的 300ms 延迟 `focus` 重试，保留 `password` 安全键盘和原有密码值，不改为明文输入；同时增加不打印密码内容的 `tap`、`focus`、`blur`、`keyboardheightchange` 诊断日志。
- 生成 WXML 已确认密码节点绑定 `focus`、`bindtap`、`bindfocus`、`bindblur` 和 `bindkeyboardheightchange`。本轮尚未在用户的小米真机上确认日志和键盘结果，静态检查不能替代真机验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（RED） | 1 | 延迟 focus 和诊断事件回归断言按预期失败。 |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（GREEN） | 0 | 1 个测试文件、4 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm typecheck:e2e` | 0 | E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建完成；主包 833 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成登录页 WXML 核对 | 0 | 密码节点包含 `focus`、`bindtap`、`bindfocus`、`bindblur` 和 `bindkeyboardheightchange`。 |

## 小米密码输入焦点闪动与占位文字统一（2026-08-26，实际结果）

- 根据真机日志确认第一次点击顺序为 `focus(false) -> blur(false)`，随后延迟逻辑再次触发 `focus(true)`；双重焦点切换就是“请输入密码”闪动两次的直接原因。
- 密码 `focus` 事件现在立即同步 `passwordFocus=true` 并取消延迟计时器；仅在首次没有获得焦点时保留 300ms 重试，避免正常路径再次 blur/focus。
- 账号和密码原生输入均增加 `placeholder-class`，并统一占位文字的 `32rpx`、`400`、`48rpx` 样式；密码安全键盘和密码掩码保持不变。
- 本轮重新构建后的 WXML/WXSS 已核对；尚未在小米真机上确认最终视觉效果，仍需重新编译后验证。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（RED） | 1 | 焦点同步和占位样式回归断言按预期失败。 |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts`（GREEN） | 0 | 1 个测试文件、4 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm typecheck:e2e` | 0 | E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建完成；主包 834 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成登录页 WXML/WXSS 核对 | 0 | 两个输入使用 `login__input-placeholder`；密码节点保留 `focus="{{passwordFocus}}"`。 |

## 小米密码首次点击光标丢失回退修复（2026-08-26，实际结果）

- 用户继续反馈第一次点击后没有光标；结合上一轮日志，立即在 `focus` 回调中写入 `passwordFocus=true` 会在安全键盘切换阶段再次触发输入节点状态更新，造成焦点暂时丢失。
- 已撤销该立即写回和计时器取消动作，恢复“先保留原生第一次点击，再由 300ms 延迟 focus 作为 Android 兜底”的路径；占位文字统一样式仍保留。
- 尚未在小米真机上确认本轮最终光标结果；需要用新构建重新编译后观察是否恢复一次点击出现光标。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/product-navigation.test.ts` | 0 | 1 个测试文件、4 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、243 个测试通过。 |
| `pnpm typecheck:app` | 0 | Vue 应用 TypeScript 检查通过。 |
| `pnpm typecheck:e2e` | 0 | E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建完成；主包 834 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |

## 意向园区和可调剂园区按中文名称持久化（2026-08-27，实际结果）

- 园区字典的领域值已改为中文名称，`expect_park` 和逗号分隔的 `deploy_park` 写入 Payload、Mock 持久化和 HTTP Repository 时均使用中文名称。
- 前端读取历史区划代码时会转换为中文；服务端 `LandDemandWriteRequest.Normalize()` 也会在新增/修改落库前转换，避免旧客户端把代码重新写入 `landusedemand_info`。
- `宁波市` 与具体区县互斥规则保留；Wevu Vue SFC 的事件、组件和 Web 运行时边界未改变，仅同步了园区选项值和回显归一化，因此没有新增运行时交互风险。
- 未执行真实数据库迁移、Forguncy 发布或微信开发者工具真机验收；已有历史行会兼容读取，并在下一次保存/修改时按中文写回。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/features/business-dictionaries.test.ts tests/unit/features/land-demand-defaults.test.ts tests/unit/features/land-demand-payload.test.ts tests/unit/features/land-demand-http-repository.test.ts tests/unit/features/land-demand-repository.test.ts tests/unit/features/land-demand-visibility.test.ts tests/unit/features/land-demand-validation.test.ts tests/unit/components/land-demand-review.test.ts tests/unit/components/land-demand-wizard.test.ts tests/unit/e2e/mini-program-driver.test.ts` | 0 | 10 个测试文件、112 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、247 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 839 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| `dotnet test forguncy-server-api/tests/ForguncyServerApi.Tests/ForguncyServerApi.Tests.csproj --no-restore --filter "FullyQualifiedName~LandDemandValidationTests"` | 0 | 服务端园区规范化相关测试 16 项通过。 |
| `dotnet test forguncy-server-api/tests/ForguncyServerApi.Tests/ForguncyServerApi.Tests.csproj --no-restore` | 0 | Forguncy 服务端测试 258 项通过。 |
| 生成产物核对 | 0 | `dist/weapp-vendors/wevu-watch.js` 已包含中文园区值、旧代码映射和 `normalizeParkValue/normalizeParkList`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明上传对齐 TDesign 官方 messageFile 示例（2026-08-27，实际结果）

- 已对照 TDesign 官方 `upload/_example/messageFile` 示例，将完税证明的 `t-upload` 改为同一组 `gridConfig`、`config.count`、`source`、`success` 和 `remove` 用法；不再使用业务侧自绘上传样式、`preview` 或 `add` 组合。
- 当前组件未增加任何 `<style>`、自定义上传尺寸、提示文字或文件卡片样式；卡片外观由项目安装的 `tdesign-miniprogram@1.15.3` 组件资源负责渲染。
- 业务层仍保留完税证明必填校验、表单字段同步和已保存文件回显；`source="messageFile"` 的微信会话文件选择行为保持不变。
- 未执行微信开发者工具真机视觉验收；本轮结果证明源码、生成产物和静态测试已通过，不能替代设备端点击验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-tax-annex.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm test` | 0 | 45 个测试文件、247 个测试通过。 |
| `pnpm typecheck` | 0 | 应用与 E2E TypeScript 检查通过。 |
| `pnpm lint` | 0 | 产品 ESLint 零警告通过。 |
| `pnpm stylelint` | 0 | 样式检查通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 839 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| `pnpm analyze:budget` | 0 | 包体预算检查通过。 |
| 生成 WXML 核对 | 0 | `basic-info-step.wxml` 已生成 TDesign 官方示例所需的 `files`、`grid-config`、`config`、`source="messageFile"`、`bindsuccess` 和 `bindremove`；未发现 `field--upload` 或上传提示自定义样式。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明限制为单文件（2026-08-27，实际结果）

- 保留 TDesign 官方上传卡片和 `messageFile` 选择行为，增加组件原生 `max=1`；`config.count=1` 继续限制单次微信文件选择数量，避免重复添加多个文件。
- 未增加尺寸、圆角、背景或文件卡片的自定义样式；`gridConfig` 保留 `width=160`、`height=160`，并将 `column` 设为 `0`，让 TDesign 使用 auto-size 分支，不再生成 `style="width:25%;"`。
- 未执行微信开发者工具真机视觉验收；静态生成产物已确认 `max="{{1}}"`，不能替代设备端验收。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-tax-annex.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 839 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| 生成 WXML 核对 | 0 | `basic-info-step.wxml` 已生成 `max="{{1}}"`、`grid-config`、`config`、`source="messageFile"`、`bindsuccess` 和 `bindremove`；业务页面未生成 `style="width:25%;"`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |

## 完税证明网格避免父容器压缩卡片（2026-08-27，实际结果）

- 定位到 TDesign `column: 0` 的实际行为：它会切换为横向滚动容器，并不是自动换行方案。
- 完税证明已限制为单文件，因此将 `gridConfig.column` 调整为 `1`；上传卡片继续保持 `160rpx × 160rpx`，不再被四列 `25%` 网格压缩或裁切。
- 未修改 TDesign 上传卡片的尺寸、圆角、背景或组件内部样式；多文件场景若需要按容器自动换列，TDesign 官方 Upload 没有自动计算列数的配置，需要另行设计响应式列数。
- 未执行微信开发者工具真机视觉验收；以下为源码、构建和生成运行时检查结果。

| 命令 / 检查 | 退出码 | 实际结果 |
| --- | ---: | --- |
| `pnpm exec vitest run tests/unit/components/land-demand-wizard.test.ts tests/unit/features/land-demand-tax-annex.test.ts` | 0 | 2 个测试文件、39 个测试通过。 |
| `pnpm build` | 0 | 微信小程序构建通过；主包 839 KB。 |
| `pnpm verify:generated-runtime` | 0 | Generated runtime contract verified。 |
| 生成 WXML/JS 核对 | 0 | `basic-info-step.js` 已生成 `column: 1`；页面仍使用 TDesign `t-upload`、`max=1` 和 `grid-config`。 |
| `git diff --check` | 0 | 无空白错误；仅有 Windows LF→CRLF 转换提示。 |
