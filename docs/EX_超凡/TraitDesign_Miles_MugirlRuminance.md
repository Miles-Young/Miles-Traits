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
| Core 补丁（追加 `StatPart`） | `1.7/Mugirl/Patches/Miles_MugirlRuminance.xml` |
| 英文翻译 | `1.7/Mugirl/Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_Mugirl.xml` |
| 属性明细 Keyed | `Languages/ChineseSimplified/Keyed/Miles_MugirlRuminance.xml`、`Languages/English/Keyed/Miles_MugirlRuminance.xml`（键 `Miles_StatsReport_MugirlRuminance`） |
| C# | `Source/StatPart_MugirlRuminance.cs` → `MilesTraits.StatPart_MugirlRuminance` |
| 程序集 | `1.7/Assemblies/MilesTraits.dll`（已重编） |

- **条件加载**：上述 Def / 补丁 / 英文翻译全部位于 `1.7/Mugirl/` 目录，而 `LoadFolders.xml` 中为 `<li IfModActive="HAR.MugirlRace">1.7/Mugirl</li>` —— 雪牛娘模组未启用时这些文件**根本不会被加载**，不留任何报错或残留效果（C# 侧用 `DefDatabase<TraitDef>.GetNamedSilentFail` 兜底，取不到即无效果）。
- `MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech"`：冥想效力 `MeditationFocusGain` 只在 Royalty/Biotech 存在，缺少这两个 DLC 时特性整体不加载（保证描述与实际行为一致）。
- 无 `conflictingTraits`、无 `statOffsets`、无 `abilities`、无 Thought/Hediff 载体、无 `skillGains`、无心情副作用。

## 2. 玩家可见效果

```xml
<TraitDef>
  <defName>Miles_EX_MugirlRuminance</defName>
  <commonality>0</commonality>
  <MayRequireAnyOf>Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech</MayRequireAnyOf>
  <degreeDatas>
    <li>
      <label>&lt;color=#FFD700&gt;牛寻思之力&lt;/color&gt;</label>
      <description>（纯背景文案 + 金色【牛寻思】块，见下）</description>
    </li>
  </degreeDatas>
</TraitDef>
```

- 中文描述：
  `{PAWN_nameDef}生来便有一副善于沉思的心肠：同伴在旁低头寻思时，自己的心绪也会随之共振。同伴越多，那份澄明而玄妙的状态便越发深厚。\n\n<color=#FFD700>【牛寻思】\n同一张地图上每有 1 名同样拥有「牛寻思之力」的殖民者（不含自身），心灵敏感度 +100%、冥想效力 +50%。</color>`
- 英文 label：`&lt;color=#FFD700&gt;mugirl ruminance&lt;/color&gt;`
- 英文描述（`Miles_EX_MugirlRuminance.degreeDatas.0.description`）：
  `{PAWN_nameDef} has a mind that readily turns to musing: when kindred spirits nearby ponder in their own way, {PAWN_possessive} thoughts resonate with theirs. The more of them share the map, the deeper that strange clarity settles in.\n\n<color=#FFD700>Mugirl ruminance:\nFor each colonist on the same map who also carries "mugirl ruminance" (not counting {PAWN_pronoun}), psychic sensitivity +100% and meditation psyfocus gain +50%.</color>`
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

人数是动态的（同伴会增减、会跨地图），`TraitDef.statOffsets` / `TraitDegreeData.statOffsets` 是静态值，无法表达「每有一名同伴就多一份」。因此采用本模组「血战·浴血」已验证过的同款做法：**自定义 `StatPart` + XML 补丁把 `StatPart` 挂到 Core StatDef 的 `parts` 上**。

### 3.3 挂载点与结算顺序

- 补丁 `1.7/Mugirl/Patches/Miles_MugirlRuminance.xml` 用两条 `PatchOperationAdd` 把 `MilesTraits.StatPart_MugirlRuminance` 分别挂到 `PsychicSensitivity` 与 `MeditationFocusGain` 上，参数 `perUnitOffset` 分别为 `1` 与 `0.5`：
  - `PsychicSensitivity`：Core 定义中**已有** `<parts>`（`StatPart_GearStatOffset` / `StatPart_GearStatFactor` / `StatPart_SightPsychicSensitivityOffset` / `StatPart_BlindPsychicSensitivityOffset`），故 xpath 为 `/Defs/StatDef[defName="PsychicSensitivity"]/parts`，`<value>` 直接是一条 `<li>`（追加到列表末尾）。
  - `MeditationFocusGain`：Core 定义中**没有** `<parts>` 元素（子节点只有 defName/label/description/category/defaultBaseValue/minValue/showOn*/displayPriorityInCategory/showIfModsLoadedAny），若仍以 `.../parts` 为 xpath 会匹配不到节点并导致 `PatchOperation failed` 报错；因此该条改为 xpath `/Defs/StatDef[defName="MeditationFocusGain"]`，`<value>` 为整段 `<parts><li …/></parts>`，整段挂到 StatDef 下。
  - `PatchOperationAdd.ApplyWorker` 用 `xml.SelectNodes(xpath)` 在 **XmlDocument** 上求值（故 `/Defs/...` 与 `//...` 两种写法均可），匹配不到任何节点时该次操作返回 false，只有在**所有文件都没匹配上**时 `PatchOperation.Complete` 才会打出失败日志。已用离线脚本对 `Data/Core/Defs/Stats/Stats_Pawns_General.xml` 模拟执行本补丁：两条 xpath 各命中 1 个节点，结果为 `PsychicSensitivity.parts` 5 条（含本 `StatPart`）、`MeditationFocusGain` 新增 `parts` 且含本 `StatPart`。
- 1.7 `StatWorker.FinalizeValue` 顺序（IL 实证）：先遍历 `stat.parts` 调用 `part.TransformValue(req, ref val)` → 再走 `postProcessCurve` / `postProcessStatFactors` → 最后 `Mathf.Clamp(val, stat.minValue, stat.maxValue)`。因此**加算发生在数值钳制之前**，不会被 `minValue` 截断；两个目标 StatDef 都没有 `postProcessStatFactors`，不存在二次乘算。
- 缓存：`StatWorker.GetValue(thing, applyPostProcess, cacheStaleAfterTicks = -1)` 在 `cacheStaleAfterTicks == -1` 时**不读也不写**临时缓存，而小人属性面板与 `GetStatValue` 默认走的正是这条路径，因此同伴增减会**即时**反映到属性值与说明行（与「浴血」同一结论）。

### 3.4 计数口径

- 计数源：1.7 的 `Map` 已把小人列表收进 `Map.mapPawns`（`MapPawns.FreeColonists` = `FreeHumanlikesOfFaction(Faction.OfPlayer)`），1.7 不再有 `Map.listerColonists`。
- 口径：取 `map.mapPawns.FreeColonists`（该地图上的玩家派系**自由殖民者**），过滤掉死亡者与**自身**，再按 `HasTrait(Miles_EX_MugirlRuminance)` 计数。囚犯与访客不计入。
- 自身不算（玩家原始设定），故 1 人持有时加成来自「另外的持有者」。

### 3.5 数值示例（雪牛娘自身种族加成之外）

| 同图其他持有者人数 | 心灵敏感度 | 冥想效力 |
|---:|---:|---:|
| 0 | 100%（种族基础 1） | 0.5 /天 |
| 1 | 200% | 1.0 /天 |
| 2 | 300% | 1.5 /天 |
| 3 | 400% | 2.0 /天 |

## 4. 兼容性与风险

- **模组依赖**：硬依赖为零 —— `HAR.MugirlRace` 未安装时相关文件不加载；`Royalty`/`Biotech` 缺失时特性不加载。`About.xml` 无需新增 `modDependencies`。
- **存档兼容**：纯新增 Def（`commonality=0`，不会出现在随机池），旧存档不受影响；`StatPart` 无自身存档状态（每次读属性时按当前人数重算），不会出现「读档后残留旧数值」。
- **叠加**：`PsychicSensitivity` / `MeditationFocusGain` 的加算与其他来源（服装、基因、种族）线性叠加，`PsychicSensitivity` 无上限；`MeditationFocusGain` 无上限（`minValue=0`）。其他模组若也 patch 同一 `parts` 列表，双方 `StatPart` 依次执行，互不干扰。
- **性能**：`StatPart` 对**不持有本特性**的小人是一次空引用判断后立即返回；只有持有者才会遍历同图殖民者列表（通常个位数到十几人），且默认路径不走缓存。
- **压制**：特性被压制（`Trait.Suppressed`）时 `TraitSet.HasTrait` 返回 false，被动立即失效。
- **文件保护**：未触碰既有 `Miles_TraitDefs_EX.xml`、`LoadFolders.xml` 既有条目、雪牛娘模组本身任何文件；雪牛娘模组的 Def 一律只读参考，不做修改。

## 5. 验证计划与结果

### 已完成的离线验证（2026-12-30）

- [x] 雪牛娘模组核查（`D:\SteamLibrary\steamapps\workshop\content\294100\3578882219`）：`About.xml` 的 `packageId = HAR.MugirlRace`；种族 Def `defName = Mugirl`，`<statBases>` 含 `PsychicSensitivity 1`（注释「心灵敏感度」）；`LoadFolders.xml` 使用 `IfModActive` 条件目录机制。
- [x] 1.7 `Assembly-CSharp.dll` IL/元数据核查：`Verse.Hediff`/`StatWorker` 的 `FinalizeValue` 中 `parts` → `TransformValue` → 钳制的先后顺序；`StatWorker.GetValue` 的 `cacheStaleAfterTicks == -1` 不缓存分支；`Verse.MapPawns.FreeColonists` / `Map.mapPawns` 成员；`StatPart.TransformValue(StatRequest, ref float)` 与 `ExplanationPart(StatRequest)` 签名；`TraitSet.HasTrait` 对 `Suppressed` 的处理。
- [x] Core XML 核查：`PsychicSensitivity`（base 1、无上限、`PercentZero`）、`MeditationFocusGain`（base 0.5/天、`MayRequireAnyOf` Royalty/Biotech、`showIfModsLoadedAny` Biotech）。
- [x] C# 离线编译通过：NuGet `Microsoft.NETCore.App.Ref` 10.0.0（`ref\net10.0`，167 个引用程序集）+ RimWorld 根目录 `Assembly-CSharp.dll`/`UnityStubs.dll`/`Waylith.dll`/`Waylith.UnityCompat.dll` + workshop `2009463077/1.7/Assemblies/0Harmony.dll`，SDK 6.0.424 的 `csc.dll`（`/nostdlib+ /target:library /optimize+ /langversion:10.0 /nullable:disable`），退出码 `0`，仅 `CS1701`（0Harmony 的 `System.Runtime` 8.0→10.0）警告；输出部署到 `1.7/Assemblies/MilesTraits.dll`（30208 字节）。
- [x] 新 DLL 元数据核验：`MilesTraits.StatPart_MugirlRuminance` 存在，且既有类型（`StatPart_BathInBlood`、`PassiveTraitHediffExtension`、`Patch_BountifulHand`、`CompAbilityEffect_*` 等）全部保留，无类型丢失。
- [x] XML 语法校验：全工作区 XML 解析 0 错误。
- [x] 补丁离线模拟执行：对 `Data/Core/Defs/Stats/Stats_Pawns_General.xml` 按 `PatchOperationAdd` 的实现（`xml.SelectNodes(xpath)` + `AppendChild(ImportNode)`）逐条模拟，两条 xpath 各命中 1 个节点，`PsychicSensitivity` 的 `parts` 由 4 条变 5 条、`MeditationFocusGain` 新增 `parts` 且各含 1 条 `StatPart_MugirlRuminance`（`perUnitOffset` 分别为 1 / 0.5）。

### 待游戏内实测（按玩家要求本次未运行游戏，保持未勾选）

- [ ] 启用雪牛娘模组 + `Miles' Traits`，检查开发者控制台与 `Player.log` 无报错/警告（尤其无补丁失败、无未知 StatDef、无 DefInjected 报错）：
  - 角色编辑器可搜索到金色「牛寻思之力」（英文 `mugirl ruminance`），描述含金色【牛寻思】块，特性提示无绿字；
  - 只有 1 名持有者时：其心灵敏感度 200%、冥想效力 1.0 /天；再加入第 2 名持有者后，双方立即变为 300%、1.5 /天（属性面板与明细说明同步）；
  - 持有者离开该地图（或死亡）后，另一人的加成立即回到 200%、1.0 /天；
  - 压制该特性后加成立即消失；
  - 卸载雪牛娘模组后：本特性不出现在角色编辑器，无补丁报错，核心属性恢复原值；
  - 未安装 Royalty/Biotech 时：角色编辑器中不出现本特性，且无 XML 报错。
