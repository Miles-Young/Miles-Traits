# 特性设计文档：Miles_EX_MugirlRuminance（牛寻思之力）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（`Assembly-CSharp.dll` 文件版本 `1.7.9846.31964` 已核实）。
- **档位**：超凡（EX），`commonality = 0`（**不参与随机抽取**，只能由玩家 / 事件 / 模组手动给予）。
- **联动模组**：雪牛娘 `Mugirl Race`（`packageId = HAR.MugirlRace`，工作坊 `3578882219`）。本特性为**雪牛娘专属**。
- **意象与玩法定位**：「牛寻思之力」——雪牛娘低头沉思时心绪彼此共振，同伴越多，自己的感知与冥想便越发通透；把「 herd 共鸣」变成可量化的增益。
- **英文名**：`mugirl ruminance`（按玩家指示以 `Mugirl` 为词根；沿用 EX/S 档小写 label 惯例）。
- **档位颜色**：超凡（EX）专属金色 `#FFD700`（写在 `label` 的 `<color>` 标签中，XML 转义为 `&lt;color=#FFD700&gt;`）。
- **玩家拍板记录（2026-12-30）**：
  1. **数值口径 = A（百分点加算）**：每名同伴 心灵敏感度 `+1.0`（100 个百分点）、冥想效力 `+0.5`（50 个百分点/天）。
  2. **加成只给自己**：按「同图同伴数」加成给持有者本人。
  3. **形态 = 常驻被动**（原设想的主动技能「牛寻思」改为常驻被动，名称保留为被动块标题）。
  4. **归属**：`commonality = 0`，不进随机池。
  5. **命名**：英文以 `Mugirl` 为词根。
  6. 「先不写自带」：不在数值里额外叠加雪牛娘种族自带的 `PsychicSensitivity +1`（种族加成照旧由种族 Def 提供，本特性只按同伴数结算）。

## 1. Def 信息与文件清单

| 用途 | 路径 |
|---|---|
| 特性 Def | `1.7/Mugirl/Defs/TraitDefs/Miles_TraitDefs_Mugirl.xml` → `Miles_EX_MugirlRuminance` |
| 被动载体 Hediff | `1.7/Mugirl/Defs/HediffDefs/Miles_HediffDefs_Mugirl.xml` → `Miles_CattleThought` |
| 英文翻译 | `1.7/Mugirl/Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_Mugirl.xml`、`1.7/Mugirl/Languages/English/DefInjected/HediffDefs/Miles_HediffDefs_Mugirl.xml` |
| 联动基因（Biotech） | `1.7/MugirlBiotech/Defs/GeneDefs/Miles_GeneDefs_Mugirl.xml` → `Miles_MugirlGreatRuminance`（雪牛大寻思） |
| 基因英文翻译 | `1.7/MugirlBiotech/Languages/English/DefInjected/GeneDef/Miles_GeneDefs_Mugirl.xml` |
| 基因接入原模组异种型的补丁 | `1.7/MugirlBiotech/Patches/Miles_MugirlGreatRuminance.xml` |
| 属性明细 Keyed | `Languages/ChineseSimplified/Keyed/Miles_MugirlRuminance.xml`、`Languages/English/Keyed/Miles_MugirlRuminance.xml`（键 `Miles_CattleThought_Companions`） |
| C# | `Source/Hediff_MugirlRuminance.cs` → `MilesTraits.MilesHediff_CattleThought`、`MilesTraits.HediffComp_CattleThoughtSync`、`MilesTraits.MilesMugirlRuminanceUtility` |
| 程序集 | `1.7/Assemblies/MilesTraits.dll`（已重编；本次新增基因**无需重编**） |

- **条件加载（两段）**：
  - `1.7/Mugirl/` —— `<li IfModActive="HAR.MugirlRace">1.7/Mugirl</li>`：特性、被动 Hediff、英文翻译。雪牛娘模组未启用时**根本不会被加载**（C# 侧用 `DefDatabase<TraitDef>.GetNamedSilentFail` 兜底，取不到即无效果）。
  - `1.7/MugirlBiotech/` —— `<li IfModActiveAll="HAR.MugirlRace,ludeon.rimworld.biotech">1.7/MugirlBiotech</li>`：联动基因、基因英文翻译、接入原模组异种型的补丁。**两个前提都满足时才会加载**，因此补丁执行时 `Mugirl_Xenotype` 必然存在（不会产生 "Patch operation failed" 噪音）。
- `MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech"`（**Def 元素上的属性形式**）：冥想效力 `MeditationFocusGain` 只在 Royalty/Biotech 存在，缺少这两个 DLC 时特性整体不加载（保证描述与实际行为一致）。
- 无 `conflictingTraits`、无 `statOffsets`、无 `abilities`、无 Thought/Hediff 载体、无 `skillGains`、无心情副作用。

## 2. 玩家可见效果

```xml
<TraitDef MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech">
  <defName>Miles_EX_MugirlRuminance</defName>
  <commonality>0</commonality>
  <degreeDatas>
    <li>
      <label>&lt;color=#FFD700&gt;牛寻思之力&lt;/color&gt;</label>
      <description>（纯背景文案 + 金色【牛寻思】块，见下）</description>
    </li>
  </degreeDatas>
  <modExtensions>
    <li Class="MilesTraits.PassiveTraitHediffExtension">
      <hediff>Miles_CattleThought</hediff>
    </li>
  </modExtensions>
</TraitDef>
```

- 中文描述：
  `{PAWN_nameDef}生来便有一副善于沉思的心肠：身边的牛寻思越多，这份「俺寻思」便越容易成真。念头叠成信念，信念一足，现实自会顺着这份念头拧过去——别问原理，问就是寻思到位了。\n\n<color=#FFD700>【牛寻思】\n同一张地图上每有 1 名同样拥有「牛寻思之力」的殖民者（不含自身），心灵敏感度 +100%、冥想效力 +50%。</color>`
- 英文 label：`&lt;color=#FFD700&gt;mugirl ruminance&lt;/color&gt;`
- 英文描述（`Miles_EX_MugirlRuminance.degreeDatas.0.description`）：
  `{PAWN_nameDef} has a mind that readily turns to musing: the more kindred spirits share the map, the more their shared conviction bends reality. Don't ask how it works — think it hard enough, and it holds.\n\n<color=#FFD700>Mugirl ruminance:\nFor each colonist on the same map who also carries "mugirl ruminance" (not counting {PAWN_pronoun}), psychic sensitivity +100% and meditation psyfocus gain +50%.</color>`
- **文案梗来源（玩家指定）**：借用中文互联网「俺寻思之力」梗（源自《战锤40K》兽人 WAAAGH! 集体灵能场：兽人集体相信某事能成，现实就向那个方向扭曲）。设定气质为「别问原理，问就是信念到位了」，与机制「同伴越多 → 念越强 → 现实越让路」完全对应；机制描述与数值一字未改。
- **描述约定**：EX 档沿用「背景叙事 + 金色被动说明块」写法；本特性没有任何 `statOffsets`，因此特性提示中不会出现任何绿字（加成全部来自 `StatPart`，在属性面板的「心灵敏感度 / 冥想效力」条目中体现，并在属性明细里附「牛寻思（N 名同伴）」说明行）。
- 属性明细 Keyed：中文 `牛寻思 ({0} 名同伴): {1}`、英文 `Mugirl ruminance ({0} companions): {1}`。

## 3. 1.7 机制核查结论（均按 IL / Core XML 实证）

### 3.1 两个目标 StatDef

| 玩家称呼 | StatDef | 1.7 定义 | 基础值 | 约束 |
|---|---|---|---|---|
| 心灵敏感度 | `PsychicSensitivity` | Core `Stats_Pawns_General.xml` | `defaultBaseValue=1` | `minValue=0`、**无 maxValue**、`PercentZero`、类别 `PawnResistances`；`parts` 含 `StatPart_GearStatOffset` / `StatPart_GearStatFactor` / `StatPart_SightPsychicSensitivityOffset` / `StatPart_BlindPsychicSensitivityOffset` |
| 冥想效力 | `MeditationFocusGain` | Core `Stats_Pawns_General.xml` | `defaultBaseValue=0.5`（/天） | `minValue=0`、`MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech"`、`showIfModsLoadedAny` = Biotech、`formatString "{0} / day"`、`PercentZero`、类别 `PawnPsyfocus` |

- 雪牛娘种族自身在 `Mugirl_Race.xml` 的 `<statBases>` 中已带 `PsychicSensitivity 1`（模组注释即「心灵敏感度」），本特性**不重复叠加**该种族加成（玩家拍板「先不写自带」）。
- `PsychicSensitivity` 的官方描述明确：敏感度越高，**负面**精神效果越痛、灵能上限也越高 —— 这是该数值向上叠加以来的固有风险，玩家已知悉。

### 3.2 加成为什么不能写 `statOffsets`

人数是动态的（同伴会增减、会跨地图），`TraitDef.statOffsets` / `TraitDegreeData.statOffsets` 是静态值，无法表达「每有一名同伴就多一份」。

**最终采用「可见被动 Hediff」承载（玩家要求像「解语」一样常驻显示在健康面板）**：Hediff 的 `severity` 就是同伴人数，stage 的 `statOffsets` 由原生 `multiplyStatChangesBySeverity` 按 severity 线性缩放 —— 这样**数值与显示只有一个来源**，不需要再向 Core StatDef 挂 `StatPart`，也不用打补丁。

### 3.3 载体 Hediff 与结算路径（1.7 IL 实证）

- `HediffDef` `Miles_CattleThought`：`hediffClass = MilesTraits.MilesHediff_CattleThought`（继承 `HediffWithComps`），`initialSeverity=0`、`minSeverity=0`、`maxSeverity=100`；stage 0：`statOffsets` = `PsychicSensitivity 1` + `MeditationFocusGain 0.5`，`multiplyStatChangesBySeverity=true`。
- **实际属性加成走 Hediff 通路**：`StatWorker.GetValueUnfinalized` 中遍历 `pawn.health.hediffSet.hediffs`，对每个 hediff 取 `CurStage` 并累加 `HediffStatsUtility.GetStatOffsetForSeverity(stat, curStage, pawn, hediff.Severity)`；该函数在 `stage.multiplyStatChangesBySeverity` 为真时把 offset 乘以 severity —— 因此最终加成 = `1.0 × N` / `0.5 × N` ✓。
- **显示同理**：健康面板该行的绿字来自 `HediffStatsUtility.SpecialDisplayStats(stage, instance)`，同样按当前 severity 缩放，所以面板上直接显示「心灵敏感度 +200%」「冥想效力 +100% /天」这类**当前实际值**，而不是每单位数值。
- **severity 的维护**（`HediffComp_CattleThoughtSync`）：
  - `CompPostMake()`：Hediff 刚创建时 `pawn` 已就绪（`HediffMaker.MakeHediff` 先赋 `obj.pawn` 再 `PostMake()`），此��立即把 severity 设为当前同伴数，**首次即正确**；
  - `CompPostTick(ref float severityAdjustment)`：每 30 tick（0.5 s）重算一次同伴数，若与当前 severity 不同则通过 `severityAdjustment` 调整 —— 1.7 `HediffWithComps.PostTick()` 在所有 comp 跑完后统一 `Severity += severityAdjustment`（IL 实证），故加减只走原生通道，属性缓存随之失效；
  - `CompTipStringExtra`：悬停该行时追加「同图同伴：N 名同样拥有「牛寻思之力」的殖民者」（Keyed `Miles_CattleThought_Companions`）。
- **severity 为 0 时不被移除**：`Hediff.ShouldRemove` 在 1.7 是 `virtual`（`Severity <= 0f`），本 Hediff 覆写为 `false`；`Pawn_HealthTracker.HealthTick()` 每 tick 清理 `ShouldRemove` 的 hediff，覆写后本 Hediff 可在 0 名同伴时保留（面板仍显示该行，无绿字），等同伴出现后再由 comp 拉高 severity。特性被移除时由本模组既有的 `PassiveTraitHediff.cs` 同步器摘除该 Hediff。
- **挂载与移除**：特性用 `modExtensions` 的 `PassiveTraitHediffExtension` 声明 `<hediff>Miles_CattleThought</hediff>`，复用既有的「有特性则挂载、无特性则移除」同步器（`TraitSet.RecacheTraits` / `Pawn.ExposeData` / Character Editor 三处钩子），无需新增 Harmony Patch 类。
- `initialSeverity=0` 不影响挂载：`Hediff.PostMake()` 只是 `Severity = Mathf.Max(Severity, def.initialSeverity)`，`HediffSet.AddDirect` 不检查 severity 是否为 0。

### 3.4 计数口径

- 计数源：1.7 的 `Map` 已把小人列表收进 `Map.mapPawns`（`MapPawns.FreeColonists` = `FreeHumanlikesOfFaction(Faction.OfPlayer)`），1.7 不再有 `Map.listerColonists`。
- 口径：取 `map.mapPawns.FreeColonists`（该地图上的玩家派系**自由殖民者**），过滤掉死亡者与**自身**，再按 `HasTrait(Miles_EX_MugirlRuminance)` 计数。囚犯与访客不计入。
- 自身不算（玩家原始设定），故 1 人持有时加成来自「另外的持有者」。
- 特性被压制时 `TraitSet.HasTrait` 返回 false，被动即时失效（同时该 Hediff 会被同步器摘除）。

### 3.5 数值示例（雪牛娘自身种族加成之外）

| 同图其他持有者人数 | 心灵敏感度 | 冥想效力 |
|---:|---:|---:|
| 0 | 100%（种族基础 1） | 0.5 /天 |
| 1 | 200% | 1.0 /天 |
| 2 | 300% | 1.5 /天 |
| 3 | 400% | 2.0 /天 |

### 3.6 联动基因「雪牛大寻思」（`Miles_MugirlGreatRuminance`）

- **背景（玩家指定）**：雪牛娘的专属特性在原模组里就是**由基因提供**的（对照 `Mugirl_Shooting` → `ShootingAccuracy`、`Mugirl_NobelPrize` → `GreatMemory`），因此本模组的联动也按同一模式补一条基因。
- **机制**：`Verse.GeneDef` 有 `forcedTraits`（`List<GeneticTraitData>{ TraitDef def; int degree; }`）→ 基因可**强制授予特性**。本基因的 `forcedTraits` 指向 `Miles_EX_MugirlRuminance`，因此携带该基因者**天生带有「牛寻思之力」**特性。
- **零新增 C#**：`Pawn_GeneTracker` 授予基因时执行 `pawn.story.traits.GainTrait(new Trait(def, degree), suppressConflicts: true)`（并置 `trait.sourceGene = gene`）→ 走 `TraitSet.GainTrait` → `RecacheTraits` → 本模组既有的 `PassiveTraitHediff` 同步器自动挂载被动 Hediff「牛寻思」✓。
- **接入方式（玩家拍板：所有雪牛娘天生自带）**：用 `PatchOperationAdd` 给原模组的 `Mugirl_Xenotype`（定义在原模组 `1.7/Mods/Biotech/Defs/GoldenRaceBioTitle.xml`）的 `<genes>` 列表**追加**一条 `Miles_MugirlGreatRuminance`（12 → 13 条），原模组文件本身不被修改。补丁只在两个前提都满足（雪牛娘模组 + Biotech）时才加载（`IfModActiveAll` 条件目录），因此执行时 `Mugirl_Xenotype` 必然存在。
- **基因参数**：`displayCategory = Psychic`、`displayOrderInCategory = 10`、`biostatMet = -2`（相当于好处）、`biostatCpx = 4`（复杂度）；`iconPath = UI/Mugirl_NobelPrize`（复用原模组「雪牛大葱鸣（记忆）」基因的图标；原模组未启用时本基因不加载，因此不会出现坏图）。
- **玩家拍板**：不另加代价（代价即原生机制——心灵敏感度越高，负面精神效果越痛）；英文名 `mugirl great ruminance`。
- **兼容性**：需要 Biotech DLC（`MayRequire="Ludeon.RimWorld.Biotech"`，写在 **Def 元素属性**上）；未装 Biotech 时整段 `1.7/MugirlBiotech/` 不加载，雪牛娘仍可由事件/角色编辑器手动获得「牛寻思之力」特性。

## 4. 兼容性与风险
- **模组依赖**：硬依赖为零 —— `HAR.MugirlRace` 未安装时相关文件不加载；`Royalty`/`Biotech` 缺失时特性不加载。`About.xml` 无需新增 `modDependencies`。
- **存档兼容**：纯新增 Def（`commonality=0`，不会出现在随机池），旧存档不受影响；被动 Hediff 的 severity 每次由 comp 重算，读档后不会残留旧数值；特性被移除时该 Hediff 会被同步器清除。
- **叠加**：`PsychicSensitivity` / `MeditationFocusGain` 的加算与其他来源（服装、基因、种族）线性叠加，`PsychicSensitivity` 无上限；`MeditationFocusGain` 无上限（`minValue=0`）。
- **性能（2026-12-30 优化）**：
  - 同伴计数不再为每次同步**复制一份 `FreeColonists` 列表**（该列表是 `MapPawns` 的共享缓存，每次访问都会清空重填）；改为按索引遍历并整体 try/catch 包裹，失败时按"本 tick 无变化"处理（不分配、不抛错）。
  - Hediff 悬停提示（`CompTipStringExtra`）不再重新计数 —— **severity 本身就是同伴数**，直接取用（悬停提示是逐帧重建的）。
  - 每 30 tick 才重算一次，且只有持有者才付这个成本；`HasTrait` 是 O(该小人特性数) 的轻量检查。
- **压制**：特性被压制（`Trait.Suppressed`）时 `TraitSet.HasTrait` 返回 false，被动即时失效（同步器同时摘除该 Hediff）。
- **文件保护**：未触碰既有 `Miles_TraitDefs_EX.xml`、`LoadFolders.xml` 既有条目、雪牛娘模组本身任何文件；雪牛娘模组的 Def 一律只读参考，不做修改。

## 5. 验证计划与结果

### 已完成的离线验证（2026-12-30）

- [x] 雪牛娘模组核查（`D:\SteamLibrary\steamapps\workshop\content\294100\3578882219`）：`About.xml` 的 `packageId = HAR.MugirlRace`；种族 Def `defName = Mugirl`，`<statBases>` 含 `PsychicSensitivity 1`（注释「心灵敏感度」）；`LoadFolders.xml` 使用 `IfModActive` 条件目录机制。
- [x] 1.7 `Assembly-CSharp.dll` IL/元数据核查：
  - `StatWorker.GetValueUnfinalized` 遍历 `pawn.health.hediffSet.hediffs` 并累加 `HediffStatsUtility.GetStatOffsetForSeverity(stat, curStage, pawn, hediff.Severity)`（即 Hediff 的 `statOffsets` 走原生属性管线，且受 `multiplyStatChangesBySeverity` 影响）；
  - `HediffStatsUtility.GetStatOffsetForSeverity` / `SpecialDisplayStats` 的 severity 缩放与绿字生成；
  - `Verse.Hediff`：`ShouldRemove` 为 `virtual`（`Severity <= 0f`）、`Severity` setter 只做 `Mathf.Clamp(value, def.minSeverity, def.maxSeverity)`、`PostMake()` 执行 `Severity = Mathf.Max(Severity, def.initialSeverity)`；
  - `Verse.HediffWithComps`：`PostTick()` 调用各 comp 的 `CompPostTick(ref severityAdjustment)` 并在最后统一应用 `severityAdjustment`；`Notify_Spawned()` → comp 的 `Notify_Spawned()`；`PostMake()` → comp 的 `CompPostMake()`；
  - `Verse.Pawn_HealthTracker`：`HealthTick()` 每 tick 调 `Tick()`/`PostTick()` 并清理 `ShouldRemove` 的 hediff；`HealthTickInterval(delta)` → `PostTickInterval` → comp 的 `CompPostTickInterval`；
  - `Verse.HediffSet.AddDirect` 不检查 severity 是否为 0，可正常挂载 `initialSeverity=0` 的 Hediff；
  - `Verse.MapPawns.FreeColonists` / `Map.mapPawns` 成员；`TraitSet.HasTrait` 对 `Suppressed` 的处理。
- [x] Core XML 核查：`PsychicSensitivity`（base 1、无上限、`PercentZero`）、`MeditationFocusGain`（base 0.5/天、`MayRequireAnyOf` Royalty/Biotech、`showIfModsLoadedAny` Biotech）；`HediffStage.multiplyStatChangesBySeverity` 字段存在。
- [x] C# 离线编译通过：NuGet `Microsoft.NETCore.App.Ref` 10.0.0（`ref\net10.0`，167 个引用程序集）+ RimWorld 根目录 `Assembly-CSharp.dll`/`UnityStubs.dll`/`Waylith.dll`/`Waylith.UnityCompat.dll` + workshop `2009463077/1.7/Assemblies/0Harmony.dll`，SDK 6.0.424 的 `csc.dll`（`/nostdlib+ /target:library /optimize+ /langversion:10.0 /nullable:disable`），退出码 `0`，仅 `CS1701`（0Harmony 的 `System.Runtime` 8.0→10.0）警告；输出部署到 `1.7/Assemblies/MilesTraits.dll`（30720 字节）。
- [x] 新 DLL 元数据核验：`MilesTraits.MilesHediff_CattleThought`、`MilesTraits.HediffComp_CattleThoughtSync`、`MilesTraits.MilesMugirlRuminanceUtility` 存在；既有类型（`StatPart_BathInBlood`、`PassiveTraitHediffExtension`、`Patch_BountifulHand`、`CompAbilityEffect_*` 等）全部保留，无类型丢失；旧的 `StatPart_MugirlRuminance` 已按新方案移除。
- [x] XML 语法校验：全工作区 XML 解析 0 错误。
- [x] **游戏内实测发现并修复 2 个 Def 加载错误**（2026-12-30，依据 `Player.log`）：
  1. `<MayRequireAnyOf>` 被误写成 **子元素**（`<MayRequireAnyOf>…</MayRequireAnyOf>`）。1.7 的 `Def` 类**没有**该字段（`Verse.Def` 只有 `defName/label/description/modExtensions` 等），DLC 限制只能写在 **Def 元素的属性**上（`<TraitDef MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech">`）；子元素形式会触发 `XML error: … doesn't correspond to any field in type TraitDef/HediffDef`，且限制完全不生效。已改为属性形式（与仓库里 `Miles_TraitDefs_Anomaly.xml` 的 `<TraitDef MayRequire="Ludeon.RimWorld.Anomaly">` 写法一致）。
  2. `<comps><li Class="MilesTraits.HediffComp_CattleThoughtSync" /></comps>` 写成了 **comp 类**而不是 **comp 属性类**：`HediffDef.comps` 是 `List<HediffCompProperties>`，1.7 报 `The value "MilesTraits.HediffComp_CattleThoughtSync" is not of type "Verse.HediffCompProperties"` 并**直接跳过整个 HediffDef**。已新增 `HediffCompProperties_CattleThoughtSync : HediffCompProperties`（在构造函数里设 `compClass = typeof(HediffComp_CattleThoughtSync)`），XML 改用 `Class="MilesTraits.HediffCompProperties_CattleThoughtSync"`。
  - 连带后果：HediffDef 被跳过 → `Miles_CattleThought` 不存在 → 特性里 `<hediff>Miles_CattleThought</hediff>` 交叉引用失败（`Could not resolve cross-reference`）→ `PassiveTraitHediffExtension.hediff` 为 null → `PassiveTraitHediff.cs` 的 `EnsureCache()` 跳过该配对 → **被动 Hediff 从未挂载**（健康面板没有「牛寻思」行、加成完全不生效）。修复后三处均正常。
  - 附带：新增 `HediffComp.Notify_Spawned` 覆写，小人落地地图时立刻重算同伴数，不必等下一个同步 tick。

### 游戏内实测结果（2026-12-30，玩家确认）

- [x] **Def 加载零报错**：最新 `Player.log`（22:37 那次运行）里没有任何本模组的报错 —— 无 `doesn't correspond to any field`、无 `Could not resolve cross-reference`、无 `Patch operation failed`（日志里剩余 58 条 ERROR 全部来自其他模组：`wowgag.wpp` 的 `StatWorker.GetValue` 缓存补丁与门/job 冲突、`Could not find player faction`）。
- [x] **联动基因「雪牛大寻思」出现在基因列表中**（玩家确认）。
- [x] **雪牛娘天生自带「牛寻思之力」特性**（玩家确认）。
- [x] **健康面板「病症 - 全身」中出现「牛寻思」这一行**（玩家确认）—— 证明基因强制授予特性后，`TraitSet.GainTrait` → `RecacheTraits` → 本模组 `PassiveTraitHediff` 同步器确实挂上了被动 Hediff。

### 待游戏内实测（其余项，玩家确认后逐条勾选）

- [ ] 启用雪牛娘模组 + `Miles' Traits`，检查开发者控制台与 `Player.log` 无报错/警告（尤其无补丁失败、无未知 StatDef、无 DefInjected 报错）：
  - [x] 角色编辑器可搜索到金色「牛寻思之力」（英文 `mugirl ruminance`），描述含金色【牛寻思】块；
  - [ ] 健康面板「病症 - 全身」中出现「牛寻思」一行（**已确认出现**），行内绿字显示当前实际加成（如 1 名同伴时「心灵敏感度 +200%」「冥想效力 +100% /天」），悬停该行显示「同图同伴：N 名」；
  - 只有 1 名持有者时：其心灵敏感度 200%、冥想效力 1.0 /天；再加入第 2 名持有者后，双方在 0.5 s 内变为 300%、1.5 /天；
  - 持有者离开该地图（或死亡）后，另一人的加成立即回到 200%、1.0 /天；
  - 没有同伴时该行仍在但无绿字（severity 0）；
  - 压制该特性后：该行消失、加成立即消失；
  - 卸载雪牛娘模组后：本特性不出现在角色编辑器，无报错，核心属性恢复原值；
  - 未安装 Royalty/Biotech 时：角色编辑器中不出现本特性，且无 XML 报错。
