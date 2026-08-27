import { describe, expect, it } from 'vitest'

import { getDirections, INDUSTRY_TRACK_DIRECTIONS } from '@/features/land-demand/dictionaries/industry-tracks'
import { LAND_TYPE_OPTIONS } from '@/features/land-demand/dictionaries/land-types'
import {
  EXPECT_PARK_OPTIONS,
  normalizeParkList,
  normalizeParkValue,
  PARK_OPTIONS,
} from '@/features/land-demand/dictionaries/parks'

describe('regional and land dictionaries', () => {
  it('keeps Ningbo mutually exclusive metadata and land type single values', () => {
    expect(PARK_OPTIONS).toEqual([
      { value: '宁波市', label: '宁波市' },
      { value: '海曙区', label: '海曙区' },
      { value: '江北区', label: '江北区' },
      { value: '北仑区', label: '北仑区' },
      { value: '镇海区', label: '镇海区' },
      { value: '鄞州区', label: '鄞州区' },
      { value: '奉化区', label: '奉化区' },
      { value: '象山县', label: '象山县' },
      { value: '宁海县', label: '宁海县' },
      { value: '高新区', label: '高新区' },
      { value: '余姚市', label: '余姚市' },
      { value: '慈溪市', label: '慈溪市' },
      { value: '前湾新区', label: '前湾新区' },
    ])
    expect(EXPECT_PARK_OPTIONS).toBe(PARK_OPTIONS)
    expect(LAND_TYPE_OPTIONS).toEqual(['小微园', '租售型闲置空间', '租售型标准厂房', '以上皆可'])
  })

  it('normalizes legacy park codes before persistence and display', () => {
    expect(normalizeParkValue('330203')).toBe('海曙区')
    expect(normalizeParkList('330205, 330282')).toEqual(['江北区', '慈溪市'])
  })
})

describe('industry track directions', () => {
  it('returns configured directions and an empty readonly array for unknown tracks', () => {
    expect(INDUSTRY_TRACK_DIRECTIONS).toEqual({
      化工新材料: ['高端合成树脂（高端聚烯烃、工程塑料及特种工程塑料）', '高性能纤维及复合材料', '特种橡胶和弹性体', '功能化学品（电子化学品）', '其他'],
      高端金属材料: ['先进钢铁材料（高端特殊钢）', '铜合金材料', '铝镁合金材料', '钛合金材料', '其他高端金属材料（超高纯金属、高品质高温合金）', '其他'],
      磁性材料: ['稀土金属', '稀土永磁材料（钕铁硼磁体、钐钴磁体、铈磁体）', '软磁材料', '其他'],
      新能源及智能汽车: ['新能源汽车', '汽车零部件（新一代动力电池、智能底盘、核心动力系统）', '自动驾驶大模型', '其他'],
      关键基础件: ['精密模具', '精密轴承', '伺服电机', '高端气动件', '其他'],
      工业母机: ['智能数控机床', '高端等材装备', '增材制造装备', '高端功能部件（精密丝杠、高端导轨、数控系统）', '其他'],
      安全应急装备: ['应急救援装备（面对极端复杂场景需求的新型装备）', '应急防护装备（个体防护装备）', '应急监测预警装备（应急通信保障装备）', '其他'],
      智能家电: ['智能厨房家电（智能集成厨具、高端食材存储电器、净水电器）', '智能清洁家电（全屋清洁、织物清洁、宠物清洁家电）', '智能环境家电（空气净化设备、温湿调节设备）', '智能个护小家电（健康美容、人体护理家电）', '其他'],
      现代纺织与服装: ['时尚服装服饰（职业装、高端商务定制服饰、高性能功能运动装）', '高性能高附加值纤维和面料（生物基及废旧循环低碳纤维、多场景安全防护功能复合面料、高支高密轻奢贴身基底面料）', '高端家纺品（数字化织造高端棉制家纺套件、绿色温控填充类功能寝具、再生纤维复合功能家纺产品）', '其他'],
      时尚文创: ['智能办公系统集成（智能办公设备、AI文具）', '休闲运动装备（时尚露营装备、智能健身器材、高端垂钓用具）', '文创及潮玩（桌游、盲盒、手办）', '历史经典（青瓷、木雕、竹根雕）', '其他'],
      半导体与集成电路: ['先进半导体材料（关键电子材料、宽禁带半导体、石墨材料）', '高端制造与先进封测（集成电路先进制造、集成电路先进封装、微机电系统）', '集成电路专用装备（制造装备与封测装备）', '其他'],
      新型光电显示: ['新型光电显示材料（光学膜材料、发光材料）', '新型光电显示器件（光电传感、光芯片、光互连器件）', '新型光电显示终端（AR/VR终端、车载显示）', '其他'],
      智能传感与仪器仪表: ['高精密智能传感器（力传感器、MEMS传感器、视觉传感器）', '高精密仪器仪表', '其他'],
      新型储能: ['新型电化学储能系统（钠离子电池）', '其他'],
      下一代风光电: ['新型光伏（叠层光伏产品）', '新型风电（深远海风电机组）', '其他'],
      人工智能与高端软件: ['通用人工智能（算力服务（芯片）、数据服务（数据语料、数据安全工具）、算法模型（垂类模型、智能体、世界模型、开源模型、开发工具）、智能终端）', '基础软件和工业软件（研发设计与仿真软件（几何内核、求解器、云化计算机辅助设计、计算机辅助工程）、生产制造与运营管理软件（智能软件）、工业基础软件（操作系统））', '其他'],
      智能机器人: ['整机研发及制造（工业机器人、特种机器人、服务机器人、人形机器人）', '关键核心零部件（执行器和控制器、智能传感器和新型材料、机器肢和灵巧手）', '具身大模型（大脑与小脑）', '其他'],
      生物医药: ['创新药（新型抗体药物、类器官、细胞和基因治疗、核药）', '高端医疗器械（新一代医学影像诊断装备、监护与生命支持、微创手术器材、人工心脏瓣膜）', '医药外包服务', '其他'],
      航空航天: ['航空装备（中小型航空发动机、大飞机发动机零部件）', '航天装备（火箭发动机、临近空间装备、先进地面终端）', '其他'],
      高技术船舶与海工装备: ['高技术船舶（液化天然气船、极地运输船舶、高端油化船）', '高端海工装备（通信海缆）', '其他'],
      低空装备: ['无人机（行业级无人机）', 'eVTOL（电动垂直起降航空器）', '其他'],
      其他: ['其他'],
    })
    expect(getDirections('化工新材料')).toBe(INDUSTRY_TRACK_DIRECTIONS.化工新材料)
    expect(getDirections('未知赛道')).toEqual([])
  })
})
