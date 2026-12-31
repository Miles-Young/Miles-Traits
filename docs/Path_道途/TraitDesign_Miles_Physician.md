# 特性设计文档：医师道途系列（Miles_Path_Physician / Miles_Path_Physician8 / Miles_Path_Physician7）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（本模组 `About.xml` 当前仅声明 1.7）。
- **档位**：道途（Path）—— 专精/职业向特性档，不参与随机抽取（`commonality=0`），由事件、任务或角色编辑器明确给予。
- **设计定位**：「医师道途」的阶位序列，阶数数字越小阶位越高（阶级9 为觉醒道途的初阶，往上依次为阶级8、阶级7）。阶级9 专注治疗速度与质量；阶级8 起加入手术速度与手术质量（成功率），体现从敷药疗伤向执刀施术的进阶。
- 三个阶位均授予同一个「道途晋阶」能力按钮（`Miles_PathUpgrade`），用于从低阶向高阶逐阶晋阶（9 → 8 → 7）。

## 1. Def 信息

| 阶位 | `defName` | 中文 label | 英文 label | `commonality` | 状态 |
|---|---|---|---|---:|---|
| 阶级9（初阶觉醒） | `Miles_Path_Physician` | `<color=#8FE8FF>医师</color>` | `<color=#8FE8FF>physician</color>` | 0 | 保留原 `defName`，数值/纯叙事描述，授予晋阶能力 |
| 阶级8 | `Miles_Path_Physician8` | `<color=#8FE8FF>医师</color>` | `<color=#8FE8FF>physician</color>` | 0 | 已实装，授予晋阶能力 |
| 阶级7 | `Miles_Path_Physician7` | `<color=#8FE8FF>医师</color>` | `<color=#8FE8FF>physician</color>` | 0 | 已实装（当前链顶），授予晋阶能力（峰值禁用态） |

- **命名与标签约定（玩家确认）**：
  - `Miles_Path_Physician` 保留原 `defName` 不变（代表阶级9，避免外部引用失效）；阶级8/7 分别为 `Miles_Path_Physician8` / `Miles_Path_Physician7`。
  - 三个特性的游戏内标签统一显示为「医师」（英文 `physician`），外包道途专属色 `#8FE8FF`，**不做标签文字区分**；区别在 `defName` 与描述首句写明的阶位。
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_Path.xml`
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_Path.xml`

## 2. 玩家可见效果

| 阶位 | 治疗速度 `MedicalTendSpeed` | 治疗质量 `MedicalTendQuality` | 手术速度 `MedicalOperationSpeed` | 手术质量（成功率）`MedicalSurgerySuccessChance` |
|---|---:|---:|---:|---:|
| 阶级9 | +42%（`0.42`） | +21%（`0.21`） | — | — |
| 阶级8 | +53%（`0.53`） | +26%（`0.26`） | +25%（`0.25`） | +13%（`0.13`） |
| 阶级7 | +60%（`0.6`） | +30%（`0.3`） | +42%（`0.42`） | +21%（`0.21`） |

- 四个字段均为 RimWorld 1.7 Core `StatDef`（`Data/Core/Defs/Stats/Stats_Pawns_WorkMedical.xml`），`defaultBaseValue=1`、`PercentZero` 显示，`statOffsets` 加值直接叠加到基础倍率上。
- 关于「手术质量」：1.7 没有单独名为「手术质量」的 StatDef，按本模组既有写法（「编织血肉」`+0.31`、「死境阻截」`+0.25`）使用 `MedicalSurgerySuccessChance`（手术成功率系数，1.7 手术配方的 `successChanceFactorFromSkill` 之外的品质/成功率乘区属性）。已在提案中向玩家说明并获批。
- 无负面效果。每个阶位的 `degreeDatas/li` 中均配置 `<abilities><li>Miles_PathUpgrade</li></abilities>`，授予「道途晋阶」按钮。

### 描述文案（纯道途背景叙事，玩家指定格式）

- 约定：三个特性的 `<description>`（中）与英文 `description`（英）统一为**纯道途背景叙事**，**不手写属性绿字**（`statOffsets` 正常生效，游戏特性提示原生列出属性修正）。
- 因为三个特性 label 都叫「医师」，描述首句明确写出当前阶位（`阶级9` / `阶级8` / `阶级7`），方便玩家在角色面板上区分。
- 完整文案：

| 阶位 | 中文 `<description>` | 英文 `description`（DefInjected） |
|---|---|---|
| 阶级9 | `{PAWN_nameDef}觉醒了医师道途，踏上行医之道的阶级9。这是一条以救死扶伤为信念的医道：精研医理，洞悉皮肉筋骨之理，在生死边缘与时间角力。行走此道之人，越是命悬一线，双手越是沉稳精准。` | `{PAWN_nameDef} has awakened to the Physician's Path and stepped onto Rank 9 of the healer's way. It is the way of healing and saving lives: mastering medical lore, knowing flesh and bone, and contending with death itself at the very brink. Those who walk this path find their hands steadiest and their touch surest when a life hangs in the balance.` |
| 阶级8 | `{PAWN_nameDef}在医师道途上精进修行，登临阶级8。医者之道于身心间愈发圆融：辨伤识症愈加敏锐，敷药包扎行云流水，执刀行术亦初窥堂奥，能在生死一线间稳稳护住伤者的生机。` | `{PAWN_nameDef} has trained diligently along the Physician's Path and attained Rank 8. The healer's way grows ever more harmonious in body and mind: reading wounds and diagnosing ills grows keener, dressing and bandaging flows like water, and the surgeon's craft begins to reveal its depths, holding fast to a patient's flickering life at the brink of death.` |
| 阶级7 | `{PAWN_nameDef}在医师道途上更进一重，登临阶级7。救死扶伤已非技艺而成本能，望闻问切皆随心而动。无论是争分夺秒的急救还是凶险复杂的手术，其双手始终稳如磐石，屡屡将濒死之人从鬼门关前唤回。` | `{PAWN_nameDef} has advanced yet further along the Physician's Path and attained Rank 7. Healing and saving lives is no longer mere technique but instinct; diagnosis and remedy come naturally with every thought. Whether racing against time in emergency care or facing perilous, complex surgery, {PAWN_possessive} hands remain steady as stone, time and again calling the dying back from death's door.` |

## 3. 道途晋阶机制（玩家确认的设计）

### 3.1 玩家可见规则

- **触发方式**：持有医师系列任一阶位时，小人的能力栏出现「道途晋阶」按钮（`Miles_PathUpgrade`，中文 label `道途晋阶` / 英文 `Path Advance`）。按钮右上角小字显示下一跳阶位（`9→8` / `8→7` / 英文 `9->8` 等）；未征召与征召状态均显示（`displayGizmoWhileUndrafted=true`、`disableGizmoWhileUndrafted=false`、`showWhenDrafted` 默认 true）。
- **按钮悬停提示**：显示当前阶位（如 `当前阶位：阶级9`）、晋阶目标（如 `晋阶目标：阶级8`）、两者完整的属性修正列表（直接读取 `TraitDegreeData.statOffsets` / `statFactors` 的原生格式化字符串，避免差值浮点误差），以及「晋阶将自动移除该角色已持有的同系列旧阶位特性，仅保留新阶位特性」的说明。
- **消耗与冷却**：暂无技能等级要求、无物品消耗、无冷却时间（`cooldownTicksRange` 不配置），不走原版咏唱/Job/目标选择流程。
- **确认对话框**：点击可用按钮后弹出确认框（`Dialog_MessageBox.CreateConfirmation`），标题「道途晋阶确认」，正文列出当前阶位与目标阶位及各自属性、替换规则提示；点确认才执行，取消不做任何改动。
- **执行替换**：先移除该小人当前持有的**所有**同链特性（遍历 `chain` 命中的全部 `Trait`），再授予下一阶 `TraitDef`（`degree=0`，`GainTrait(..., suppressConflicts: false)`），最后确保晋阶能力仍持有。同时发出：
  - 左上角正面消息（`MessageTypeDefOf.PositiveEvent`，可点击跳转到该小人）：`{角色名} 的道途晋阶成功：{旧阶} → {新阶}。`
  - 小人当前位置播放光效（Core `FleckDef` `SparkFlash`）、道途色 `#8FE8FF` 浮动文字（`晋阶 · 阶级8`）与音效（Core `SoundDef` `RitualConclusion_Positive`）。
  - 不弹信件（Letter）、不附加心情 Buff。
- **链顶（当前为阶级7）**：按钮保留可见但**禁用**，悬停原因显示 `已臻至当前道途巅峰（阶级7）`（英文 `Already at the pinnacle of this Path (Rank 7).`），右上角小字隐藏；悬停提示列出当前阶位属性与巅峰说明。
- **异常与边界处理**：
  - 若小人不再持有链上任何特性（例如外部 mod/编辑器移除了特性后能力因缓存暂时残留），按钮禁用，原因 `未持有该道途的特性，无法晋阶。`。
  - 若外部手段同时给了多个阶位：内部以 `chain` 列表中**索引最大（最高阶）**的已持有阶位作为当前阶位，晋阶到它的下一阶；执行时会移除全部已持有的同链阶位，因此不会与低阶叠加。
  - 确认对话框打开期间若特性被外部改变，点击确认时会重新调用 `CanUpgrade` 校验；不满足条件则只发左上角拒绝提示（`RejectInput`），不执行替换。
  - 小人倒地/无行动能力/死亡等状态沿用原版 `Ability.GizmoDisabled` 的禁用规则。
  - `Ability` 实例在移除旧阶特性时会被原版 `TraitSet.RemoveTrait` 连带移除其 `CurrentData.abilities`；由于代码先移除全部旧阶、再授予新阶，并随后调用幂等的 `pawn.abilities.GainAbility(abilityDef)`，晋阶按钮会被干净地重建（新的 `Ability` 实例与新的 Gizmo，不会残留旧 tooltip 缓存），且不会重复添加。

### 3.2 实现结构与文件

- **XML 链配置（数据驱动，后续其他道途可直接复用 C#）**：
  - `1.7/Defs/AbilityDefs/Miles_AbilityDefs_PathUpgrade.xml` 定义 `AbilityDef` `Miles_PathUpgrade`：
    - `gizmoClass` = `Command_MilesPathUpgrade`
    - `<comps><li Class="CompProperties_MilesPathUpgrade">` 内含 `<chain>`（按从低到高顺序列出 `trait`（`TraitDef` 引用，由 XML 跨引用加载器解析）与显示用 `rank`（9/8/7），`degree` 默认 0）、`upgradeSound`（`RitualConclusion_Positive`）、`upgradeFleck`（`SparkFlash`）、`fleckScale`（2.5）。全部为 Core 引用，不依赖 DLC。
    - `verbProperties`：`Verb_CastAbility`、`warmupTime 0`、`drawAimPie false`、`targetable false`、`canTargetSelf true`、`violent false`；仅作占位满足原版结构，实际点击在 `ProcessInput` 中直接处理、从不排队施法 Job。
  - 三个 Physician `TraitDef` 的 `degreeDatas/li` 各加 `<abilities><li>Miles_PathUpgrade</li></abilities>`；`label`、`description`、`statOffsets` 均未改动。
- **C#（`Source/MilesPathUpgrade.cs`，新增，编入 `1.7/Assemblies/MilesTraits.dll`）**：
  - 全局命名空间（供 XML `Class="..."` / `<gizmoClass>` 按名解析，与项目其他能力组件一致）：
    - `MilesPathUpgradeStage`（`trait` / `rank` / `degree` 普通字段容器）
    - `CompProperties_MilesPathUpgrade : AbilityCompProperties`（构造器设 `compClass = typeof(CompAbility_MilesPathUpgrade)`）
    - `CompAbility_MilesPathUpgrade : AbilityComp`（override `GizmoDisabled(out string reason)`）
    - `Command_MilesPathUpgrade : Command_Ability`（`ctor(Ability, Pawn)`；override `Label` / `TopRightLabel` / `Tooltip` / `DisabledCheck()` / `ProcessInput(Event)`，`ProcessInput` 不调用 `base`）
  - 逻辑辅助类 `MilesPathUpgradeLogic`（`internal static`）：链状态查找、`CanUpgrade` 判定、tooltip/确认文本构建、`ExecuteUpgrade`（重校验 → 移除全部已持有链特性 → 授予下一阶 → `GainAbility` 兜底 → 消息/光效/浮动字/音效）。
  - **UI 缓存（2026-12-30 性能优化）**：`GizmoDisabled` / `TopRightLabel` / `Tooltip` 都会被 UI **逐帧**读取，而重建它们意味着每次都遍历特性列表并格式化多个字符串（`Translate` + `string.Format` + `StringBuilder`）。因此这三者改为走**按小人缓存**（`ConditionalWeakTable<Pawn, UiCache>`，小人死亡后自动回收）：
    - 缓存内容：链状态（`currentIndex` + 已持有链特性列表）、`CanUpgrade` 与原因、右上角标签、tooltip 文本；
    - 刷新节奏：**最多每 60 tick（1 秒）**一次，或游戏 tick 未推进时复用旧值；
    - `OpenConfirmDialog` 与 `ExecuteUpgrade` 会**强制刷新**（`forceRefresh`），所以"确认期间特性被改动"仍然会被重新校验，不会连跳两阶；
    - 效果：稳态下这三个入口从"每帧重建字符串"降为"每秒一次"，UI 帧开销显著下降，玩家可见行为不变（最多 1 秒的状态延迟）。
  - 未新增 Harmony Patch：能力授予/撤销沿用原版 `TraitSet.GainTrait` / `TraitSet.RemoveTrait` 与已有的 `Harmony_TraitAbilities.cs`（该文件的 Postfix 仅做幂等 `GrantAbilitiesForAllTraits` 和编辑器同步，先移除后授予的顺序下完全安全）。
- **文本与本地化**：
  - 中文：`Miles_AbilityDefs_PathUpgrade.xml` 原生 `<label>`/`<description>`；`Languages/ChineseSimplified/Keyed/Miles_PathUpgrade.xml`（16 个键）。
  - 英文：`Languages/English/DefInjected/AbilityDefs/Miles_PathUpgrade.xml`（`Miles_PathUpgrade.label` / `.description`）；`Languages/English/Keyed/Miles_PathUpgrade.xml`（同名 16 键，占位符序号一致）。
  - C# 中所有玩家可见字符串均通过 `.Translate()` 读取 Keyed，无硬编码中英文案。

## 4. 兼容性与约束

- `commonality=0` → 不会出现在随机生成的殖民者/袭击者的特性池中；需要通过事件、剧本、任务或角色编辑器授予。
- **阶位之间不写 `conflictingTraits`（玩家确认保留）**：
  - 内置「道途晋阶」按钮负责正常升阶，升阶时自动移除同链旧阶位，只保留新阶位（正常运行下小人只持有一个阶位）。
  - 外部 mod / 角色编辑器直接写入多个阶位时，游戏不会通过 `conflictingTraits` 阻止并存；此时三者 `statOffsets` 仍按原版叠加规则计算（治疗速度 offset 合计 `+1.55`、治疗质量 `+0.77`、手术速度 `+0.67`、手术成功率 `+0.34`），玩家再点一次「道途晋阶」即可收束为单一更高阶位。
- **外部引用 `defName` 的注意事项**：晋阶会把 `Miles_Path_Physician` 替换为 `Miles_Path_Physician8`（再替换为 `Miles_Path_Physician7`）。若其他 mod 或事件检查精确的旧 `TraitDef`（例如 `HasTrait(Miles_Path_Physician)` 或特定 `ThoughtWorker`/`SkillGiver` 精确匹配），升阶后将不再匹配旧 `defName`；本模组自身没有任何逻辑依赖这三个 `defName` 固定不变（晋阶链通过 XML `chain` 列表识别）。
- 与其他医疗特性不互斥、可叠加（以升阶后只保留单阶计算）：
  - 与「奇迹医师」（`Miles_EX_MiracleDoctor`，治疗速度 +30% / 治疗质量 +30%）：
    - 阶级9 + 奇迹医师：治疗速度 offset 合计 `+0.72`（+72%）、治疗质量 `+0.51`（+51%）。
    - 阶级8 + 奇迹医师：治疗速度 `+0.83`、治疗质量 `+0.56`、手术速度 `+0.25`、手术成功率 `+0.13`。
    - 阶级7 + 奇迹医师：治疗速度 `+0.90`、治疗质量 `+0.60`、手术速度 `+0.42`、手术成功率 `+0.21`。
  - 与「无影灯下」（`Miles_S_ShadowlessLamp`，治疗速度 +50% / 手术速度 +25%）同样叠加。
- 无 `MayRequire`，不依赖 DLC；特效与音效只引用 Core `SparkFlash` 与 `RitualConclusion_Positive`。
- 目标框架 `.NET 10`（`net10.0`），`Assembly-CSharp` 等引用均 `Private=false`；编译产物 `TargetFramework(.NETCoreApp,Version=v10.0)`，程序集引用表与旧版一致（`System.Runtime 10.0.0.0`、`Assembly-CSharp 1.7.9846.31964`、`System.Collections 10.0.0.0`、`0Harmony 3.0.0.0`、`UnityStubs 1.0.0.0`）。

## 5. 验证

- [x] XML 语法解析通过（`1.7/`、`Languages/`、`About/` 共 50 个 XML 文件 0 错误）；TraitDef 总数仍为 22 个。
- [x] 中英文 key 一一对应，`label` 颜色标签配对，`description` 无手写绿字；EN DefInjected 无缺失/孤儿键。
- [x] 全部 `statOffsets` 字段名在 RimWorld 1.7 Core `StatDef` 中存在且数值符合上表；三个 Physician 阶位均无 `conflictingTraits`，均含 `<abilities><li>Miles_PathUpgrade</li></abilities>`。
- [x] `chain` 三个 `trait` 引用均指向存在的 `TraitDef`；`upgradeSound`（`RitualConclusion_Positive`）与 `upgradeFleck`（`SparkFlash`）在 1.7 Core XML 中存在。
- [x] C# 编译通过（Roslyn `csc` 对 net10 官方 ref pack `10.0.16` + RimWorld 1.7 程序集编译，0 错误）；`System.Private.CoreLib` 未被误引用；`MetadataLoadContext` 加载全部 28 个类型成功，17 处虚方法 override 签名/基类方法匹配验证通过（`GizmoDisabled(out string)`、`DisabledCheck()`、`ProcessInput(Event)`、`Label`/`Tooltip`/`TopRightLabel` 等）。
- [x] C# 使用的 16 个 `Miles_PathUpgrade_*` Keyed 键在中/英 Keyed 文件中全部存在且无冗余，占位符索引一致。
- [ ] RimWorld 1.7 游戏内验证（本次未运行：实现期间游戏未处于运行状态，未重启加载新 DLL；需重启游戏后实测）：
  - 角色编辑器给小人添加「医师」（阶级9）→ 未征召与征召状态均出现「道途晋阶」按钮，右上角 `9→8`，悬停显示当前/目标阶位及属性。
  - 点击弹出确认框，取消不变化；确认后特性列表只剩阶级8，属性更新为 `+53%/+26%/+25%/+13%`，左上角出现成功消息，人物处出现光效/浮动字/音效，按钮变为 `8→7`。
  - 再次晋阶到阶级7 后按钮仍显示但禁用，悬停原因显示 `已臻至当前道途巅峰（阶级7）`，悬停提示含当前属性。
  - 用角色编辑器同时添加阶级9+阶级8 测试外部叠加情形：按钮右上角显示 `8→7`，点击晋阶后 9 与 8 均被移除、只保留阶级7；若同时添加阶级9+阶级7，因已持有链顶（7）按钮应显示链顶禁用态。用角色编辑器移除特性后能力按钮同步消失。
  - 存档保存/读档后按钮、特性与晋阶状态保持正常；切换英文语言检查英文 UI 文本；检查开发者控制台与 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`）无错误。
