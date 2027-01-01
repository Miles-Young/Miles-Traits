# 特性统计文档（Miles' Traits + 原版参照）

> 目标版本：**RimWorld 1.7**（本模组 `About.xml` 当前仅声明 `1.7`）  
> 文档用途：特性查阅/对照统计（非玩法设计变更）  
> 最后整理：2026-12-30（基于当前仓库内容；S 档新增「英雄气概」「血战」「丰饶之手」，EX 档新增雪牛娘联动「牛寻思之力」，医师道途含「道途晋阶」机制，档位 defName 分类见 `docs/TraitTiers.md`）

## 1. 统计口径与说明

- **本模组特性**：已按当前仓库 `1.7/Defs/TraitDefs/*.xml`（及关联 Thought/Hediff/Ability Def、中文描述）逐条核对整理（当前共 28 个）。
- **档位命名**：TraitDef `defName` 已按 `Miles_<档位代码>_<特性名>` 分类（D/C/B/A/S/EX/Path/Anomaly），规则与对照见 `docs/TraitTiers.md`；关联的 Thought/Hediff/Ability Def 与 Keyed 键名不变。
- **原版特性（C 方案）**：
  - 提供“与本模组直接相关的原版特性”准确对照（含本模组设计文档中已参照 1.7.5041 的信息）。
  - 提供“原版 Core 常见特性”总表用于查阅覆盖；**该总表未在本工作区按 RimWorld 1.7 Core Defs 逐条核对**，条目/数值/文本可能随版本或 DLC/模组环境存在差异，使用前请以 1.7 Core Defs 为准。
- 本工作区不包含 RimWorld 1.7 Core Defs 源文件，因此本文档不声称原版全表已完成 1.7 逐条实证。
- “代码英文”指 Def/代码中使用的英文标识（如 `defName`、英文 label）。

## 2. 本模组特性总表（已核对）

| 中文名 | 档位 | 代码英文（defName / 英文 label） | 稀有度 commonality | 主要效果（摘要） | 冲突/关系 |
|---|---|---|---:|---|---|
| 普通 (D) | 包扎熟手 | `Miles_D_SkilledBandager` / skilled bandager | 2.0 | 治疗速度 +25%（`MedicalTendSpeed +0.25`）；治疗质量 +6%（`MedicalTendQuality +0.06`） | 无 |
| 普通 (D) | 速建者 | `Miles_D_QuickBuilder` / quick builder | 2.0 | 建造速度 +25%（`ConstructionSpeed +0.25`）；建造成功率 +6%（`ConstructSuccessChance +0.06`） | 无 |
| 普通 (D) | 耐寒体质 | `Miles_D_ColdTolerant` / cold tolerant | 2.0 | 最低舒适温度 -10°C（`ComfyTemperatureMin -10`） | 无 |
| 普通 (D) | 耐热体质 | `Miles_D_HeatTolerant` / heat tolerant | 2.0 | 最高舒适温度 +10°C（`ComfyTemperatureMax +10`） | 无 |
| 普通 (D) | 播种熟手 | `Miles_D_SkilledSower` / skilled sower | 2.0 | 种植工作速度 +25%（`PlantWorkSpeed +0.25`）；植物收获效率 +6%（`PlantHarvestYield +0.06`） | 无 |
| 普通 (D) | 灶台熟手 | `Miles_D_StoveHand` / stove hand | 2.0 | 烹饪速度 +25%（`CookSpeed +0.25`）；屠宰速度 +13%（`ButcheryFleshSpeed +0.13`）；普通工作速度 -5%（`GeneralLaborSpeed -0.05`） | 无（与烹饪熟手/屠宰熟手/游刃知节并存可叠加） |
| 普通 (D) | 烹饪熟手 | `Miles_D_SkilledCook` / skilled cook | 2.0 | 烹饪速度 +25%（`CookSpeed +0.25`）；食物有毒率 -6%（`FoodPoisonChance -0.06`） | 无（与灶台熟手叠加） |
| 普通 (D) | 屠宰熟手 | `Miles_D_SkilledButcher` / skilled butcher | 2.0 | 屠宰速度 +25%（`ButcheryFleshSpeed +0.25`，仅生物屠宰）；屠宰效率 +6%（`ButcheryFleshEfficiency +0.06`） | 无（与灶台熟手、游刃知节叠加） |
| 优良 (C) | 早起鸟 | `Miles_C_EarlyBird` / early bird | 1.3 | 白天（11h-18h）清醒心情 +12；夜间（23h-6h）清醒心情 -8；复用原版 NightOwl 时间窗判定 | 与原版 `NightOwl` 互斥（对位） |
| 优良 (C) | 求生意志 | `Miles_C_WillToSurvive` / will to survive | 1.0 | 疼痛休克阈值 +8%（`PainShockThreshold +0.08`）；爬行速度 +0.3 格/秒（`CrawlSpeed +0.3`）；优良档绿色标签 `#6BCB77` | 无 |
| 卓越 (B) | 裹身主义 | `Miles_B_CoveringDoctrine` / covering doctrine | 0.7 | 穿戴遮蔽衣物时心情 +5；裸露时额外心情 -8（与原版裸露心情叠加） | 与原版 `Nudist` 互斥（对位） |
| 卓越 (B) | 领袖气质 | `Miles_B_NaturalLeader` / natural leader | 0.4 | 社交效果 +10%；谈判能力 +10%；精神崩溃阈值 -10%（更不易精神崩溃）；同地图其他殖民者心情 +6；同地图其他殖民者对其好感 +25；领袖死亡后同地图其他殖民者心情 -12（6天）；倒地/精神崩溃时光环失效；多名领袖不叠加 | 无（实现含 Thought/Harmony） |
| 史诗 (A) | 游刃知节 | `Miles_A_BetweenTheJoints` / between the joints | 0.2 | 屠宰速度 +60%（`ButcheryFleshSpeed +0.6`）；屠宰效率 +10%（`ButcheryFleshEfficiency +0.1`，仅生物屠宰）；近战伤害系数 +21%（`MeleeDamageFactor +0.21`，全部近战攻击）；史诗档紫色标签 `#B388FF` | 无（与屠宰熟手、灶台熟手、血战叠加） |
| 史诗 (A) | 连珠 | `Miles_A_ChainShot` / chain shot | 0.2 | 射击精度 +6（`ShootingAccuracyPawn +6`，同原版冷枪手加值写法）；被动【连珠】：每次开火动作判定 1 次，13% 概率无视瞄准时间立刻再次开火（可连续触发；仅持枪小人远程武器 verb）；史诗档紫色标签 `#B388FF` | 无（玩家确认不设互斥） |
| 传奇 (S) | 兰心蕙性 | `Miles_S_OrchidHeart` / orchid heart | 0.05 | 烹饪速度 +68%（`CookSpeed +0.68`）；全局工作速度 +35%（`WorkSpeedGlobal +0.35`）；社交效果 +35%（`SocialImpact +0.35`）；被动「解语」：完成闲聊或深谈后 13% 概率使对方获得「解语」1 天（心情 +10、精神崩溃阈值 -5%，重复触发刷新回满 1 天）；传奇档橙色标签 `#FFA030` | 无（允许与其他特性叠加） |
| 传奇 (S) | 无影灯下 | `Miles_S_ShadowlessLamp` / under the shadowless lamp | 0.05 | 治疗速度 +50%（`MedicalTendSpeed +0.5`）；手术速度 +25%（`MedicalOperationSpeed +0.25`）；传奇档橙色标签 `#FFA030` | 无（允许与奇迹医师、医师叠加） |
| 传奇 (S) | 英雄气概 | `Miles_S_HeroicMettle` / heroic mettle | 0.05 | 意识 +30%（被动 Hediff `Miles_HeroicMettleConsciousness` 的 `capMods` offset +0.3，常驻显示在健康面板「病症 - 全身」并列出「意识 +30%」）；疼痛休克阈值 +15%（`PainShockThreshold +0.15`）；崩溃临界值 -15%（`MentalBreakThreshold -0.15`）；传奇档橙色标签 `#FFA030` | 无 `conflictingTraits`（允许与原版软弱等叠加） |
| 传奇 (S) | 血战 | `Miles_S_BloodFight` / blood fight | 0.05 | 近战伤害系数 +71%（`MeleeDamageFactor +0.71` statOffsets，基础 1→1.71）；近战命中率 +30 评级点（`MeleeHitChance +30` statOffsets，曲线前，如格斗 10 命中 80%→96%）；疼痛休克阈值 +27%（`PainShockThreshold +0.27` statOffsets，原生 99% 上限封顶，基础 80%→99%）；近战闪避 -25 评级点（`MeleeDodgeChance -25` statOffsets，曲线前，格斗 25 级以下闪避归零）；移动速度 -0.25（`MoveSpeed -0.25` statOffsets，基础 3.0→2.75）；被动「浴血」：每有一处未愈合外伤（含包扎中伤口，不含永久伤疤/断肢缺失/疾病等，不设上限）近战伤害系数 +5%（`StatPart` 加算 0.05/处，如 4 处伤系数 171%→191%）；传奇档橙色标签 `#FFA030` | 无 `conflictingTraits`（玩家确认不设互斥） |
| 传奇 (S) | 丰饶之手 | `Miles_S_BountifulHand` / bountiful hand | 0.05 | 植物收获效率 +28%（`PlantHarvestYield +0.28` statOffsets，150% 封顶；原生亦乘入药物作物效率与木材产量）；种植工作速度 +21%（`PlantWorkSpeed +0.21` statOffsets）；移动速度 +0.3（`MoveSpeed +0.3` statOffsets）；被动「丰饶」：收获工作（Harvest / HarvestDesignated）**与砍伐工作**（CutPlant / CutPlantDesignated）成功产出时 13% 概率额外产出当前收获数量 50% 的同款物品（小数四舍五入，1 份→1 份）并显示「丰饶 +{数量}」飘字（特性压制时失效，割草等无产出作业天然不触发，不重复计任务/统计）；传奇档橙色标签 `#FFA030` | 无 `conflictingTraits`（玩家确认不设互斥） |
| 传奇 (S) | 战祸心魔 | `Miles_S_WarCalamityDemon` / war calamity demon | 0.05 | 承伤系数 x69%（`IncomingDamageFactor x0.69`，承受伤害 -31%）；疼痛休克阈值 +15%（`PainShockThreshold +0.15`）；心情 -4（`Miles_WarCalamityDemonMood`，常驻 Thought）；被动「战祸」：亲手击杀敌对目标（人类/动物/机械体，`HostileTo`）获得 1 层“战祸”（Hediff `Miles_WarCalamity`，上限 5 层，触发飘字“战祸”；睡觉/休息时清除）；每层近战冷却时间 -5%（`MeleeCooldownFactor -0.05`/层）、远程冷却时间 -5%（`RangedCooldownFactor -0.05`/层）、崩溃临界值 +5%（`MentalBreakThreshold +0.05`/层）；传奇档橙色标签 `#FFA030` | 无 `conflictingTraits` |
| 超凡 (EX) | 奇迹医师 | `Miles_EX_MiracleDoctor` / miracle doctor | 0.01 | 治疗速度 +72%（`MedicalTendSpeed +0.72`）；治疗质量 +16%（`MedicalTendQuality +0.16`）；手术成功率 +13%（`MedicalSurgerySuccessChance +0.13`）；社交效果 +21%（`SocialImpact +0.21`）；每个治疗完的伤口有 21% 独立概率直接痊愈（仅非永久外伤） | 无（概率效果由 C# 实现） |
| 超凡 (EX) | 编织血肉 | `Miles_EX_WovenFlesh` / woven flesh | 0.01 | 手术成功率 +31%（`MedicalSurgerySuccessChance +0.31`）；治疗质量 +18%（`MedicalTendQuality +0.18`）；愈合速度 +17%（`InjuryHealingFactor +0.17`）；免疫速度 +10%（`ImmunityGainSpeed +0.10`）；主动技能 `Miles_LimbRegeneration`（肢体再生，冷却 15 天）；施法者获 `Miles_Overexertion` 5 天，被再生者获 `Miles_NewlyGrownTissue` 10 天 | 无（主动技能） |
| 超凡 (EX) | 死境阻截 | `Miles_EX_DeathrealmIntercept` / deathrealm interceptor | 0.01 | 手术成功率 +36%（`MedicalSurgerySuccessChance +0.36`）；手术速度 -17%（`MedicalOperationSpeed -0.17`）；治疗质量 +30%（`MedicalTendQuality +0.30`）；治疗速度 -17%（`MedicalTendSpeed -0.17`）；精神崩溃阈值 +15%（`MentalBreakThreshold +0.15`，更易崩溃）；主动技能 `Miles_BioResurrection`（生体复生，3 天内死亡人类尸体，冷却 40 天）；施法者获 `Miles_Overexertion` 5 天，被复活者获 `Miles_ResurrectionWeakness` 10 天 | 无（主动技能） |
| 超凡 (EX) | 倾泻 | `Miles_EX_Torrent` / torrent | 0.01 | 射击精度 -6（`ShootingAccuracyPawn -6`）；被动【倾泻】：每次开火动作判定 1 次，36% 概率无视瞄准时间立刻再次开火（可连续触发；仅持枪小人远程武器 verb）；超凡档金色标签 `#FFD700` | 无 `conflictingTraits` |
| 超凡 (EX) | 牛寻思之力 | `Miles_EX_MugirlRuminance` / mugirl ruminance | 0 | 被动「牛寻思」：同一张地图上每有 1 名同样拥有本特性的殖民者（不含自身），心灵敏感度 +100%（`PsychicSensitivity +1.0`/同伴）、冥想效力 +50%（`MeditationFocusGain +0.5`/同伴），由可见被动 Hediff `Miles_CattleThought`（severity = 同伴人数，statOffsets 按 severity 缩放）实时结算，常驻显示在健康面板「病症 - 全身」；**雪牛娘天生携带联动基因「雪牛大寻思」（`Miles_MugirlGreatRuminance`，Biotech）即自带本特性**；不参与随机抽取；仅在雪牛娘模组（`HAR.MugirlRace`）启用时存在 | 无 `conflictingTraits`；需 Royalty/Biotech（`MeditationFocusGain` StatDef 依赖，缺少则特性不加载）；雪牛娘专属，手动/事件给予 |
| 道途 (Path) | 医师（阶级9，label 为「医师」） | `Miles_Path_Physician` / physician | 0 | 治疗速度 +42%（`MedicalTendSpeed +0.42`）；治疗质量 +21%（`MedicalTendQuality +0.21`）；授予「道途晋阶」按钮（`Miles_PathUpgrade`，无消耗/冷却，确认后晋阶至 8）；不参与随机抽取 | 无 `conflictingTraits`（晋阶自动移除同链旧阶；与奇迹医师、无影灯下叠加） |
| 道途 (Path) | 医师（阶级8，label 为「医师」） | `Miles_Path_Physician8` / physician | 0 | 治疗速度 +53%（`MedicalTendSpeed +0.53`）；治疗质量 +26%（`MedicalTendQuality +0.26`）；手术速度 +25%（`MedicalOperationSpeed +0.25`）；手术质量/成功率 +13%（`MedicalSurgerySuccessChance +0.13`）；授予「道途晋阶」按钮（确认后晋阶至 7）；不参与随机抽取 | 无 `conflictingTraits`（晋阶自动移除同链旧阶；与其他医疗特性叠加） |
| 道途 (Path) | 医师（阶级7，label 为「医师」） | `Miles_Path_Physician7` / physician | 0 | 治疗速度 +60%（`MedicalTendSpeed +0.6`）；治疗质量 +30%（`MedicalTendQuality +0.3`）；手术速度 +42%（`MedicalOperationSpeed +0.42`）；手术质量/成功率 +21%（`MedicalSurgerySuccessChance +0.21`）；授予「道途晋阶」按钮（链顶禁用并提示已臻至巅峰）；不参与随机抽取 | 无 `conflictingTraits`（晋阶自动移除同链旧阶；与其他医疗特性叠加） |
| 异象 (Anomaly) | 厄兆胃口 | `Miles_Anomaly_HarbingerAppetite` / harbinger appetite | 0 | 进食速度 -50%（`EatingSpeed -0.50`）；社交效果 -50%（`SocialImpact 0.5`）；饥饿速率 +100%（`hungerRateFactor 2.0`）；血液循环 +37% / 消化能力 +27%（隐藏 Hediff `Miles_HarbingerFeralBody` 的 `capMods`）；免疫食用尸体/人肉/腐烂尸体与观察尸体、屠宰人类、穿戴死者衣物/人皮衣物相关负面心情（原生 `disallowedThoughtsFromIngestion` + `disallowedThoughts`，尸体含人畜）；直接食用尸体（人畜皆可）后获得/刷新“厄兆饱足”（1天）：心情 +6，伤口愈合速度 x11.0（`InjuryHealingFactor x11.0`，C# Harmony `Thing.Ingested`）；不参与随机抽取 | 无（触发由 C# 实现；无 Anomaly 硬依赖） |
| 异象 (Anomaly) | 迷雾之主 | `Miles_Anomaly_MistLord` / mist lord | 0 | 移动速度 +0.5（`MoveSpeed 0.5`）；社交影响力 -25%（`SocialImpact 0.75`）；免疫灰帷（`GrayPall`）与死灵尘（`DeadlifeDust`）造成的负面心情（原生 `disallowedThoughts`）；主动技能“唤起迷雾”（`Miles_SummonMist`，冷却 5 天）：自身周围释放半径 5 格死灵尘，可唤醒尸体；**名称颜色动画**（`TraitLabelColorExtension`，pulse：红金 `#C55A2B` 亮度呼吸、周期 3 秒、幅度 35%，暂停即静止；作用于所有显示特性名的界面）；不参与随机抽取 | 需异象 DLC（`MayRequire="Ludeon.RimWorld.Anomaly"`，无异象时该特性不出现） |

## 3. 本模组特性明细

### 3.1 裹身主义（`Miles_B_CoveringDoctrine` / covering doctrine）
- **定位**：原版裸体主义（`Nudist`）的对位特性（情绪向）。
- **效果**：
  - 穿戴遮蔽衣物时：心情 +5（`Miles_CoveringDoctrine_Clothed`）。
  - 裸露时：额外心情 -8（`Miles_CoveringDoctrine_Naked`），与原版裸露心情叠加。
- **机制备注**：复用原版 `ThoughtWorker_NudistNude` 判定裸体状态；通过 `invert` 区分穿衣/裸露；与 `Nudist` 双向互斥（TraitDef 冲突 + Patch 补丁）。

### 3.2 早起鸟（`Miles_C_EarlyBird` / early bird）
- **定位**：原版夜猫子（`NightOwl`）的对位作息特性（情绪向）。
- **效果**：
  - 白天（11h-18h）清醒：心情 +12（`Miles_EarlyBird_Day`）。
  - 夜间（23h-6h）清醒：心情 -8（`Miles_EarlyBird_Night`）。
- **机制备注**：复用原版 `ThoughtWorker_IsDayForNightOwl` / `ThoughtWorker_IsNightForNightOwl` 时间窗；与 `NightOwl` 双向互斥；不提供 NightOwl 的黑暗心情免疫。

### 3.3 耐寒体质（`Miles_D_ColdTolerant` / cold tolerant）
- **定位**：温度舒适度特性。
- **效果**：最低舒适温度 -10°C（`ComfyTemperatureMin` offset -10）。
- **机制备注**：纯 XML `statOffsets`；安全温度下限按原版联动规则同步变化。

### 3.4 耐热体质（`Miles_D_HeatTolerant` / heat tolerant）
- **定位**：温度舒适度特性。
- **效果**：最高舒适温度 +10°C（`ComfyTemperatureMax` offset +10）。
- **机制备注**：纯 XML `statOffsets`；安全温度上限按原版联动规则同步变化。

### 3.5 领袖气质（`Miles_B_NaturalLeader` / natural leader）
- **定位**：光环/社交特性。
- **效果**：
  - 常驻：社交效果 +10%（`SocialImpact` +0.10）。
  - 常驻：谈判能力 +10%（`NegotiationAbility` +0.10）。
  - 常驻：精神崩溃阈值 -10%（`MentalBreakThreshold` -0.10，更不易精神崩溃）。
  - 同地图其他殖民者心情 +6（`Miles_NaturalLeader_Mood`）。
  - 同地图其他殖民者对领袖好感 +25（`Miles_NaturalLeader_Opinion`）。
  - 领袖身故：同地图其他殖民者心情 -12，持续 6 天（`Miles_NaturalLeader_DeathMourning`，stackLimit 5，sameOtherPawn 1；`Psychopath`/`Bloodlust` 免疫）。
  - 倒地或精神崩溃时光环失效；多名领袖不叠加。
- **机制备注**：常驻加成为 TraitDef `statOffsets`；光环/哀悼含自定义 ThoughtWorker 与 Harmony 死亡思绪挂钩。

### 3.6 奇迹医师（`Miles_EX_MiracleDoctor` / miracle doctor）
- **定位**：医疗特性（被动）。
- **效果**：
  - 治疗速度 +72%（`MedicalTendSpeed +0.72`）。
  - 治疗质量 +16%（`MedicalTendQuality +0.16`）。
  - 手术成功率 +13%（`MedicalSurgerySuccessChance +0.13`）。
  - 社交效果 +21%（`SocialImpact +0.21`）。
  - 每个治疗完的伤口有 21% 独立概率直接痊愈（仅非永久外伤）。
- **机制备注**：基础数值为 XML `statOffsets`；“直接痊愈”概率由 C# Harmony 逻辑实现。

### 3.7 编织血肉（`Miles_EX_WovenFlesh` / woven flesh）
- **定位**：医疗医术/主动能力特性，兼带略强的自身体质。
- **效果**：
  - 手术成功率 +31%（`MedicalSurgerySuccessChance +0.31`）。
  - 治疗质量 +18%（`MedicalTendQuality +0.18`）。
  - 愈合速度 +17%（`InjuryHealingFactor +0.17`）。
  - 免疫速度 +10%（`ImmunityGainSpeed +0.10`）。
  - 主动技能：`Miles_LimbRegeneration`（肢体再生，中文 label：肢体再生）。
    - 目标：仍有肢体/器官缺失的人类（不可自我指定；不可动物/机械体等，按 AbilityDef 目标参数）。
    - 效果：随机再生一个缺失部位。
    - 冷却：15 天（900000 ticks）。
    - 施法者：获得 `Miles_Overexertion`（超凡透支）5 天。
    - 被再生者：获得 `Miles_NewlyGrownTissue`（新生组织）10 天。
- **关联状态**：
  - `Miles_Overexertion`（超凡透支）：持续 5 天；意识 -10%；全局工作速度 x90%。
  - `Miles_NewlyGrownTissue`（新生组织）：持续 10 天；疼痛休克阈值 -10%；移动速度 x75%。

### 3.8 死境阻截（`Miles_EX_DeathrealmIntercept` / deathrealm interceptor）
- **定位**：医疗/复活主动能力特性（高收益高代价，精神更脆弱）。
- **效果**：
  - 手术成功率 +36%（`MedicalSurgerySuccessChance +0.36`）。
  - 手术速度 -17%（`MedicalOperationSpeed -0.17`）。
  - 治疗质量 +30%（`MedicalTendQuality +0.30`）。
  - 治疗速度 -17%（`MedicalTendSpeed -0.17`）。
  - 精神崩溃阈值 +15%（`MentalBreakThreshold +0.15`，更易精神崩溃）。
  - 主动技能：`Miles_BioResurrection`（生体复生，中文 label：生体复生）。
    - 目标：3 天内死亡的人类尸体（108000 ticks）。
    - 效果：复活目标。
    - 冷却：40 天（2400000 ticks）。
    - 施法者：获得 `Miles_Overexertion`（超凡透支）5 天。
    - 被复活者：获得 `Miles_ResurrectionWeakness`（复生虚弱）10 天。
- **关联状态**：
  - `Miles_Overexertion`（超凡透支）：持续 5 天；意识 -10%；全局工作速度 x90%。
  - `Miles_ResurrectionWeakness`（复生虚弱）：持续 10 天；意识 -20%；移动速度 x80%；精神崩溃阈值 +20%。

### 3.9 速建者（`Miles_D_QuickBuilder` / quick builder）
- **定位**：建造向正面特性（纯数值增益）。
- **效果**：
  - 建造速度 +25%（`ConstructionSpeed +0.25`）。
  - 建造成功率 +6%（`ConstructSuccessChance +0.06`）。
- **机制备注**：纯 XML `statOffsets`，无额外机制。

### 3.10 包扎熟手（`Miles_D_SkilledBandager` / skilled bandager）
- **定位**：医疗向正面特性（纯数值增益）。
- **效果**：
  - 治疗速度 +25%（`MedicalTendSpeed +0.25`）。
  - 治疗质量 +6%（`MedicalTendQuality +0.06`）。
- **机制备注**：纯 XML `statOffsets`，无额外机制。

### 3.11 播种熟手（`Miles_D_SkilledSower` / skilled sower）
- **定位**：种植向正面特性（纯数值增益）。
- **效果**：
  - 种植工作速度 +25%（`PlantWorkSpeed +0.25`）。
  - 植物收获效率 +6%（`PlantHarvestYield +0.06`）。
- **机制备注**：纯 XML `statOffsets`，无额外机制；PlantWorkSpeed 的 1.7 实际作用范围（是否含收获等）需游戏内实测确认。

### 3.12 厄兆胃口（`Miles_Anomaly_HarbingerAppetite` / harbinger appetite）
- **定位**：异象风味特性（参考原版 Harbinger Tree 命名风格；无 Anomaly DLC 硬依赖；`commonality=0`，不参与随机抽取）。
- **效果**：
  - 常驻：进食速度 -50%（`EatingSpeed -0.50`）。
   - 常驻：社交效果 -50%（`SocialImpact` statFactor `0.5`）。
   - 常驻：饥饿速率 +100%（`TraitDegreeData.hungerRateFactor` = `2.0`；`TraitSet.HungerRateFactor` 从 1.0 起对各特性的该值**相乘**，故 2.0 即 ×2）。
   - 常驻：血液循环 +37%、消化能力 +27%（`PawnCapacityDef` `BloodPumping` / `Metabolism`，label 分别为 "blood pumping" / "digestion"）。PawnCapacity 无法由 `TraitDef` 直接改写，改由隐藏 Hediff `Miles_HarbingerFeralBody`（「非人体魄」）的 `stages.capMods` 提供，并通过 `PassiveTraitHediffExtension` 随特性自动挂载/移除。
  - 常驻免疫（负面心情）：食用尸体/人肉/腐烂尸体（`AteCorpse`、`AteHumanlikeMeatDirect`、`AteHumanlikeMeatAsIngredient`、`AteRawHumanlikeMeat`、`AteRottenFood`）以及观察尸体、屠宰人类、穿戴死者衣物/人皮衣物（`ObservedLayingCorpse`、`ObservedLayingRottingCorpse`、`ButcheredHumanlikeCorpse`、`KnowButcheredHumanlikeCorpse`、`ButcheredHumanlikeCorpseOpinion`、`DeadMansApparel`、`HumanLeatherApparelSad`）。
  - 尸体范围：人畜共用 `Verse.Corpse`，上述免疫对人与动物尸体一律生效；生吃屠宰后的动物肉/生鱼仍按原版给 `AteRawFood`（-7），不在免疫范围内。
  - 触发：仅直接食用尸体（Corpse）后，获得/刷新“厄兆饱足”（1天，60000 ticks，可刷新）；人畜尸体均触发。
  - 厄兆饱足：心情 +6（Thought `Miles_HarbingerSatietyMood`，`ThoughtWorker_Hediff`）；伤口愈合速度 x11.0（Hediff `Miles_HarbingerSatiety`，`InjuryHealingFactor` factor 11.0）。
- **描述结构**：特殊机制小标题为 **【非人品味】**（红金 `#C55A2B`，与本模组其他档位的 `【…】` 小标题同规则）；「非人品味」即上面的免疫 + 厄兆饱足，**行为未改**，只是定名。
- **机制备注**：常驻数值与免疫通过 XML/Patch 实现；尸体摄入触发通过 C# Harmony Postfix（`Thing.Ingested(Pawn ingester, float nutritionWanted)`，RimWorld 1.7 的进食主入口，调用方 `RimWorld.Toils_Ingest.FinalizeIngest`；`__instance is Corpse` 时判定为直接食用尸体）。未纳入正面食人思绪或未列出的其他思绪。

### 3.13 灶台熟手（`Miles_D_StoveHand` / stove hand）
- **定位**：烹饪/屠宰向正面特性（纯数值增益，附带普通工作速度代价）。
- **效果**：
  - 烹饪速度 +25%（`CookSpeed +0.25`）。
  - 屠宰速度 +13%（`ButcheryFleshSpeed +0.13`）。
  - 普通工作速度 -5%（`GeneralLaborSpeed -0.05`）。
- **机制备注**：纯 XML `statOffsets`，无额外机制；不包含制药速度（`DrugCookingSpeed`）与屠宰效率（`ButcheryFleshEfficiency`）。

### 3.14 迷雾之主（`Miles_Anomaly_MistLord` / mist lord）
- **定位**：异象风味特性（行动敏捷但社交影响力更低；对异象迷雾免疫；可主动唤起死灵迷雾；`commonality=0`，不参与随机抽取）。
- **效果**：
  - 常驻：移动速度 +0.5（`MoveSpeed 0.5`；原版 `SpeedOffset` 特性最高 0.4）。
  - 常驻：社交影响力 -25%（`SocialImpact 0.75`）。
  - 免疫负面心情：灰帷 `GrayPall`（-3 / 暴露 -6）与死灵尘 `DeadlifeDust`（-4/-8/-12），通过特性自带的原生 `disallowedThoughts`（由 `ThoughtUtility.CanGetThought` → `TraitSet.IsThoughtDisallowed` 统一拦截）。
  - 主动技能「唤起迷雾」`Miles_SummonMist`（冷却 5 天 = 300000 ticks）：自身周围释放半径 5 格死灵尘，被笼罩的尸体可能被唤醒为游荡者。
  - 名称颜色动画：`TraitLabelColorExtension`（`mode=pulse`）——以标签自带红金 `#C55A2B` 为基准，在「向黑变暗」与「向白变亮」之间呼吸，幅度 ±35%，周期 3 秒；时间源为游戏 tick（**暂停即静止**）；作用于角色卡、社会卡、成长时刻、属性说明、tooltip 等**所有**显示特性名的界面。
- **机制备注**：常驻数值与免疫用 XML 实现；技能用自定义 C# 组件（`Source/CompAbilityEffect_MilesSummonMist.cs`）：`GasUtility.AddGas(center, map, GasType.DeadlifeDust, radius)` 精确铺满半径 5 格（每格 2 点），`GasUtility.AddDeadifeGas` 保留原版「标记尸体以便唤醒为游荡者」的行为。特性与能力均以 `MayRequire="Ludeon.RimWorld.Anomaly"` 限定，无异象 DLC 时不会出现。

### 3.15 被异象触碰的怪奇盟友（`Miles_MistTouchedScholar` / `Miles_HarbingTouchedStranger`）
- **定位**：不是新特性，而是**异象 DLC「怪奇盟友加入」事件的两个变体**——让加入的小人携带本模组的异象档特性。
- **效果**：
  - 「异象学者」`Miles_MistTouchedScholar` → 携带「迷雾之主」（`Miles_Anomaly_MistLord`）；外观沿用原版「黑暗学者」的头部与长袍。
  - 「饥渴的陌生人」`Miles_HarbingTouchedStranger` → 携带「厄兆胃口」（`Miles_Anomaly_HarbingerAppetite`）；外观沿用原版「粗糙的陌生人」的皮革体型与随身物品。
  - 两个变体互斥，一个小人只带其中一个特性；形态池 8 个原版 + 2 个本模组，权重相同 → 各约 **1/10**。
  - 两者均以 `MayRequire="Ludeon.RimWorld.Anomaly"` 限定，无异象 DLC 时不存在。
- **机制备注**：纯 XML（`1.7/Defs/CreepJoinerDefs/Miles_CreepJoinerDefs.xml`），无 C#、无需重编 DLL。两个形态继承原版抽象根 `BaseCreepJoinerKind`（Verse 的 XML 继承只接受抽象父节点，继承具体 def 会导致整个 def 加载失败），并用 `PawnKindDef.forcedTraits` 直接授予特性（原版「黑暗学者」即用此法给 `Psychopath`），不依赖怪奇盟友生成时的收益/代价抽取逻辑。详见 `docs/Anomaly_异象/TraitDesign_Miles_AnomalyTouched.md`。

### 3.16 无影灯下（`Miles_S_ShadowlessLamp` / under the shadowless lamp）
- **定位**：传奇（S）档医疗专精特性（代表医疗中最精密、最专注、最关乎生死的时刻与空间）；`commonality=0.05`（传奇档基准权重，可随机出现）。
- **效果**：
  - 治疗速度 +50%（`MedicalTendSpeed +0.5`）。
  - 手术速度 +25%（`MedicalOperationSpeed +0.25`；原版手术配方 `<workSpeedStat>MedicalOperationSpeed</workSpeedStat>`，与治疗速度相互独立）。
  - 传奇档专属标签颜色：橙色 `#FFA030`（玩家指定，全档位配色见 `docs/TraitTiers.md` 档位表），写在 `<label>` 的 `<color>` 标签中；描述里的绿/红正负数值色不变。
- **冲突/叠加**：无 `conflictingTraits`，允许与奇迹医师（+72% 治疗速度）和医师道途系列（阶级9/8/7 治疗速度分别为 +42%/+53%/+60%）叠加（玩家确认；以阶级9 为例，三者同持治疗速度 offset 合计 +164%）。
- **机制备注**：纯 XML（`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`），英文翻译 `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`，无 C#、无需重编 DLL。标签 `<color>` 上色依赖 1.7 的 `GenText.CapitalizeFirst`（内部 `FirstLetterBetweenTags` 跳过标签）与 `Widgets.Label` 富文本绘制（已核对 IL，无 `StripRichTextTags`）。详见 `docs/S_传奇/TraitDesign_Miles_ShadowlessLamp.md`。

### 3.17 医师·阶级9（`Miles_Path_Physician` / physician）
- **定位**：道途（Path）档「医师道途」系列初阶（觉醒道途，阶级9；系列另有阶级8、阶级7，阶数越小阶位越高）；`commonality=0`（不参与随机抽取，由事件/任务/角色编辑器明确给予）。
- **效果**：治疗速度 +42%（`MedicalTendSpeed +0.42`）、治疗质量 +21%（`MedicalTendQuality +0.21`；玩家指定由 +25%/+8% 调整）。
- **标签与描述**：label 统一为「医师」（道途色 `#8FE8FF`，玩家指定三个阶位同名、靠 `defName` 区分）；描述为纯道途背景叙事（首句写明 `阶级9`），不带手写属性绿字。
- **道途晋阶**：通过 `<abilities>` 授予 `Miles_PathUpgrade`（「道途晋阶」）：按钮右上角 `9→8`，悬停预览当前与下一阶完整属性；无消耗/冷却，点击弹确认框，确认后先移除同链全部已持有阶位再授予阶级8，并发出左上角消息与光效/浮动字/音效。
- **冲突/叠加**：无 `conflictingTraits`（玩家确认保留）；正常晋阶流程保证只保留单一新阶，外部工具手动同时授予多阶时仍可叠加并存；允许与奇迹医师、无影灯下叠加（阶级9 与奇迹医师同持治疗速度 offset 合计 +114%、治疗质量 +37%）。
- **机制备注**：属性为 XML `statOffsets`（`1.7/Defs/TraitDefs/Miles_TraitDefs_Path.xml`，英文 `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_Path.xml`）；晋阶由 `1.7/Defs/AbilityDefs/Miles_AbilityDefs_PathUpgrade.xml` 与 `Source/MilesPathUpgrade.cs`（编译入 `1.7/Assemblies/MilesTraits.dll`）实现，未新增 Harmony Patch，玩家可见动态文本走中英文 Keyed（`Miles_PathUpgrade.xml`）。详见 `docs/Path_道途/TraitDesign_Miles_Physician.md`。
### 3.18 烹饪熟手（`Miles_D_SkilledCook` / skilled cook）
- **定位**：D 档「熟手」系列的烹饪向正面特性；`commonality=2.0`，标签不设颜色（默认色）。
- **效果**：烹饪速度 +25%（`CookSpeed +0.25`）；食物有毒率 -6%（`FoodPoisonChance -0.06`）。
- **范围**：不含制药速度（`DrugCookingSpeed`）、屠宰速度或屠宰效率。
- **冲突/叠加**：无 `conflictingTraits`，与灶台熟手并存可叠加（两者同持时 `CookSpeed` offset 合计 +0.50），与屠宰熟手、游刃知节互不干扰（玩家确认灶台熟手保留不动、并存可叠加）。
- **机制备注**：纯 XML（`1.7/Defs/TraitDefs/Miles_TraitDefs_D.xml`），英文翻译在同名 EN DefInjected 文件，无 C#。详见 `docs/D_普通/TraitDesign_Miles_SkilledCook.md`。

### 3.19 屠宰熟手（`Miles_D_SkilledButcher` / skilled butcher）
- **定位**：D 档「熟手」系列的屠宰向正面特性；`commonality=2.0`，标签不设颜色（默认色）。
- **效果**：屠宰速度 +25%（`ButcheryFleshSpeed +0.25`）；屠宰效率 +6%（`ButcheryFleshEfficiency +0.06`，仅生物屠宰）。
- **范围**：只作用于生物屠宰（`Recipes_Butchery.xml` 的 `<workSpeedStat>ButcheryFleshSpeed</workSpeedStat>`），不含机械族拆解速度（`ButcheryMechanoidSpeed`）/效率（`ButcheryMechanoidEfficiency`）。
- **冲突/叠加**：无 `conflictingTraits`，与灶台熟手（屠宰 +13%）和游刃知节（屠宰 +60%）均可叠加（玩家确认）。
- **机制备注**：纯 XML（`1.7/Defs/TraitDefs/Miles_TraitDefs_D.xml`），无 C#。详见 `docs/D_普通/TraitDesign_Miles_SkilledButcher.md`。

### 3.20 游刃知节（`Miles_A_BetweenTheJoints` / between the joints）
- **定位**：史诗（A）档屠宰 + 近战复合特性（意象：刀刃游走于间隙、熟知每一处骨节、下刀从容；重新设计后追加近战刃锋意象）；`commonality=0.2`（A 档基准权重，可随机抽取）。
- **效果**：
  - 屠宰速度 +60%（`ButcheryFleshSpeed` `statOffsets` +0.6）。
  - 屠宰效率 +10%（`ButcheryFleshEfficiency` `statOffsets` +0.1）。
  - 近战伤害系数 +21%（`MeleeDamageFactor` `statOffsets` +0.21：基础 1 → 1.21，消费点为 `Verse.VerbProperties.GetDamageFactorFor` 近战分支，作用于全部近战攻击）。
  - 史诗档专属标签颜色：紫色 `#B388FF`（玩家指定），写在 `<label>` 与英文 `label` 的 `<color>` 标签中。
- **范围与上限**：只作用于生物屠宰（不含机械族拆解速度/效率 `ButcheryMechanoidSpeed`/`ButcheryMechanoidEfficiency`，玩家确认）。`ButcheryFleshEfficiency` 原版基础值 1.0，受烹饪技能系数 `0.75 + 0.025/级` 影响，并有原版硬上限 `<maxValue>1.5</maxValue>`（150%），超出部分被截断。`MeleeDamageFactor` 有原生 `hideAtValue=1`，本特性下系数为 1.21 ≠ 1，属性行照常显示。
- **冲突/叠加**：无 `conflictingTraits`，与屠宰熟手、灶台熟手、血战均允许叠加（玩家确认并存可叠加）；三者同持时屠宰速度 offset 合计 `0.13 + 0.25 + 0.6 = 0.98`（+98%）；与「血战」同持时近战伤害系数为 `1 + 0.21 + 0.71 = 1.92`（+92%）。
- **机制备注**：纯 XML（`1.7/Defs/TraitDefs/Miles_TraitDefs_A.xml`，英文 `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_A.xml`），无 C#、无需重编 DLL。详见 `docs/A_史诗/TraitDesign_Miles_BetweenTheJoints.md`。
### 3.21 兰心蕙性（`Miles_S_OrchidHeart` / orchid heart）
- **定位**：传奇（S）档复合增益特性（兰心纯洁高雅、蕙性温柔灵秀）；`commonality=0.05`（S 档基准权重，可随机抽取）。
- **效果**：
  - 烹饪速度 +68%（`CookSpeed` `statOffsets` +0.68）。
  - 全局工作速度 +35%（`WorkSpeedGlobal` `statOffsets` +0.35，与原版 Industriousness 第 2 档同写法）。
  - 社交效果 +35%（`SocialImpact` `statOffsets` +0.35，基础值 1 变为 1.35）。
  - 被动「解语」：每次完成闲聊（`Chitchat`）或深谈（`DeepTalk`）后，有 13% 概率使对方获得「解语」Hediff（`Miles_Jieyu`），持续 1 天：心情 +10（关联 Thought `Miles_JieyuMood` 的 `baseMoodEffect`）、精神崩溃阈值 -5%（`MentalBreakThreshold` `statOffsets` -0.05）。重复触发不叠加数值，将剩余时间刷新回满 1 天。
  - 传奇档专属标签颜色：橙色 `#FFA030`，写在 `<label>` 与英文 `label` 的 `<color>` 标签中。
- **联动说明**：原版 `CookSpeed` 的 `postProcessStatFactors` 含 `WorkSpeedGlobal`，实际做饭速度同时受益于烹饪速度加值和全局工作速度（乘算协同）。
- **冲突/叠加**：无 `conflictingTraits`，与烹饪熟手、灶台熟手、领袖气质等均可叠加。
- **机制备注**：属性加成为原生 XML `statOffsets`（`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`，英文 `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`）；被动「解语」由 `TraitDef.modExtensions` 的 `OrchidHeartJieyuExtension`（`DefModExtension`）配置参数，配合 `Source/Harmony_OrchidHeartJieyu.cs` 的 `Pawn_InteractionsTracker.TryInteractWith` Postfix 实现（仅 `__result == true` 且 `intDef` 为 `Chitchat`/`DeepTalk` 时判定），需随本模组重编 `MilesTraits.dll`。详见 `docs/S_传奇/TraitDesign_Miles_OrchidHeart.md`。

### 3.22 医师·阶级8（`Miles_Path_Physician8` / physician）
- **定位**：道途（Path）档「医师道途」系列进阶（登临阶级8，高于阶级9、低于阶级7）；`commonality=0`（不参与随机抽取，由事件/任务/角色编辑器明确给予）。
- **效果**：治疗速度 +53%（`MedicalTendSpeed +0.53`）、治疗质量 +26%（`MedicalTendQuality +0.26`）、手术速度 +25%（`MedicalOperationSpeed +0.25`）、手术质量/成功率 +13%（`MedicalSurgerySuccessChance +0.13`）。
- **标签与描述**：label 与阶级9/7 统一为「医师」（`#8FE8FF`）；描述为纯道途背景叙事（首句写明 `阶级8`），不带手写属性绿字。
- **道途晋阶**：同样授予 `Miles_PathUpgrade`（右上角 `8→7`）：点击确认后先移除同链全部已持有阶位再授予阶级7，并发出左上角消息与光效/浮动字/音效。
- **冲突/叠加**：无 `conflictingTraits`（玩家确认保留）；正常晋阶只保留单一新阶，外部工具手动叠加不受 `conflictingTraits` 阻止；与其他医疗特性亦不互斥（与奇迹医师同持治疗速度 +125%、治疗质量 +42%、手术速度 +25%、手术成功率 +26%）。
- **机制备注**：属性为 XML `statOffsets`（`Miles_TraitDefs_Path.xml` 及同名 EN DefInjected）；晋阶机制与文件同 3.17（`Miles_AbilityDefs_PathUpgrade.xml` + `MilesPathUpgrade.cs` + Keyed 文本）。详见 `docs/Path_道途/TraitDesign_Miles_Physician.md`。

### 3.23 医师·阶级7（`Miles_Path_Physician7` / physician）
- **定位**：道途（Path）档「医师道途」系列高阶（当前已实装的最高阶位，登临阶级7）；`commonality=0`（不参与随机抽取，由事件/任务/角色编辑器明确给予）。
- **效果**：治疗速度 +60%（`MedicalTendSpeed +0.6`）、治疗质量 +30%（`MedicalTendQuality +0.3`）、手术速度 +42%（`MedicalOperationSpeed +0.42`）、手术质量/成功率 +21%（`MedicalSurgerySuccessChance +0.21`）。
- **标签与描述**：label 与阶级9/8 统一为「医师」（`#8FE8FF`）；描述为纯道途背景叙事（首句写明 `阶级7`），不带手写属性绿字。
- **道途晋阶（当前链顶）**：同样持有 `Miles_PathUpgrade` 按钮但禁用，悬停原因显示「已臻至当前道途巅峰（阶级7）」，悬停提示列出当前阶位属性。
- **冲突/叠加**：无 `conflictingTraits`（玩家确认保留）；正常晋阶流程只会留下本阶，外部工具手动授予多个阶位仍可并存叠加；与其他医疗特性亦不互斥（与奇迹医师同持治疗速度 +132%、治疗质量 +46%、手术速度 +42%、手术成功率 +34%）。
- **机制备注**：属性为 XML `statOffsets`（`Miles_TraitDefs_Path.xml` 及同名 EN DefInjected）；晋阶机制与文件同 3.17（`Miles_AbilityDefs_PathUpgrade.xml` + `MilesPathUpgrade.cs` + Keyed 文本）。详见 `docs/Path_道途/TraitDesign_Miles_Physician.md`。

### 3.24 英雄气概（`Miles_S_HeroicMettle` / heroic mettle）
- **定位**：传奇（S）档意志/抗压向特性；`commonality=0.05`（S 档基准权重，可随机抽取）；橙色标签 `#FFA030`。
- **效果**：
  - 意识 +30%（`Consciousness` 为 `PawnCapacityDef` 而非 `StatDef`，通过被动 Hediff `Miles_HeroicMettleConsciousness` 的 `capMods` `offset +0.3` 加算；健康基础 100% → 130%，基础 60% → 90%）。该 Hediff 常驻显示在健康面板「病症 - 全身」，行内由原生 `HediffStatsUtility.SpecialDisplayStats` 列出「意识 +30%」。
  - 疼痛休克阈值 +15%（`PainShockThreshold` `statOffsets` +0.15：基础 80% → 95%，原生上限 99%）。
  - 崩溃临界值 -15%（`MentalBreakThreshold` `statOffsets` -0.15：基础 35% → 20%，原生下限 1%，数值越低越不易精神崩溃）。
- **标签与描述**：纯背景叙事 + 末尾一句「意识 +30%。」说明（意识不在原生 `statOffsets` 列表中显示，其余两项由原生属性列表自动列出，不手写绿字）。
- **冲突/叠加**：无 `conflictingTraits`（玩家确认），可与原版「软弱」（`Wimp`）等特性自由叠加（与软弱叠加时基础疼痛休克阈值为 `0.8 + 0.15 - 0.5 = 0.45`，即 45%）。
- **机制备注**：XML `statOffsets` + 被动 `HediffDef`（stage 不写 `becomeVisible`，1.7 默认 true → 常驻显示在健康面板「病症 - 全身」；不可治疗/治愈，不计价格），配合 `PassiveTraitHediffExtension`（`DefModExtension`）与 `PassiveTraitHediff.cs` 做有/无特性时的挂载/移除同步；复用 `Harmony_TraitAbilities.cs` 已有的 `RecacheTraits`、`Pawn.ExposeData` 和 Character Editor 钩子，无新增 Harmony Patch 类、无玩家可见硬编码 C# 文本。详见 `docs/S_传奇/TraitDesign_Miles_HeroicMettle.md`。

### 3.25 血战（`Miles_S_BloodFight` / blood fight）
- **定位**：传奇（S）档近战搏杀/代价向特性（高近战伤害与命中、高耐痛阈值，代价为闪避与移速下降，带伤越战越勇）；`commonality=0.05`（S 档基准权重，可随机抽取）；橙色标签 `#FFA030`。
- **常驻属性效果**（XML `statOffsets`）：
  - 近战伤害系数 +71%（`MeleeDamageFactor +0.71`：基础 1 → 1.71，`VerbProperties.GetDamageFactorFor` 乘入近战伤害，绿字按 `PercentZero` 显示「+71%」）。
  - 近战命中率 +30 评级点（`MeleeHitChance +30`：曲线前评级点偏移，非固定 +30 个百分点；10 格斗无修正时 80%→96%，0 格斗时 50%→93%，曲线最高 98%；绿字按 `toStringStyleUnfinalized=FloatOne` 显示「+30」，与原版格斗者 `+4` 一致）。
  - 疼痛休克阈值 +27%（`PainShockThreshold +0.27`：+27 个百分点，受原生 `maxValue=0.99` 约束，基础 80% 单独持有时封顶到 99%；与「软弱」等降阈值来源叠加时可完整体现 +27 个百分点）。
  - 近战闪避 -25 评级点（`MeleeDodgeChance -25`：曲线前评级点偏移，非固定 -25 个百分点；因曲线 `(5, 0%) → (20, 30%)` 在评级点 ≤5 时恒为 0%，格斗 25 级左右及以下小人闪避会被压至 0%，格斗 40 级 40%→20%）。
  - 移动速度 -0.25（`MoveSpeed -0.25`：固定减 0.25 格/秒，基础 3.0 → 2.75，`minValue=0.15`）。
- **被动「浴血」**（金色 `#FFD700` 块 `【浴血】`，英文块标题 `Bathe in blood`，属性详情行键名 `Miles_StatsReport_BathInBlood`）：
  - **计数口径（玩家拍板）**：自身每有一处**未愈合外伤**（`Hediff_Injury` 且 `!HediffUtility.IsPermanent(hd)`）计一处；已包扎但尚未愈合的外伤仍计入；永久伤疤、肢体缺失（`Hediff_MissingPart` 非 `Hediff_Injury`）、疾病、中毒、植入物/仿生体均不计；同一部位多处伤是不同 `Hediff_Injury` 实例，分别计数。
  - **结算方式（玩家拍板）**：`MeleeDamageFactor` 系数在 `StatPart.TransformValue` 阶段**直接加算 `+0.05 × 处数`**（非乘算；如单独持血战 + 4 处计入的伤：系数 `1.71 + 0.20 = 1.91`，面板 171%→191%），在 `minValue=0.0001` 钳制之前执行。
  - **上限（玩家拍板）**：不设处数上限，线性叠加；伤口愈合（或转为永久伤疤）后自动扣减对应加成。
  - **即时性与压制判定**：`GetStatValue` 默认 `cacheStaleAfterTicks = -1` 不走缓存，伤口增减即时生效；特性处于被压制（`Trait.Suppressed`）状态时不生效（与原生 `StatWorker` 跳过被压制特性 `statOffsets` 的行为一致）。
- **标签与描述**：背景叙事 + 金色「【浴血】」被动说明块（中英一致）；不手写 5 项 `statOffsets` 的绿字（由原生特性提示属性列表自动列出），被动块手写「浴血」规则说明。
- **冲突/叠加**：无 `conflictingTraits`（玩家确认不设互斥），可与格斗者、灵巧、软弱及其他 S/EX 特性自由叠加；`MeleeHitChance` / `MeleeDodgeChance` 评级点与其他 `statOffsets` 线性加算后再过曲线；`MeleeDamageFactor` 的 `StatPart` 加算作用于 `GetValueUnfinalized` 算完所有 `statOffsets`/`statFactors` 之后的总值。
- **机制备注**：常驻 5 项为 XML `statOffsets`（`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml` 及英文 DefInjected）；「浴血」为自定义 `RimWorld.StatPart` 子类 `MilesTraits.StatPart_BathInBlood`（`Source/StatPart_BathInBlood.cs`，参数 `factorPerInjury = 0.05`），通过 1.7 格式 XML 补丁 `Patches/Miles_BloodFight.xml`（`<Patch>` 根节点 + `PatchOperationAdd`）追加到 Core `MeleeDamageFactor.parts`（保留原版 Anomaly `StatPart_ShamblerCrawling` 不动），属性详情解释走 `Languages/*/Keyed/Miles_BloodFight.xml`；**已重编 `1.7/Assemblies/MilesTraits.dll`**。详见 `docs/S_传奇/TraitDesign_Miles_BloodFight.md`。

### 3.26 丰饶之手（`Miles_S_BountifulHand` / bountiful hand）
- **定位**：传奇（S）档高种植/收获效率与机动性增益特性（高植物收获效率、种植工作轻快、移动敏捷，偶发额外收获惊喜）；`commonality=0.05`（S 档基准权重，可随机抽取）；橙色标签 `#FFA030`。
- **常驻属性效果**（XML `statOffsets`）：
  - 植物收获效率 +28%（`PlantHarvestYield +0.28`：base 1 加算后乘种植技能与身体能力系数，最终 `maxValue=1.5` 封顶。原生 `DrugHarvestYield` 以 `PlantHarvestYield` 为 `statFactors` 乘数，故药物作物同步受益；原生木材结算亦用此属性，木材产量同步受益）。
  - 种植工作速度 +21%（`PlantWorkSpeed +0.21`：base 1 加算后乘 `WorkSpeedGlobal`、种植技能与身体能力系数，作用于播种与收获工作速度；不提供全局工作速度加成）。
  - 移动速度 +0.3（`MoveSpeed +0.3`：基础 3.0 c/s 加算 0.3，基础值变为 3.3 c/s，再按原版移动速度相关因素结算）。
- **被动「丰饶」**（中文 `#FFA030` 块 `【丰饶】`，英文 `#FFD700` 块标题 `Bounty:`，飘字键 `Miles_BountifulHand_ExtraYield`）：
  - **触发条件（玩家拍板，2026-12-31 更新）**：收获工作（`Harvest` / `HarvestDesignated`）**与砍伐工作**（`CutPlant` / `CutPlantDesignated`）——"收获作物"和"砍倒树木"都算；且该次作业实际成功产出了物品（`harvestedThingDef != null`、未收获失败、结算产量 `num > 0`，由 `QuestManager.Notify_PlantHarvested` 的唯一调用点天然保证）。割草等无产出作业天然不触发（`harvestedThingDef` 为 null → 原版不产出 → 不会调用 notify）。触发后 13% 概率（`Rand.Chance`）额外生成数量 = `Mathf.FloorToInt(harvestThing.stackCount * 0.5f + 0.5f)` 的同款物品（即当前原版最终收获数量的 50%，小数四舍五入：1 份→1 份、2 份→1 份、3 份→2 份），`ThingMaker.MakeThing(thing.def, null)` 放在收获者附近（`ThingPlaceMode.Near`），并弹出金色飘字「丰饶 +{额外数量}」（英文 `Bounty +{额外数量}`）。
  - **作物范围（玩家拍板）**：收获工作产出的全部作物物品均参与判定（含种植/野生收获作物、草药、烟叶、啤酒花等，不按 `IsDrug` 过滤）。
  - **压制与计数**：`TraitSet.HasTrait` 在 1.7 原生检查 `Trait.Suppressed`，特性被压制时被动失效；额外物品生成与放置完全独立于原版物品，不重复调用 `Notify_PlantHarvested`、不额外增加 `PlantsHarvested` 记录，不污染收获任务计数且不会递归触发自身。
- **标签与描述**：S 档惯例纯背景叙事 + 「【丰饶】」被动说明块；不手写 `statOffsets` 绿字（由原生特性提示自动列出）。
- **冲突/叠加**：无 `conflictingTraits`（玩家确认不设互斥），可与播种熟手（`PlantWorkSpeed`/`PlantHarvestYield`）、兰心蕙性（`WorkSpeedGlobal`）等任意叠加。
- **机制备注**：3 项常驻为 XML `statOffsets`（`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml` 及英文 DefInjected）；被动「丰饶」由 `TraitDef.modExtensions` 的 `BountifulHandExtension`（`chance=0.13`、`bonusFraction=0.5`）配置参数，配合 `Source/Harmony_BountifulHand.cs` 的 `QuestManager.Notify_PlantHarvested` Postfix 实现，飘字走 `Languages/*/Keyed/Miles_BountifulHand.xml`；**已重编 `1.7/Assemblies/MilesTraits.dll`**。详见 `docs/S_传奇/TraitDesign_Miles_BountifulHand.md`。

### 3.27 倾泻（`Miles_EX_Torrent` / torrent）
- **定位**：超凡（EX）档远程射手被动特性（参考「连珠」机制）；`commonality=0.01`（EX 档基准权重，可随机抽取）；金色标签 `#FFD700`。
- **常驻属性效果**（XML `statOffsets`）：
  - 射击精度 -6（`ShootingAccuracyPawn -6`，同原版冷枪手/连珠使用的 StatDef，负值表示命中惩罚）。
- **被动「倾泻」**（金色 `#FFD700` 块 `【倾泻】`，英文块标题 `[Torrent]`，飘字键 `Miles_Torrent_Triggered`）：
  - **触发**：每次开火动作判定 1 次（连发武器按一次开火动作判定，不按每发子弹判定）。
  - **概率**：36%（`modExtensions` → `MilesTraits.ChainShotExtension.chance`）。
  - **效果**：无视瞄准/预热时间，立即再次开火（走原版 `Verb.WarmupComplete()` 正常射击结算；不是凭空额外结算一发）。
  - **连锁**：可连续触发（额外开火动作结束后再次按 36% 判定）；代码内置硬上限（MaxChain=20）防止极端递归。
  - **反馈**：每次触发时对持枪小人弹出金色飘字「倾泻！」（EN `Torrent!`）；连锁触发时每次都会弹字。
  - **范围/安全**：仅持枪小人的远程武器 verb 生效（`EquipmentSource != null`、非近战、`verbProps.Ranged`）；不含炮塔/动物/非远程投射 verb。目标失效/不可命中/动作者死亡或未生成/verb 不可用时不触发；异常捕获后仅记录日志，不移除特性。
- **标签与描述**：背景叙事 + 金色「【倾泻】」被动说明块（中英一致）；不手写 `statOffsets` 绿字（由原生特性提示自动列出）。
- **冲突/叠加**：无 `conflictingTraits`；与连珠/其他射击特性按原生规则叠加（同时持有时各自 trait 的扩展都会参与判定，但本补丁按 pawn 持有的第一个匹配 trait 触发一次）。
- **机制备注**：属性为 XML `statOffsets`（`1.7/Defs/TraitDefs/Miles_TraitDefs_EX.xml` 及英文 DefInjected）；被动复用 `Source/Harmony_ChainShot.cs` 的数据驱动 `ChainShotExtension` + `Patch_ChainShot`（Postfix `Verb.TryCastNextBurstShot`，`state==Idle` 时判定），Keyed 文案在 `Languages/*/Keyed/Miles_ChainShot.xml`。详见 `docs/EX_超凡/TraitDesign_Miles_Torrent.md`。

### 3.28 牛寻思之力（`Miles_EX_MugirlRuminance` / mugirl ruminance）
- **定位**：雪牛娘（Mugirl）专属的超凡（EX）档共鸣型增益特性；`commonality=0`（不参与随机抽取，只能由玩家/事件/模组手动给予）；金色标签 `#FFD700`；**仅在雪牛娘模组 `HAR.MugirlRace` 启用时存在**（Def 与补丁都放在 `IfModActive` 条件目录 `1.7/Mugirl/` 下）。
- **常驻被动「牛寻思」**（金色 `#FFD700` 块 `【牛寻思】`，英文块标题 `Mugirl ruminance:`）：
  - **计数口径（玩家拍板）**：同一张地图上每有 1 名**同样拥有「牛寻思之力」的殖民者**（不含自身），自身即获得一份加成。计数口径为该地图 `Map.mapPawns.FreeColonists`（玩家派系自由殖民者）中持有该特性且未死亡的小人；囚犯、访客不计入。
  - **数值（玩家拍板，百分点加算）**：心灵敏感度 `PsychicSensitivity +1.0`/同伴（100 个百分点），冥想效力 `MeditationFocusGain +0.5`/同伴（50 个百分点/天）。
    - 1 名同伴：心灵敏感度 100% → 200%，冥想效力 0.5 → 1.0 /天；
    - 2 名同伴：300%、1.5 /天；3 名同伴：400%、2.0 /天。
  - **结算方式**：不写 `statOffsets`（人数是动态的），改用**可见被动 Hediff** `Miles_CattleThought`：其 `severity` = 同伴人数，stage 的 `statOffsets`（`PsychicSensitivity 1`、`MeditationFocusGain 0.5`）由原生 `multiplyStatChangesBySeverity` 按 severity 线性缩放，实际加成走 `StatWorker.GetValueUnfinalized` 的 Hediff 通路（`HediffStatsUtility.GetStatOffsetForSeverity`）。`HediffComp_CattleThoughtSync` 每 30 tick 重算同伴数并调整 severity；`ShouldRemove` 覆写为 false，故 0 名同伴时该行保留但无绿字。**常驻显示在健康面板「病症 - 全身」**，行内绿字即当前实际加成（玩家要求）。
  - **压制判定**：`TraitSet.HasTrait` 在 1.7 原生检查 `Trait.Suppressed`，特性被压制时被动失效。
- **标签与描述**：纯背景叙事 + 金色「【牛寻思】」被动说明块（中英一致）；本特性无任何 `statOffsets`，故特性提示不列出任何绿字。
- **冲突/叠加**：无 `conflictingTraits`；可与任意其他特性叠加（不与任何特性争抢属性）。
- **依赖与限制**：`MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech"` —— 冥想效力 `MeditationFocusGain` 只在 Royalty/Biotech 存在，缺少这两个 DLC 时整个特性不加载（避免描述与实际不符）。雪牛娘模组未启用时 Def 与补丁都不加载（无报错、无残留效果）。
- **机制备注**：Def 位于 `1.7/Mugirl/Defs/TraitDefs/Miles_TraitDefs_Mugirl.xml`，被动 Hediff 位于 `1.7/Mugirl/Defs/HediffDefs/Miles_HediffDefs_Mugirl.xml`，英文翻译位于 `1.7/Mugirl/Languages/English/DefInjected/`（TraitDefs + HediffDefs），悬停说明走 `Languages/*/Keyed/Miles_MugirlRuminance.xml`（键 `Miles_CattleThought_Companions`）；C# 为 `Source/Hediff_MugirlRuminance.cs`，挂载/移除复用既有 `PassiveTraitHediff.cs` 同步器（`PassiveTraitHediffExtension`），**已重编 `1.7/Assemblies/MilesTraits.dll`**。详见 `docs/EX_超凡/TraitDesign_Miles_MugirlRuminance.md`。

## 4. 原版特性对照（与本模组直接相关）

> 本节用于解释本模组的对位/冲突关系。数值以 RimWorld 1.7 Core Defs 为最终准；其中“早起鸟”相关的 NightOwl 时间窗/原版效果曾在本模组设计文档中按本机 1.7.5041 参照核对。

| 原版中文（常用译名） | 代码英文（defName / 英文 label） | 与本模组关系 | 已知关键信息（待以 1.7 Core Defs 最终确认） | 核对状态 |
|---|---|---|---|---|
| 夜猫子 | `NightOwl` / night owl | 被 `Miles_C_EarlyBird` 对位并互斥 | commonality 1.3；白天（11h-18h）清醒心情 -10；夜间（23h-6h）清醒心情 +16；原版 `Dark` 思想对其免疫（nullifyingTraits 含 NightOwl） | 设计文档已参照 1.7.5041；仍建议以 Core Defs 复核 |
| 裸体主义 | `Nudist` / nudist | 被 `Miles_B_CoveringDoctrine` 对位并互斥 | 裸体时获得正面心情（原版思想），穿衣不适；本模组复用其裸体判定 worker（`ThoughtWorker_NudistNude`） | 关系已核对；具体数值待 1.7 Core Defs 复核 |

### 4.1 对位速查
| 本模组特性 | 原版对位 | 时间窗/判定 | 本模组效果 | 原版参照效果（摘要） |
|---|---|---|---|---|
| `Miles_C_EarlyBird`（早起鸟） | `NightOwl`（夜猫子） | 白天 11h-18h / 夜间 23h-6h（复用原版 worker） | 白天 +12 / 夜间 -8 | 白天 -10 / 夜间 +16（参照 1.7.5041） |
| `Miles_B_CoveringDoctrine`（裹身主义） | `Nudist`（裸体主义） | 裸体判定复用 `ThoughtWorker_NudistNude` | 穿衣 +5 / 裸露额外 -8（叠加原版裸露） | 裸体有正面心情、穿衣不适（具体数值待 Core Defs 复核） |

## 5. 原版 Core 常见特性总表（覆盖查阅，待 1.7 核对）

> **状态：待按 RimWorld 1.7 Core Defs 逐条核对。**  
> 下表用于覆盖常见原版 Core 特性，便于与本模组特性对照；不包含全部 DLC 专属特性细节，也不保证 1.7 下数值/名称完全一致。

| 中文常用译名 | 代码英文（defName / 常见英文名） | 常见效果摘要（待核对） | 核对状态 |
|---|---|---|---|
| 夜猫子 | `NightOwl` / night owl | 夜间清醒心情加成，白天清醒心情惩罚；不受黑暗心情惩罚 | 设计文档参照 1.7.5041（建议复核） |
| 裸体主义 | `Nudist` / nudist | 裸体时心情加成，可不因裸体穿衣受罚 | 待 1.7 核对 |
| 精神病态 | `Psychopath` / psychopath | 不受他人死亡/埋尸等多数社交情绪影响；社交互动不同 | 待 1.7 核对 |
| 嗜血 | `Bloodlust` / bloodlust | 击杀/看到死亡可获心情收益；社交冲突倾向更高 | 待 1.7 核对 |
| 食人者 | `Cannibal` / cannibal | 不反感人肉/人皮相关行为，甚至获得正面效果 | 待 1.7 核对 |
| 格斗者 | `Brawler` / brawler | 近战加成，使用远程武器心情惩罚 | 待 1.7 核对 |
| 虐待狂（易怒粗暴） | `Abrasive` / abrasive | 社交互动更易冒犯他人 | 待 1.7 核对 |
| 善良 | `Kind` / kind | 社交互动更积极；倾向安抚他人 | 待 1.7 核对 |
| 超人主义者 | `Transhumanist` / transhumanist | 喜欢仿生/超凡身体改造，排斥肉体纯粹 | 待 1.7 核对 |
| 肉体纯粹主义者 | `BodyPurist` / body purist | 排斥仿生改造，偏好自然肉体 | 待 1.7 核对 |
| 贪婪 | `Greedy` / greedy | 对卧室品质要求高，低品质会不满 | 待 1.7 核对 |
| 嫉妒 | `Jealous` / jealous | 对他人卧室优于自己感到不满 | 待 1.7 核对 |
| 苦行者 | `Ascetic` / ascetic | 对简陋环境容忍度高，不追求奢华 | 待 1.7 核对 |
| 纵火狂 | `Pyromaniac` / pyromaniac | 会周期性发火纵火相关行为，火相关情绪特殊 | 待 1.7 核对 |
| 懦弱 | `Wimp` / wimp | 疼痛/伤害导致的倒地阈值更低 | 待 1.7 核对 |
| 敏捷 | `Nimble` / nimble | 近战闪避/移动相关加成（以 1.7 Def 为准） | 待 1.7 核对 |
| 坚韧 | `Tough` / tough | 承伤减伤（降低受到的伤害） | 待 1.7 核对 |
| 聪明过头 | `TooSmart` / too smart | 学习速度快，但精神崩溃阈值更高 | 待 1.7 核对 |
| 学习速度（快/慢） | `FastLearner` / `SlowLearner`（常见英文名） | 影响全局学习速度（可能为独立特性或具体 defName 以 Core 为准） | 待 1.7 核对 |
| 快速睡眠者 | `QuickSleeper` / quick sleeper | 休息效率更高，所需睡眠更少 | 待 1.7 核对 |
| 过目不忘 | `GreatMemory` / great memory | 技能经验衰减更慢 | 待 1.7 核对 |
| 折磨的艺术家 | `TorturedArtist` / tortured artist | 心情低落时可能获得创作灵感相关效果 | 待 1.7 核对 |
| 美食家 | `Gourmet` / gourmet | 对食物品质要求高，烹饪/进食相关情绪特殊 | 待 1.7 核对 |
| 地下者 | `Undergrounder` / undergrounder | 不在意室内/黑暗等地表/户外相关负面 | 待 1.7 核对 |
| 厌恶男性 | `DislikesMen` / dislikes men | 对男性社交评价惩罚 | 待 1.7 核对 |
| 厌恶女性 | `DislikesWomen` / dislikes women | 对女性社交评价惩罚 | 待 1.7 核对 |
| 烦人声音 | `AnnoyingVoice` / annoying voice | 社交惩罚（他人评价） | 待 1.7 核对 |
| 令人毛骨悚然的呼吸声 | `CreepyBreathing` / creepy breathing | 社交惩罚（他人评价） | 待 1.7 核对 |
| 美貌/丑陋（程度特性） | `Beauty` / beauty | 按等级影响社交评价（美丽/丑陋等） | 待 1.7 核对 |
| 神经质（程度特性） | `Neurotic` / neurotic | 工作速度加成但精神崩溃阈值提高 | 待 1.7 核对 |
| 神经（程度特性） | `Nerves` / nerves | 影响精神崩溃阈值（坚强/软弱等） | 待 1.7 核对 |
| 自然心情（程度特性） | `NaturalMood` / natural mood | 影响基础心情（乐观/悲观等） | 待 1.7 核对 |
| 工作狂/懒惰（程度特性） | `Industriousness` / industriousness | 影响全局工作速度 | 待 1.7 核对 |
| 心灵敏感度（程度特性） | `PsychicSensitivity` / psychic sensitivity | 影响心灵敏感度 | 待 1.7 核对 |
| 射击准度（程度特性） | `ShootingAccuracy` / shooting accuracy | 影响射击瞄准/射速等（按等级） | 待 1.7 核对 |
| 移速（程度特性） | `SpeedOffset` / speed offset | 影响移动速度（快/慢等） | 待 1.7 核对 |
| 药物欲望（程度特性） | `DrugDesire` / drug desire | 影响成瘾品兴趣/抗拒（成瘾/兴趣/拒绝） | 待 1.7 核对 |
| 免疫力（程度特性） | `Immunity` / immunity | 影响免疫速度（超免疫/体弱等，defName 以 Core 为准） | 待 1.7 核对 |

## 6. 维护说明

- 新增/修改本模组特性后，应同步更新第 2、3 节（以 Def 为准）。
- 若要将第 5 节升级为“1.7 已核对”，需读取 RimWorld 1.7 Core `TraitDef`/相关 ThoughtDef 并逐条核对后再更新状态。  
- 本文档不替代各档位目录（`docs/D_普通/`、`docs/C_优良/`、`docs/B_卓越/`、`docs/A_史诗/`、`docs/S_传奇/`、`docs/EX_超凡/`、`docs/Path_道途/`、`docs/Anomaly_异象/`）下的 `TraitDesign_*.md` 设计文档（索引见 `docs/TraitTiers.md` 第 4 节）；设计细节与实现取舍以对应设计文档与实际 Def/代码为准。

