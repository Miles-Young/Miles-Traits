# 特性设计文档：Miles_S_HeroicMettle（英雄气概）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7。
- **档位**：传奇（S），基准权重 `commonality = 0.05`（沿用 S 档基准权重，参与随机抽取）。
- **意象**：「英雄气概」——越是身陷绝境越能激起不屈豪情，纵使伤痛与剧痛缠身、精神濒临极限，依然保持超乎常人的清醒与坚忍，不向疼痛与绝望低头。
- **英文名**：`heroic mettle`（沿用 S 档与原版英文小写 label 惯例，与 `under the shadowless lamp`、`orchid heart` 一致；`defName` 后缀 `HeroicMettle`）。
- **档位颜色**：传奇（S）专属标签色 **橙色 `#FFA030`**（写在 `label` 的 `<color>` 标签中）。

## 1. Def 信息

- `TraitDef`：
  - `defName`：`Miles_S_HeroicMettle`
  - `commonality`：`0.05`
  - 单阶（degree 0）：
    - `label`：`<color=#FFA030>英雄气概</color>`（EN：`<color=#FFA030>heroic mettle</color>`，XML 中以 `&lt;` / `&gt;` 转义）
  - `<modExtensions>`：挂载 `MilesTraits.PassiveTraitHediffExtension`，`<hediff>Miles_HeroicMettleConsciousness</hediff>`（`Def` 根级字段，`TraitDegreeData` 无 `modExtensions` 字段）。
  - 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`（追加进 S 档合并文件）
  - 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`
- `HediffDef`（被动意识载体）：
  - `defName`：`Miles_HeroicMettleConsciousness`
  - 中文 `<label>`：`英雄气概`、`<description>`：`英雄气概带来的顽强意志：意识 +30%。`
  - 英文：`Languages/English/DefInjected/HediffDefs/Miles_HediffDefs_HeroicMettle.xml`（`label` `heroic mettle`）
  - 文件：`1.7/Defs/HediffDefs/Miles_HediffDefs_HeroicMettle.xml`
- C#：
  - 新增 `Source/PassiveTraitHediff.cs`（`PassiveTraitHediffExtension : DefModExtension` + `MilesPassiveTraitHediffUtility`）
  - 修改 `Source/Harmony_TraitAbilities.cs`（仅在已有补丁方法体内各加一行同步调用，不新增任何 Harmony Patch 类或 Character Editor 反射补丁）
- 无需 Keyed 字符串（C# 不产生任何玩家可见文本）。

## 2. 玩家可见效果

- **意识 +30%**：`Consciousness` `capMods` `offset` `+0.3`（加算 30 个百分点；健康未受伤时由 100% 提升至 130%，基础意识降至 60% 时提升至 90%）。
- **疼痛休克阈值 +15%**：`PainShockThreshold` `statOffsets` `+0.15`（基础 80% → 95%，原生上限 99%）。
- **崩溃临界值 -15%**：`MentalBreakThreshold` `statOffsets` `-0.15`（基础 35% → 20%，原生下限 1%；数值越低越不易精神崩溃）。
- 无负面效果、无主动技能、无心情/思绪效果；不写 `conflictingTraits`（玩家确认，可与原版「软弱」等特性叠加）。

### 描述文案约定

- `<description>`（中）与英文 `description`（英）不手写 `PainShockThreshold`、`MentalBreakThreshold` 对应的属性绿字行（原生 `statOffsets` 会在特性提示中自动列出「疼痛休克阈值 +15%」「崩溃临界值 -15%」）；
- 由于「意识」是 `PawnCapacityDef` 而非 `StatDef`，不会出现在 `statOffsets` 原生属性列表中，因此在纯背景文案末尾保留一句明确的意识效果说明（S 档「特殊效果说明文案保留」约定）：
  - 中文：`{PAWN_nameDef}骨子里流淌着英雄的血脉，越是身陷绝境，越能激起胸中不屈的豪情。纵使伤痛缠身、精神濒临极限，依然能保持超乎常人的清醒与坚忍，绝不轻易向疼痛与绝望低头。意识 +30%。`
  - 英文：`{PAWN_nameDef} has the blood of a hero running through {PAWN_possessive} veins; the more desperate the straits, the fiercer {PAWN_possessive} indomitable spirit burns. Even when racked by wounds and pushed to the brink, {PAWN_pronoun} stays remarkably lucid and steadfast, refusing to yield to pain or despair. Consciousness is increased by 30%.`

## 3. 属性口径与 1.7 机制核查结论

### 为什么意识不能走纯 `statOffsets` XML

- 1.7 程序集核实：`Consciousness` 定义于 `Data/Core/Defs/PawnCapacityDef/PawnCapacity.xml`，是 **`PawnCapacityDef`**（`lethalFlesh=true`、无 `<maxValue>` 上限钳制，面板允许超过 100%），不是 `StatDef`。
- `TraitDef` / `TraitDegreeData` 没有 `hediffs`、`capMods` 字段，`ThoughtStage` 也没有 `capMods` 字段；因此纯 TraitDef XML 无法加意识。
- 不使用 Biotech 基因 `capMods`：原生 `CalculateCapacityLevel` 只在 `ModsConfig.BiotechActive && pawn.genes != null` 时统计基因 `capMods`，否则会产生 DLC 硬依赖。

### 原生意识计算管线（已按 1.7 `Assembly-CSharp.dll` IL 核实）

- `PawnCapacityUtility.CalculateCapacityLevel(HediffSet, PawnCapacityDef, List<CapacityImpactor>, bool forTradePrice)` 为原生唯一计算入口：
  1. 身体能力 worker 基值（健康人 1.0，受意识源器官效率、疼痛、循环/呼吸/血液过滤等影响）；
  2. 遍历 `diffSet.hediffs` 累加各 hediff `CurStage.capMods` 中匹配该 `capacity` 的 `offset` 并乘算 `postFactor`（遍历**不检查** `hediff.Visible`；仅当 `forTradePrice=true` 时跳过 `priceImpact=false` 的项——本 Hediff 已设 `<priceImpact>false</priceImpact>`，故不影响贸易估价）；同理累加基因 `capMods`；
  3. 处理 `setMax` 最小上限、`minValue` 下限与 `RoundedHundredth`（四舍五入到 0.01）；`zeroIfCannotBeAwake` 等原生分支照常生效（昏迷/无法清醒/死亡时原生意识规则不变）。
- 与原版正向意识药物写法一致：GoJuice（`+0.20`）、Luciferium（`+0.10`）、WakeUp（`+0.1`）、NeuralSupercharge（`+0.10`）均使用 `offset` 加算；`postFactor` 主要用于乘算抑制类效果。
- 玩家拍板选择 `offset 0.3`（加算）而非 `postFactor 1.3`（乘算）：重伤导致基础意识下降时仍固定提供 +30 个百分点的抗昏迷收益，最贴合「身陷重伤依然清醒」的设定。
- 缓存：`PawnCapacitiesHandler.GetLevel` 有缓存（`cachedCapacityLevels`），`HediffSet.AddDirect` 与 `Pawn_HealthTracker.RemoveHediff` 都会触发 `HediffSet.DirtyCache()`（内部调用 `pawn.health.capacities.Notify_CapacityLevelsDirty()` 清缓存）。因此**增删该 Hediff 后意识缓存立即失效并按需重算**，无需额外手动清缓存。

### 被动 Hediff 的具体配置（均已对照 1.7 `HediffDef..ctor` / `HediffStage..ctor` / `Hediff.TickInterval` 默认值核实）

- 不设 `<hediffClass>`（默认 `Verse.Hediff`），无 `comps`、无 `statFactors`/`statOffsets`、无 `thought`。
- `<initialSeverity>1</initialSeverity>`、`<minSeverity>0</minSeverity>`、`<maxSeverity>1</maxSeverity>`：severity 恒定在 stage 0 区间，`capMods` 的 `offset` 不随 severity 缩放。
- 显式关闭所有副作用开关（其中 `isBad`、`tendable`、`everCurableByItem` 在 1.7 默认均为 true）：
  - `<isBad>false</isBad>`、`<tendable>false</tendable>`、`<everCurableByItem>false</everCurableByItem>`、`<makesAlert>false</makesAlert>`、`<priceImpact>false</priceImpact>`、`<scenarioCanAdd>false</scenarioCanAdd>`、`<forceRemoveOnResurrection>false</forceRemoveOnResurrection>`；
  - **stage 0 不写 `becomeVisible`**（1.7 `HediffStage.becomeVisible` 默认 `true`）：`Hediff.get_Visible` 在私有 `visible` 字段为 false 时回落到 `CurStage.becomeVisible`，因此该 Hediff **在健康面板可见**，常驻显示于「病症 - 全身」（无身体部位，与「解语」一致），并由 `HediffStatsUtility.SpecialDisplayStats` 把 stage 的 `capMods` 转成 `StatCategoryDefOf.CapacityEffects` 的条目，行内文本为 `GenText.CapitalizeFirst(capacity.GetLabelFor()) + "+30%"`（中文「意识 +30%」，英文「Consciousness +30%」）。`TickInterval` 在 `get_Visible()` 已为 true 时回写 `visible=true`，`ExposeData` 按存档原样读写，故旧存档中 `visible=false` 的实例读档后同样立即可见。仍不可被治疗、不会被治愈机械血清等道具清除、不影响交易价值、不会被情景直接添加、不会在复活时被强制移除。
- 健康面板悬停「意识」明细：原生 `HealthCardUtility.GetPawnCapacityTip` 用 `CalculateCapacityLevel`（非 null `impactors`）收集影响因素，过滤条件只按种族是否显示该能力（`PawnCapacityDef.CanShowOnPawn`），**不按 `hediff.Visible` 过滤**；本 Hediff 对应 `CapacityImpactorHediff.Readable` 输出其 `LabelCap`（「英雄气概」/ `Heroic mettle`）一行，顶部总百分比包含 `+0.3` 的加成。

### 另外两个 StatDef 口径

- `PainShockThreshold`：`defaultBaseValue=0.8`、`minValue=0.01`、`maxValue=0.99`、`PercentZero`。`+0.15` 为百分点加算（80% → 95%），与原版 `Wimp`（`-0.50`）同管线线性叠加。
- `MentalBreakThreshold`：`defaultBaseValue=0.35`、`minValue=0.01`、`maxValue=0.50`、`PercentZero`。`-0.15` 为百分点减算（35% → 20%），与原版 `Nerves`（`-0.18`）、`TooSmart`（`+0.12`）同写法。
- 与原版「软弱」（`Wimp`）叠加时：基础疼痛休克阈值 `0.8 + 0.15 - 0.5 = 0.45`（45%，仍受 1%–99% 原生上下限约束），玩家已确认不设置互斥。

## 4. 实现方式与同步生命周期

### 实现优先级取舍

按 `AGENTS.md` 优先级顺序：`statOffsets` 原生承载两项阈值（纯 XML）；意识无法用原生 TraitDef XML 字段表达，也不依赖 DLC 基因，故采用第 4 档 **`DefModExtension` + 小 C# 同步器 + 原生 `capMods` 管线**；Harmony 不新增补丁类，直接复用本模组 `Harmony_TraitAbilities.cs` 已有的窄补丁。

### `PassiveTraitHediffExtension` 与同步器（`Source/PassiveTraitHediff.cs`）

- `public class PassiveTraitHediffExtension : DefModExtension { public HediffDef hediff; }`：直接声明强类型 `HediffDef` 引用，由游戏 XML 跨引用系统在 Def 加载阶段解析并校验，不做运行时按名字符串查找。
- `MilesPassiveTraitHediffUtility`：
  - `EnsureCache()`：**首次运行时调用时**（非静态构造函数/非 Def 构造路径，符合 `AGENTS.md`）扫描 `DefDatabase<TraitDef>.AllDefsListForReading`，缓存所有带本扩展且 `hediff != null` 的 `(TraitDef, HediffDef)` 对。之后每次同步只遍历这 1 项缓存列表，不做全表扫描。
  - `SyncAllTraits(Pawn pawn)`：空值保护（`pawn`、`story`、`story.traits`、`health`、`hediffSet` 均非空才执行）。
  - `SyncPair`：
    - 判定用 `pawn.story.traits.HasTrait(traitDef)`：已核实 1.7 `TraitSet.HasTrait(TraitDef)` 内部排除 `Suppressed`（被压制）特性，与原版 `statOffsets` 对压制特性的处理口径一致。
    - 持有特性且 `GetFirstHediffOfDef(hediffDef) == null`（默认 `mustBeVisible` 可选参数用默认 false，未标记可见的实例也能查到）→ `pawn.health.AddHediff(hediffDef)`。
    - 未持有特性 → 倒序遍历 `hediffSet.hediffs`，把所有 `def == hediffDef` 的实例经 `pawn.health.RemoveHediff` 移除（顺带清理外部工具可能造成的重复副本）。

### 挂载的现有钩子（全部在 `Source/Harmony_TraitAbilities.cs`）

1. **`Patch_TraitSetRecacheTraits`**（`TraitSet.RecacheTraits` postfix，`GainTrait` / `RemoveTrait` / 非读档流程都会调到）：
   - 保留原有从首个非空 `trait.pawn` 取 `Pawn` 的逻辑，并增加缓存 `FieldInfo`（`AccessTools.Field(typeof(TraitSet), "pawn")`）作为 `allTraits` 为空时的兜底——确保玩家移除的恰好是最后一个特性时也能移除该被动 Hediff。对原能力授予逻辑零行为变化（空列表时 `GrantAbilitiesForAllTraits` 本来就是空操作）。
   - 仅当 `Scribe.mode != LoadSaveMode.LoadingVars` 时调用 `SyncAllTraits(pawn)`：已核实 `Pawn.ExposeData` 中 `story`（IL_026A）先于 `health`（IL_02D2）反序列化，若在 `LoadingVars` 阶段往 `hediffSet` 塞 Hediff，随后 `health.ExposeData` → `HediffSet.ExposeData` 的 `Scribe_Collections.Look("hediffs")` 可能将其覆盖。跳过 `LoadingVars` 即可避免该竞态。
2. **`Patch_PawnExposeData`**（`Pawn.ExposeData` postfix）：当 `Scribe.mode != LoadSaveMode.Saving` 时调用 `SyncAllTraits(__instance)`。此时 `story`（特性）与 `health`（含 `hediffSet.hediffs`）均已反序列化完毕，且 `HediffSet.ExposeData` 末尾已执行 `DirtyCache()`，补挂/移除的结果不会被后续读档步骤覆盖。同步函数幂等（存在则不重复加、不存在则不重复删），因此正常读档时：存档里已有的被动 Hediff 原样保留、缺失则补上、已失去特性的残留 Hediff 则清除。
3. **`MilesCharacterEditorCompat`**（已有 Character Editor `TraitTool.AddTrait` / `TraitTool.RemoveTrait` 反射补丁）：两者回调末尾各加一行 `MilesPassiveTraitHediffUtility.SyncAllTraits(pawn)`，覆盖 CE 直接改 `allTraits` 不走 `RecacheTraits` 的情况。

## 5. 兼容性与约束

- **DLC 依赖**：无。不使用 Biotech 基因字段、不引用异象专属类型；无 `MayRequire`。
- **互斥与叠加**：无 `conflictingTraits`。与原版「软弱」可叠加（见 3 节计算）；与其他 S 档（无影灯下、兰心蕙性）、EX 档、医师道途特性完全兼容（意识与 `statOffsets` 走不同原生管线，互不覆盖）。其他模组若也通过 `capMods` 加意识，原生公式自动加算。
- **外部工具/边界说明**：
  - Character Editor 的「Hediff/健康编辑」列表与健康主面板均可看到这条被动状态（健康主面板中位于「病症 - 全身」，并列出「意识 +30%」）。若玩家在 CE 中手动删除它，下次特性变动或读档时会按「持有特性则必须有此被动」的规则自动恢复；若其他模组绕过特性系统直接清除它，在下一次 `RecacheTraits` 或读档时同样恢复。
  - 不会给无此特性的小人添加 Hediff；旧存档未持有 `Miles_S_HeroicMettle` 的小人不受影响，零迁移成本。
- **玩家可见文本**：全部在 XML（中文内联 + 英文 DefInjected）中，无硬编码 C# 字符串，无需 Keyed 翻译。
- **About.xml**：`supportedVersions` 维持 `1.7` 不变；新增 C# 编译设置沿用 `Source/MilesTraits.csproj`（`Assembly-CSharp` 等引用 `Private="false"`）。

## 6. 验证

已完成的离线验证（2026-12-30）：

- [x] `Assembly-CSharp.dll`（RimWorld 1.7，`Version=1.7.9846.31964`）IL/元数据核查：`Consciousness` 为 `PawnCapacityDef`；`CalculateCapacityLevel` 的 `capMods`/`offset`/`forTradePrice`/`priceImpact`/`minValue`/`RoundedHundredth` 逻辑与不检查 `Visible` 的行为；`AddDirect`/`RemoveHediff`/`DirtyCache` 清能力缓存链路；`Hediff.get_Visible`/`TickInterval`/`HediffDef..ctor`/`HediffStage..ctor` 默认值；`TraitSet.HasTrait` 过滤 `Suppressed`；`Scribe.mode` 类型为 `LoadSaveMode`（`LoadingVars`/`Saving`）；`Pawn.ExposeData` 中 `story` 先于 `health`；`GetPawnCapacityTip` 明细过滤与格式化逻辑。
- [x] C# 编译通过（SDK 6.0.424 的 `csc.dll` + NuGet `Microsoft.NETCore.App.Ref` 10.0.16 `ref/net10.0` 引用包 + RimWorld 根目录 4 个 DLL + workshop `0Harmony.dll`，`csc` 不拷贝引用程序集，输出仅 `MilesTraits.dll`）：**0 错误**，仅既有预期的 CS1701（0Harmony 引用 System.Runtime 8.0 与本程序集 10.0 的标识提示）警告。产物程序集引用表与旧版 DLL 完全一致（`System.Runtime` 10.0.0.0、`Assembly-CSharp`、`System.Collections` 10.0.0.0、`UnityStubs`、`0Harmony`）。
- [x] 新 DLL 已部署至 `1.7/Assemblies/MilesTraits.dll`（SHA-256 与构建产物一致；`1.7/Assemblies/` 目录内只有 `MilesTraits.dll`，未混入 `Assembly-CSharp.dll`/`0Harmony.dll` 等冗余 DLL）。
- [x] XML 语法校验：`1.7/` 与 `Languages/` 下共 51 个 XML 文件全部解析成功（0 错误）。
- [x] XML 字段 schema 校验：按 1.7 元数据逐字段比对 `Def`/`TraitDef`/`TraitDegreeData`/`HediffDef`/`HediffStage`/`PawnCapacityModifier`，新增与修改的 XML 节点字段名 **0 未知字段**；`statOffsets` 两个键均为 Core `StatDef`（`PainShockThreshold`、`MentalBreakThreshold`），`capMods` 的 `capacity` 为 Core `PawnCapacityDef`（`Consciousness`）。
- [x] Def/翻译一致性：`defName` 带 `Miles_` 前缀；`TraitDef` 总数 22 → 23；`modExtensions` 类名 `MilesTraits.PassiveTraitHediffExtension` 与 `hediff` 引用 `Miles_HeroicMettleConsciousness` 匹配实际类型与 Def；中文内联 label/description 与英文 DefInjected label/description 均存在且 label 带 `#FFA030`；C# 无硬编码玩家可见字符串。
- [x] 文档同步：`docs/TraitTiers.md`、`docs/TraitStatistics.md`（23 个）与本文档已同步。
- [x] 「被动 Hediff 改为健康面板可见」（玩家拍板，2026-12-30，纯 XML 改动、无需重编 DLL）：移除 stage 的 `<becomeVisible>false</becomeVisible>`（1.7 `HediffStage.becomeVisible` 默认 `true`）。IL 实证：`Hediff.get_Visible` 在私有 `visible` 字段为 false 时回落到 `CurStage.becomeVisible`；`HealthCardUtility.VisibleHediffs` 按 `Hediff.Visible` 过滤（`<VisibleHediffs>b__0` 调用 `Hediff::get_Visible`）；`HediffStatsUtility.SpecialDisplayStats` 把 `capMods` 转为 `StatCategoryDefOf.CapacityEffects` 条目，文本为 `GenText.CapitalizeFirst(capacity.GetLabelFor()) + "+30%"`（中文「意识 +30%」/ 英文「Consciousness +30%」）。该 Hediff 无身体部位 → 落在「病症 - 全身」，与「解语」一致。副作用核查：整体健康度只统计 `Hediff_Injury`（本 Hediff 非伤病，不影响健康度百分比）；`tendable=false`、`everCurableByItem=false`、`priceImpact=false`、`makesAlert=false` 保持不变。

待游戏内实测（尚未运行游戏验证，保持未勾选）：

- [ ] RimWorld 1.7 游戏内验证（需开启 `Miles' Traits`，检查开发者控制台与 `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log` 无报错/警告）：
  - 角色编辑器可搜索到「英雄气概」（英文模式 `Heroic mettle`），标签为橙色 `#FFA030`，描述不重复列出疼痛休克/崩溃临界绿字（原生属性列表自动显示两项 +15% / -15%）且末尾有「意识 +30%」说明；
  - 健康小人意识面板显示约 `130%`，基础疼痛休克阈值 `80% → 95%`，基础崩溃临界值 `35% → 20%`；
  - 健康面板「病症 - 全身」中出现「英雄气概」一行并列出「意识 +30%」，无警报图标、不可治疗；悬停「意识」明细总百分比正确；
  - 失血/疼痛使基础意识下降时，意识按加算提升（基础 60% → 90%）；角色编辑器添加/移除该特性后意识、疼痛休克阈值、崩溃临界值立即正确变化（不残留 +0.3、不重复叠加）；
  - 移除 pawn 的最后一个特性（清空 `allTraits`）时被动 Hediff 也能被移除；
  - 存档并读档后：持有特性者意识仍为 `130%`（不重复叠加、不丢失），未持有特性者不被错误添加；
  - Character Editor 添加/移除「英雄气概」时效果与被动 Hediff 同步增删；与原版「软弱」叠加时基础疼痛休克阈值为 `45%`。
