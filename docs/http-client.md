# 用地需求 HTTP Client 与 Repository

应用运行时在 `src/app.vue` 配置真实 HTTP Repository。登录前，认证 Repository 会把
法人手机号或统一社会信用代码作为 `keyword`，并行请求 12 个区县各自的
`POST /customapi/enterpriseapi/getenterprise`；每个区县接口只查询自己连接的
`m_preliminary_list`，返回 `scale=1` 企业的接口就是命中的区县。HTTP Client 随后把该区县对应的前缀应用到登录、企业信息、刷新登录状态
和全部用地需求请求；区县代码和会话一起保存，冷启动恢复会继续使用原区县。本地
`pnpm dev` 使用 `http://localhost:17163/`（本地不拼接区县前缀）；体验版和测试版构建使用
原来的 `http://183.134.232.143:8082/components/nx/{district}/`。验证码暂时仍由本地 Mock Repository
处理，步骤草稿也继续使用微信小程序 Storage；这两项是本地客户端能力，不调用正式短信或接口。
本地步骤草稿是明确的例外，由 LandDemand Store 直接调用 Repository，不经过 Service 或 Query。
单元测试仍可注入 Mock Repository。

微信手机号一键登录由用户点击 `open-type="getPhoneNumber"` 按钮触发。小程序只把
`event.detail.code` 发送给后端，后端再向微信换取并校验手机号；AppID/AppSecret 不进入小程序包。
由于当前部署按区县使用 API 前缀，手机号登录接口必须部署在当前默认区县或统一认证网关，并由后端
完成手机号到 `scale=1` 企业的匹配；不能在客户端自行读取、拼接或伪造手机号。

## 接口边界

- `AuthRepository.login(input)`：先调用企业查询接口确定区县和统一社会信用代码，再调用登录接口，最后用 access token 调用 `getinfo` 组装企业会话。
- `AuthRepository.wechatPhoneLogin(input)`：提交微信手机号动态 `code` 到后端手机号登录接口，后端完成微信换取、企业匹配和 token 签发；成功后同样调用 `getinfo` 组装企业会话。
- `AuthRepository.findEnterprise(input)`：并行查询所有区县的企业查询接口，仅接受后端返回的
  `scale=1` 企业，并把命中的区县写入当前路由上下文。
- `AuthRepository.refresh(session)`：使用 refresh token 调用刷新接口，再重新读取企业信息。
- `AuthRepository.getInfo(token)`：读取当前 access token 对应的企业基础信息；后端同时返回 `region_name`，用于把
  `m_preliminary_list.region` 的镇街代码转换为中文展示，原始 `region` 仍保留给身份归属校验。
- `LandDemandRepository.get/save/update`：调用用地需求查询、新增和修改接口；查询接口返回 `404 land_demand_not_found` 时映射为空记录。
- `getDraft/setDraft/removeDraft`：管理只在本机使用的步骤草稿。
- `sendCode/verifyCode`：暂时模拟六位验证码、5 分钟有效期、60 秒重发间隔与最多 5 次错误尝试，不调用短信接口。

页面和步骤组件不得直接实例化 Repository。已持久化记录遵循 `页面 → Query/Mutation → Service → Repository`；仅本地编辑草稿遵循 `页面 → Store → Repository`，以便步骤切换时同步保存且不污染 Query 的持久化记录所有权。测试可注入内存 Storage 和确定性时钟/验证码。

## HTTP 路由

| Method | Path | Adapter |
| --- | --- | --- |
| POST | `/customapi/enterpriseapi/getenterprise` | Enterprise lookup by phone/credit code |
| POST | `/customapi/enterpriseapi/login` | Auth login |
| POST | `/customapi/enterpriseapi/wechatphonelogin` | WeChat phone login by dynamic code |
| POST | `/customapi/enterpriseapi/refresh` | Auth refresh |
| GET | `/customapi/enterpriseapi/getinfo` | Auth getInfo |
| POST | `/customapi/enterpriseapi/sendcode` | Local Mock for now |
| POST | `/customapi/enterpriseapi/verifycode` | Local Mock for now |
| GET | `/customapi/landdemandapi/getlanddemand` | Land-demand get |
| POST | `/customapi/landdemandapi/addlanddemand` | Land-demand save |
| POST | `/customapi/landdemandapi/updatelanddemand` | Land-demand update |

The HTTP client uses `wpi.request`, sends JSON bodies, and adds
`Authorization: Bearer <access_token>` to protected routes. It maps the server's
`error`/`status` codes to sanitized domain errors and does not log credentials,
phone numbers, tokens, or complete form payloads.

## Storage 键

- `land-demand.auth`：版本化认证会话；明确退出登录后删除。
- `mock:land-demand:{creditcode}`：Mock 持久化用地需求记录。
- `draft:land-demand:{creditcode}`：本地步骤、表单和保存时间。
- `mock:verification:{phone}`：短期验证码挑战与尝试次数。

这些键仅是当前 Mock 协议，不应作为生产接口契约。退出登录会删除认证会话键、清除私有 Query 缓存和所有本机用地需求草稿；登录成功后如果当前信用代码已有本地草稿，会用本次 `getlanddemand` 返回的表单覆盖草稿内容并保留步骤元数据。企业记录仍按信用代码保留，以便重新登录重新查询并回显服务端已保存的数据。`mock:land-demand:{creditcode}` 代表 Mock Repository 的服务端记录，真实 HTTP 运行时不会读取它，也不会因退出登录删除服务端记录。

## Payload 与业务状态

写入时 `landusedemand=2` 表示暂存，`landusedemand=1` 表示正式提交。读取服务端旧记录时兼容 `landusedemand=0`，它表示未提交；小程序会保留这条记录并在首次保存或提交时使用修改接口写入 `2` 或 `1`。暂存允许缺少尚未填写的必填字段，也允许条件字段暂时为空；正式提交时才校验这些必填和条件字段，其中 `tax_year` 和 `tax_annex` 也属于必填字段。新增 Payload 包含企业基础信息；修改 Payload 使用信用代码并保留页面不展示的旧字段。`expect_park` 和 `deploy_park` 按中文园区名称保存到数据库；`deploy_park` 在表单内为数组，接口层按逗号序列化。前端和服务端都会把历史区划代码规范化为中文，避免旧客户端或旧记录继续写入代码值；`deploy_landtype` 是单个名称。`expect_time` 在前端统一使用 `YYYY-MM`，接口层按现有 CustomApi 的字符串契约保存为 Forguncy/Excel OLE Automation 日期序列的当月 1 日；例如数据库值 `45992` 对应 `2025-12-01`，读取后展示为 `2025-12`。服务端校验同时兼容前端发送的 `YYYY-MM` 和 Excel/OLE 日期序列。

信用代码及企业名称、区县、乡镇来自当前认证企业，本地草稿不能替换。`decimal(20,6)` 字段最多 14 位整数，`decimal(10,2)` 字段最多 8 位整数；当前 UI 最多允许 2 位小数。可选数值空字符串表示未填写，不能在适配层擅自转换为 `0`。

## 当前真实后端适配

真实适配器位于 `src/features/auth/http-repository.ts` 和
`src/features/land-demand/http-repository.ts`，并在应用初始化处配置，不改页面、Store、校验或 Query/Mutation 规则。适配器负责：

1. 将 access/refresh token 和 `getinfo` 响应映射到认证领域模型；后端从 `landusedemand_info.phone` 返回已保存的法人手机号，没有填报记录时返回空字符串，刷新时保留已有的可编辑联系人字段。
2. 将表单中的字符串数值转换为 JSON number，将接口响应数值转换回表单字符串；空数值不会被转换为 `0`。
3. 只向用地需求写接口发送后端允许的 25 个业务字段，新增 `tax_year`（数字）和 `tax_annex`（完税证明文件引用），移除 `businessname`、`creditcode`、`county`、`region`、`updateuser`、`newproject` 等客户端/服务端字段。`tax_annex` 仍是字符串：单文件历史值保持原路径，多文件值使用 JSON 文件引用数组序列化；当前接口仍不上传文件二进制。
4. 由后端生成 `updatetime/updateuser`；每次新增、暂存、修改或提交都会更新 `updatetime`，并以 Excel/OLE Automation 日期序列字符串保存到 `landusedemand_info.updatetime`；适配器读取后转换为前端可展示的日期时间。服务端验证码接入前，验证码挑战和校验留在本地 Mock。
5. 写接口成功后重新读取 `getlanddemand` 的正式记录，不依赖部署版本可能返回的空 body 或成功标记；同时保持 Query 键、私有缓存清理和新增后切换修改语义。

当前基地址由 `src/platform/api-config.ts` 按 Vite 模式统一维护：`development` 使用
`http://localhost:17163` 且不拼接区县前缀，其他构建模式使用原来的 IP 并拼接区县前缀。区县路由由同一配置导出，页面和 Repository
只使用相对路由，不要在业务层拼接区县地址。正式环境还需要在微信开发者工具/小程序后台
配置可用的 request 合法域名，并确认网络策略允许当前接口地址。
## Storage 失败语义

Storage 键不存在时读取为空；真正的读取异常以及写入、删除失败都必须向调用方抛出。
因此记录保存失败不会被 Mutation 报告为成功，页面也不会执行
`markPersisted` 或删除仍可恢复的本地草稿。
