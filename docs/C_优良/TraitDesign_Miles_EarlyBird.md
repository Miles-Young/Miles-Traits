# 特性设计文档：早起鸟（Early Bird）

> 状态：**v1（已获玩家批准，已按纯 XML 方案落地）**  
> 目标版本：RimWorld **1.7**（以本机 1.7.5041 Core Defs 为核对基准）  
> Def 前缀：`Miles_`

## 1. 概述

- **特性名称（中文）**：早起鸟
- **特性名称（英文）**：early bird（按原版特性 label 小写风格，对应 `night owl`）
- **定位**：原版特性 **夜猫子（NightOwl）** 的对位/反向作息特性（情绪向）。
- **核心体验**：该小人偏好日间作息，白天清醒时精神更好，深夜清醒时心情下降。
- **范围**：仅影响作息相关心情（Thought/Mood），不改变睡眠/排程 AI，不添加隐藏效果。

## 2. 玩家可见行为（按玩家已确认参数）

| 情境 | 条件（沿用原版 NightOwl 相同时间窗） | 心情效果 | 说明 |
|---|---|---:|---|
| 日间振奋 | 白天清醒（11h-18h） | **+12** | 与夜猫子“白天 -10”形成反向对位 |
| 夜间困倦 | 夜间清醒（23h-6h） | **-8** | 与夜猫子“夜间 +16”形成反向对位 |

- **commonality**：**1.3**（与原版 `NightOwl` 一致）。
- **互斥**：与 `NightOwl` 严格双向互斥（见第 4.2 节）。
- **黑暗心情**：保持原版默认。**不**获得 NightOwl 的黑暗心情免疫（原版 `Dark` 的 `nullifyingTraits` 不会加入本特性），也不额外增加黑暗惩罚。
- 不包含：属性加成、睡眠时长/作息机制修改、强制排程、对黑暗的额外正负面效果。

## 3. 原版参照（1.7.5041）

- `NightOwl`（`Core/Defs/TraitDefs/Traits_Singular.xml`）：commonality 1.3；描述为夜间喜欢清醒、白天睡觉。
- `NightOwlDuringTheDay`：`ThoughtWorker_IsDayForNightOwl`，`requiredTraits=NightOwl`，11h-18h 清醒时 -10。
- `NightOwlDuringTheNight`：`ThoughtWorker_IsNightForNightOwl`，`requiredTraits=NightOwl`，23h-6h 清醒时 +16。
- `Dark`（`Thoughts_Situation_General.xml`）：`nullifyingTraits` 含 `NightOwl`（夜猫子不受黑暗 -5 惩罚）；本特性不加入该列表。

## 4. 实现方案（拟定：纯 XML，零 C#；需实现前核实）

### 4.1 Thought/时间窗复用（首选，最小侵入）
按 AGENTS.md 决策顺序优先使用原生 XML + 既有 worker 语义：

- 新增 `TraitDef`：`Miles_C_EarlyBird`。
- 新增 `ThoughtDef` `Miles_EarlyBird_Day`：
  - `workerClass` = `ThoughtWorker_IsDayForNightOwl`（复用原版“日间/夜猫子判定”时间窗）
  - `requiredTraits` 包含 `Miles_C_EarlyBird`
  - `baseMoodEffect` = `+12`
- 新增 `ThoughtDef` `Miles_EarlyBird_Night`：
  - `workerClass` = `ThoughtWorker_IsNightForNightOwl`
  - `requiredTraits` 包含 `Miles_C_EarlyBird`
  - `baseMoodEffect` = `-8`

这样可保证时间窗与原版 NightOwl 完全一致，且无需新增程序集。

### 4.2 互斥（双向）
- 在 `Miles_C_EarlyBird` 上声明 `<conflictingTraits><li>NightOwl</li></conflictingTraits>`。
- 新增 `1.7/Patches/Miles_Patch_NightOwlConflict.xml`：使用 `PatchOperationConditional`/`PatchOperationAdd` 将 `Miles_C_EarlyBird` 追加到原版 `NightOwl.conflictingTraits`（若节点不存在则先创建），避免“NightOwl 后抽中”时绕过单向冲突。参考本模组现有 `Miles_Patch_NudistConflict.xml` 的做法。

### 4.3 关键核实点（已核实通过）
已反汇编核对 1.7 `Assembly-CSharp.dll` 中 `ThoughtWorker_IsDayForNightOwl.CurrentStateInternal` 与 `ThoughtWorker_IsNightForNightOwl.CurrentStateInternal` 的 IL：均只检查 `pawn.Awake()` 与 `GenDate.HourInteger(pawn)`（11≤h≤17 / h≥23 或 h≤5），**不引用 NightOwl trait**。因此可按 4.1 的纯 XML 方案复用原版 worker，无需 C# 兜底。

### 4.4 与其他系统的关系
- 不修改原版 `Dark` thought，不修改原版 NightOwl Def 源文件。
- 不涉及 Ideology/Anomaly/Odyssey/Biotech 专属机制。
- 无 Harmony、无 PatchOperation 修改游戏逻辑（仅新增 Def + 1 条原版 Def 冲突字段补丁）。

## 5. 文案草案（待批准，可调整）

**TraitDef `Miles_C_EarlyBird`**
- 中文 label：`早起鸟`
- 中文 description（草案）：
  > `{PAWN_nameDef}习惯早睡早起，白天精力充沛，夜深后则容易烦躁困倦。`
  > `\n\n<color=#00FF00> - 白天（11时-18时）清醒时心情 +12\n - 夜间（23时-6时）清醒时心情 -8</color>`
- 英文 label：`early bird`
- 英文 description（草案，DefInjected）：
  > `{PAWN_nameDef} likes to rise with the day and turn in early. {PAWN_pronoun} feels energized during daylight hours, but grows irritable when kept up late at night.`
  > `\n\n<color=#00FF00> - +12 mood while awake during the day (11h-18h)\n - -8 mood while awake at night (23h-6h)</color>`

**ThoughtDef `Miles_EarlyBird_Day`**（+12）
- 中文：`日间振奋` / `白天清醒让我感觉精神饱满。`
- 英文：`early bird in daytime` / `I feel energized and clear-headed during the day.`

**ThoughtDef `Miles_EarlyBird_Night`**（-8）
- 中文：`夜间困倦` / `这么晚还没睡，我又困又烦。`
- 英文：`early bird at night` / `It's late and I should be asleep. Being up now makes me irritable.`

> 绿色机制说明行沿用本模组现有写法；若希望改为原版纯叙述风格（不带绿色条目），请在批准时注明。

## 6. 计划文件清单（批准后才创建）

```
1.7/Defs/TraitDefs/Miles_TraitDefs_C.xml        (新)
1.7/Defs/ThoughtDefs/Miles_Thoughts_EarlyBird.xml       (新)
1.7/Patches/Miles_Patch_NightOwlConflict.xml            (新)
Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_C.xml   (新)
Languages/English/DefInjected/ThoughtDefs/Miles_EarlyBird.xml (新)
docs/C_优良/TraitDesign_Miles_EarlyBird.md                     (本文档)
```

不修改：`About/About.xml`、`LoadFolders.xml`、现有 Def/Patch/翻译、`packageId`、已有 `defName`。

## 7. 兼容性 / 风险

- **兼容性**：首选方案无 C#、无 Harmony、无外部依赖；仅新增 2 个 ThoughtDef + 1 个 TraitDef + 1 条条件补丁，冲突面小。
- **补丁风险**：若其他模组也修改 `NightOwl/conflictingTraits`，条件补丁采用“存在则追加/不存在则创建”模式；与现有 Nudist 冲突补丁一致。
- **版本风险**：已按本机 1.7.5041 Core Def 结构核对字段形态；`supportedVersions` 保持仅 `1.7`（不新增声明）。
- **行为风险**：若原版 worker 硬编码 NightOwl，则纯 XML 方案不可用（见 4.3），需改为 C# 方案并重新批准。
- **平衡**：白天 +12 / 夜间 -8、commonality 1.3 由玩家指定。

## 8. 验证计划（批准后执行，如实汇报）

1. XML 语法、Def 引用与 Patch 条件检查（静态检查）。
2. 在 RimWorld 1.7 中启用模组启动，确认无红错；检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`）。
3. 游戏内验证（开发者模式）：
   - 小人拥有 `早起鸟`，白天 11h-18h 清醒时出现“日间振奋”+12。
   - 夜间 23h-6h 清醒时出现“夜间困倦”-8。
   - 与 `NightOwl` 互斥（随机生成/手动添加均不共存）。
   - 黑暗环境下仍按原版默认结算（本特性不免疫黑暗）。
4. 列出实际执行的检查项；未执行的测试不报为通过。

## 9. 批准与实现状态

- [x] 玩家批准本设计文档（v1）作为实现依据。
- [x] 玩家确认文案草案（第 5 节）可用。
- [x] 已核实 4.3 原版 worker 可复用，按纯 XML 方案落地（无需 C# 兜底）。

**已实现；第 8 节游戏内逐项实测未单独执行。**
