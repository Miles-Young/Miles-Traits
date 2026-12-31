# 特性设计文档：编织血肉（Woven Flesh）

> 状态：**v1.1（2026-12-31 重设计描述与被动数值；已批准，XML 解析已验证，待玩家功能实测）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 目标与玩家可见行为

新增一个极稀有特性：**「编织血肉」指该殖民者的医术高明**，落针行刀如同编织般缝合复原伤口血肉，而非其自身躯体像被编织过的活体组织；同时该殖民者自身体质比常人略强。保留主动技能「肢体再生」及原副作用。

| 项目 | 内容 | 数值 / 规则 |
|---|---|---|
| 特性名 | `编织血肉` / `woven flesh` | `defName = Miles_EX_WovenFlesh`，`commonality = 0.01` |
| 被动① | 手术成功率 | `statOffsets MedicalSurgerySuccessChance 0.31`（+31 个百分点） |
| 被动② | 治疗质量 | `statOffsets MedicalTendQuality 0.18`（+18%） |
| 被动③ | 愈合速度 | `statOffsets InjuryHealingFactor 0.17`（+17%） |
| 被动④ | 免疫速度 | `statOffsets ImmunityGainSpeed 0.10`（+10%） |
| 主动技能 | `肢体再生` / `limb regeneration` | `defName = Miles_LimbRegeneration`；**随机**为目标复原**一个**缺失的肢体或器官；射程 9.9 格；冷却 **15 天**（900000 ticks）；不征召可用；AI 不自动施放；**目标不含自己** |
| 释放代价 | 负面状态 `超凡透支` / `overexertion`（**复用** `Miles_Overexertion`） | 施法者，持续 **5 天**；意识 -10%、工作速度 -10% |
| 接受代价 | 负面状态 `新生组织` / `newly grown tissue` | 新增 `Miles_NewlyGrownTissue`，目标持续 **10 天**；休克阈值 -10%（`statOffsets PainShockThreshold -0.10`，更易休克）、移动速度 -25%（`statFactors MoveSpeed 0.75`） |

- **目标校验**（自定义 AbilityComp）：目标是**别的**小人（`targetPawn != caster`）、存活、humanlike，且 `pawn.health.hediffSet.GetMissingPartsCommonAncestors()` 非空（确实缺着部位）；没缺部位时技能不可用（按钮灰掉）。
- **再生实现**：从缺失部位列表里**随机挑一个**，调用 1.7 原版 `Pawn_HealthTracker.RestorePart(record, null, true)`（复原父部位会连带复原其缺失的子部位）。这是原版 `HealthUtility.HealNonPermanentInjuriesAndRestoreLegs` 用的同一套官方 API。
- **代价刷新**：同一角色再次施放时，超凡透支与新生组织都重置为满持续（`MilesHediffUtility.ApplyOrRefresh`）。
- **不包含**：不新增自定义贴图/音效、不新增 Keyed 弹窗文字、不改任何已有 Def 的 defName 或 `About.xml`、不改死境阻截的其它数值。
- **v1.1 变更**：保留主动技能「肢体再生」及其副作用；重写中英文描述为「医术编织」语义，被动数值改为上方 4 条（替换原 `MedicalSurgerySuccessChance 0.10` + `MedicalTendSpeed 0.15`）。

## 2. 实现方案与决策顺序

按 AGENTS.md 的 least-invasive 顺序：

1. **纯 XML 部分**：
   - `TraitDef`：两个 `statOffsets` + `degreeDatas/li/abilities` 声明「肢体再生」（沿用 1.7 原生 `TraitDegreeData.abilities`，由上一轮的授予补丁保证技能一定发到小人手上）。
   - `AbilityDef`：`Verb_CastAbility`、射程 9.9、冷却 900000 ticks、目标参数（`canTargetPawns=true`、`canTargetSelf=false`、`canTargetHumans=true`、动物/机械体/亚人/建筑/物品全 false）。
   - `HediffDef`（`Miles_NewlyGrownTissue`）：`HediffWithComps` + `HediffCompProperties_SeverityPerDay` 的 `-0.1`（`initialSeverity = 1`，`minSeverity = 0`）实现 10 天自然消退；`statOffsets`/`statFactors` 实现休克阈值与移动速度。
2. **自定义 AbilityComp**（随机选部位只能写代码）：
   - `CompProperties_MilesLimbRegeneration : CompProperties_AbilityEffect`（字段 `casterHediff`、`targetHediff`）与 `CompAbilityEffect_MilesLimbRegeneration : CompAbilityEffect`，重写 `CanApplyOn`/`Valid`/`Apply`。
   - ⚠️ **这两个类必须留在全局命名空间**（不能放进 `MilesTraits` 命名空间）：Verse 解析 XML 的 `Class="..."` 时按**完整类型名**查找，带命名空间就找不到（上一轮踩过这个坑，已修正）。
   - 复用一个共用小工具 `MilesHediffUtility.ApplyOrRefresh(pawn, def)`（挂/刷新状态），由本 comp 与「生体复生」的 comp 共用。

### 1.7 API 已核实

`Verse.HediffSet.GetMissingPartsCommonAncestors()`（public，返回 `List<Hediff_MissingPart>`）、`Verse.Pawn_HealthTracker.RestorePart(BodyPartRecord, Hediff, bool)`（public）、`Hediff_MissingPart.Part`（继承自 `Hediff.Part`）、`Pawn_AbilityTracker.GainAbility/RemoveAbility`（public）、StatDef `MedicalSurgerySuccessChance` / `MedicalTendSpeed` / `PainShockThreshold` / `MoveSpeed` 均在 Core。

### 预期变更文件

```text
1.7/Defs/TraitDefs/Miles_TraitDefs_EX.xml                 (新)
1.7/Defs/AbilityDefs/Miles_AbilityDefs_LimbRegeneration.xml      (新)
1.7/Defs/HediffDefs/Miles_HediffDefs_NewlyGrownTissue.xml       (新)
Source/CompAbilityEffect_MilesLimbRegeneration.cs                (新：自定义 AbilityComp)
Source/MilesHediffUtility.cs                                    (新：共用小工具)
Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_EX.xml            (新)
Languages/English/DefInjected/AbilityDefs/Miles_LimbRegeneration.xml     (新)
Languages/English/DefInjected/HediffDefs/Miles_NewlyGrownTissue.xml    (新)
1.7/Assemblies/MilesTraits.dll                                   (重编)
docs/EX_超凡/TraitDesign_Miles_WovenFlesh.md                             (本文档)
```

同时修改：`Source/CompAbilityEffect_MilesBioResurrection.cs`（改用共用工具，去掉重复的 ApplyOrRefresh）。

## 3. 兼容性 / 风险

- **依赖**：仅已有 `brrainz.harmony`；本特性不新增 Harmony 补丁（技能授予沿用上一轮已有的补授补丁）。图标复用 Core 的 `UI/Icons/ThingCategories/Medicine`（与「生体复生」同一张，未验证过其它图标路径是否存在于 1.7 资源里）。
- **冲突面**：新增自定义 `AbilityComp`，不改原版复活/治疗流程；与改写治疗或身体部位逻辑的模组可能需要实测顺序。
- **平衡与语义风险**：
  - 复原部位相当于「白送一条肢体」，冷却 15 天是主要闸门；与「奇迹医师」叠加时治疗收益很高。
  - 活人基本不会有缺失内脏（心/肺/肾被毁会致死），所以实际效果以**肢体**为主；实现按通用逻辑走，不为「器官」写特例。
  - `PainShockThreshold -0.10`（原版 0.8 → 0.70）= 更容易因疼痛休克（原版 `Wimp` 特性用同样的写法）。
- **存档兼容**：无新增持久组件或全局状态；状态由原版 `ExposeData` 存档。

## 4. 文案

**特性 `Miles_EX_WovenFlesh`**
- 中文：`编织血肉` / `{PAWN_nameDef}对血肉与伤口的处理炉火纯青，落针行刀如同编织一般，能将残损的组织严丝合缝地缝合复原。{PAWN_pronoun}本人的体质也比常人更硬朗一些。\n\n<color=#FFD700>【肢体再生】\n（随机再生目标一个缺失的肢体或器官，冷却 15 天）\n - 施法者获得「超凡透支」5 天，被再生者获得「新生组织」10 天</color>\n\n<color=#FF7070> - 新生组织期间：休克阈值 -10%、移动速度 -25%</color>`
- 英文：`woven flesh` / `{PAWN_nameDef} handles flesh and wounds with consummate skill, stitching and weaving damaged tissue back together with needle and blade. {PAWN_pronoun}'s own constitution is a little tougher than most.\n\n<color=#00FF00> - +31% surgery success chance\n - +18% medical tend quality\n - +17% injury healing factor\n - +10% immunity gain speed\n - Active ability: limb regeneration (randomly restore one missing limb or organ of the target; 15-day cooldown)\n - Caster gains overexertion for 5 days; the regenerated pawn gains newly grown tissue for 10 days</color>\n\n<color=#FF7070> - While newly grown tissue is present: -10% pain shock threshold, -25% move speed</color>`

**技能 `Miles_LimbRegeneration`**
- 中文：`肢体再生` / `指定一名仍有肢体或器官缺失的小人，随机为其再生一个缺失部位。施法者将承受「超凡透支」，被再生者将承受「新生组织」。`
- 英文：`limb regeneration` / `Target a pawn that is still missing a limb or an organ and randomly restore one of its missing parts. The caster suffers overexertion and the regenerated pawn suffers newly grown tissue.`

**状态 `Miles_NewlyGrownTissue`**
- 中文：`新生组织` / `新生的组织尚未成熟：休克阈值 -10%，移动速度 -25%，持续 10 天。`
- 英文：`newly grown tissue` / `The newly grown tissue is not settled yet: -10% pain shock threshold, -25% move speed, lasts 10 days.`

## 5. 验证记录（如实汇报）

1. ✅ 编译：`Source/*.cs` 针对 RimWorld 1.7 + 1.7 版 `0Harmony.dll`，**0 错误 0 警告**；`1.7/Assemblies/MilesTraits.dll` 已重编。
2. ✅ DLL 类型名核对：`CompProperties_MilesLimbRegeneration` / `CompAbilityEffect_MilesLimbRegeneration` 在**全局命名空间**，与 XML 的 `Class=` 一致（上一版误放进 `MilesTraits` 命名空间会导致技能 Def 加载失败，已修正）。
3. ✅ 用游戏自带 XML 解析器在真实 1.7 运行时里解析：`Miles_EX_WovenFlesh`（commonality 0.01 / degree 0 / label 编织血肉 / 2 条 statOffsets / abilities → Miles_LimbRegeneration）、`Miles_NewlyGrownTissue`（label / initialSeverity 1 / SeverityPerDay -0.1）均正常；两个 AbilityDef 去掉 `<comps>` 后解析正常（目标参数、冷却、射程都对）。
4. ⚠️ **未能在此环境验证**：两个 AbilityDef 的 `<comps>` 完整解析——Verse 解析 XML `Class=` 时只搜「运行中模组」的程序集，而沙箱无法构造 `ModContentPack`（`ModLister` 静态初始化需要完整游戏环境）。游戏里同一机制对已有的「生体复生」是生效的（Player.log 无本模组报错），新 comp 沿用完全相同的约定。
5. ❌ **游戏内实测未做**（需玩家）：按钮出现、施放后真的长出肢体、两个 debuff 的时长与数值、冷却、目标不能选自己。

## 6. 批准记录

- [x] v1.0 已批准：玩家指定数值——手术成功率 +10% / 治疗速度 +15%；每次随机再生 1 个部位；冷却 15 天；目标不含自己；新生组织 10 天（休克阈值 -10%、移动速度 -25%）。
- [x] v1.1 已批准（2026-12-31）：重写「编织血肉」介绍（医术编织，不是自身躯体被编织；自身体质略强）；被动改为手术成功率 +31% / 治疗质量 +18% / 愈合速度 +17% / 免疫速度 +10%；保留主动技能「肢体再生」与副作用（选项 a）。
