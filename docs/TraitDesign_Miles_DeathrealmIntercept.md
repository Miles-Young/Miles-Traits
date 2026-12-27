# 特性设计文档：死境阻截（Deathrealm Intercept）

> 状态：**v1.1（已批准；已实现，1.7 启动加载验证通过，待玩家功能实测）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 目标与玩家可见行为

新增一个极稀有特性，让医术高明的角色在「死境」边缘把人拉回来，但代价沉重：

| 项目 | 内容 | 数值 / 规则 |
|---|---|---|
| 特性名 | `死境阻截` / `deathrealm interceptor` | `defName = Miles_DeathrealmIntercept`，`commonality = 0.01` |
| 正面属性 | 手术成功率 | `statOffsets MedicalSurgerySuccessChance 0.25`（加算 +25 个百分点） |
| 混合属性 | 精神崩溃阈值 | `statOffsets MentalBreakThreshold 0.10`（字面 +10 个百分点；原版语义为**更容易**精神崩溃，0.35 → 0.45，属玩家明确要求的正负混合设计） |
| 主动技能 | `生体复生` / `bio-resurrection` | 指定 3 天内死亡的人类尸体并复活；射程 9.9 格；冷却 3 天（180000 ticks）；不征召也可使用；AI 不自动施放 |
| 释放代价 | 负面状态 `超凡透支` / `overexertion` | 施加于施法者，持续 **5 天**；意识 -10%（`capMods Consciousness offset -0.10`）、工作速度 -10%（`statFactors WorkSpeedGlobal 0.9`） |
| 接受代价 | 负面状态 `复生虚弱` / `resurrection weakness` | 施加于被复活者，持续 **10 天**；意识 -20%（`capMods Consciousness offset -0.20`）、移动速度 -20%（`statFactors MoveSpeed 0.8`）、精神崩溃阈值 +20 个百分点（`statOffsets MentalBreakThreshold 0.20`，原版上限 0.50 截断） |

- **复活实现**：调用 1.7 原版 `ResurrectionUtility.TryResurrectWithSideEffects(pawn)`，沿用原版复活病（`ResurrectionSickness`）与尸体腐烂相关的副作用曲线；3 天内新鲜尸体通常无/极低腐烂副作用。
- **目标校验**（自定义 AbilityComp）：必须是已生成在地图上的 `Corpse`；`InnerPawn.RaceProps.Humanlike == true`；非 `Discarded`；`Find.TickManager.TicksGame - corpse.timeOfDeath <= 108000`（3 天）；不含动物、机械体、已火化/消失的尸体。
- **代价刷新**：同一角色再次施放时，先把已有的 `Miles_Overexertion` 重置为满持续（避免无限叠加意识归零）；被复活者若已有 `Miles_ResurrectionWeakness` 也同样刷新。
- **不包含**：不新增自定义贴图/音效、不新增 Keyed 弹窗文字（沿用原版复活消息与状态栏显示）、不修改原版复活公式、不改任何已有 Def 的 defName 或 `About.xml`。

## 2. 实现方案与决策顺序

按 AGENTS.md 的 least-invasive 顺序：

1. **纯 XML 部分**（首选，v1.1 简化后覆盖技能授予）：
   - `TraitDef` 的 `statOffsets` 实现 +25% 手术成功率、+0.10 崩溃阈值；`degreeDatas/li/abilities` 原生授予「生体复生」（1.7 `TraitDegreeData.abilities` 由原版 `TraitSet.GainTrait`/`RemoveTrait` 处理，随存档 `Pawn_AbilityTracker.ExposeData` 持久化，无需扩展或 Harmony）。
   - 两个 `HediffDef`（`hediffClass = HediffWithComps`，因带 comps）通过 `stages/li/capMods` 与 `stages/li/statOffsets|statFactors` 实现全部 debuff；用 `HediffCompProperties_SeverityPerDay` 的 `-0.2`/`-0.1`（`initialSeverity = 1`，`minSeverity = 0`）实现 5 天 / 10 天自然消退，无需 C# 计时器。
   - `AbilityDef` 定义技能面板、射程、目标参数（`<canTargetCorpses>true</canTargetCorpses>`、`<onlyTargetCorpses>true</onlyTargetCorpses>`、`<canTargetHumans>true</canTargetHumans>`、其余目标类型为 false）、冷却；图标复用 Core 已有的 `UI/Icons/ThingCategories/Medicine`（不依赖 DLC 贴图）；不设置 `jobDef`，沿用 Core 的 `CastAbilityOnThing`。
2. **自定义 AbilityComp**（确需运行时逻辑）：
   - `CompProperties_MilesBioResurrection : CompProperties_Resurrect`（数据驱动尸体年龄上限与两个 debuff Def 引用）与 `CompAbilityEffect_MilesBioResurrection : CompAbilityEffect_Resurrect`，重写 `CanApplyOn`、`Valid` 与 `Apply`：复用原版复活能力的腐烂校验、原版复活消息与闪光效果，并仅对符合条件的尸体调用原版 `ResurrectionUtility.TryResurrectWithSideEffects`，为施法者/被复活者添加或刷新状态。
   - 无全局状态、无 Def 构造期 `DefDatabase` 查询；Def 引用全部通过 AbilityDef XML 字段解析，缺失时安全跳过。
   - 1.7 API 已核实：`TraitDegreeData.abilities`、`TraitSet.GainTrait`/`RemoveTrait`、`AbilityComp`/`CompAbilityEffect.CanApplyOn`/`Apply`、`ResurrectionUtility.TryResurrectWithSideEffects`、`Corpse.timeOfDeath`、`HediffCompProperties_SeverityPerDay`、`PawnCapacityModifier.offset`、`MedicalSurgerySuccessChance`、`MentalBreakThreshold` 均存在。

### 预期变更文件

```text
1.7/Defs/TraitDefs/Miles_TraitDefs_DeathrealmIntercept.xml          (新)
1.7/Defs/AbilityDefs/Miles_AbilityDefs_BioResurrection.xml          (新)
1.7/Defs/HediffDefs/Miles_HediffDefs_DeathrealmIntercept.xml        (新)
Languages/English/DefInjected/TraitDefs/Miles_DeathrealmIntercept.xml   (新)
Languages/English/DefInjected/AbilityDefs/Miles_BioResurrection.xml     (新)
Languages/English/DefInjected/HediffDefs/Miles_DeathrealmIntercept.xml  (新)
Source/CompAbilityEffect_MilesBioResurrection.cs                    (新：自定义 AbilityComp，无 Harmony 补丁)
1.7/Assemblies/MilesTraits.dll                                      (重编)
docs/TraitDesign_Miles_DeathrealmIntercept.md                       (本文档)
```

不修改：`About/About.xml`、已有 Def/Patch/翻译、`packageId`、`supportedVersions`（保持仅 `1.7`）。

## 3. 兼容性 / 风险

- **依赖**：仅已有 `brrainz.harmony`（`About.xml` 已声明，为其他特性所需）；本特性本身不新增 Harmony 补丁，技能图标与 JobDef 均用 Core 资源，无 DLC 要求。
- **冲突面**：仅新增自定义 `AbilityComp`；与其他改写治疗/复活流程的模组通常可共存。若其他模组也改写 `ResurrectionUtility` 或尸体目标校验，需实测确认顺序。移除特性时原版 `TraitSet.RemoveTrait` 会自动移除技能。
- **平衡与语义风险**：
  - `MentalBreakThreshold` 两个 +10 / +20 均为**字面提高**（更易崩溃），且 `0.50` 为原版上限，被复活者实际阈值通常会被截断在 0.50；这是按玩家明确口径实现。
  - 复活技能强度很高（每 3 天可复活 1 名 3 天内死亡的人类），已配 0.01 权重、3 天冷却与两个长持续 debuff。
  - 5/10 天 debuff 用 severity 衰减显示倒计时；如果其他模组修改了 severity 规则，时长可能受影响。
- **存档兼容**：无新增持久组件或全局状态；技能与 hediff 均由原版 `ExposeData` 存档。若在 dev 模式移除该特性，已授予的技能不会自动撤销（可后续按需补充）。

## 4. 文案草案（待批准）

**特性 `Miles_DeathrealmIntercept`**
- 中文：`死境阻截` / `{PAWN_nameDef}游走于生死之间，能以惊人的成功率完成手术，甚至把刚逝去的人从死境拉回。\\n\\n<color=#00FF00> - 手术成功率 +25%\\n - 主动技能：生体复生（复活 3 天内死亡的人类，冷却 3 天）\\n - 施法者获得「超凡透支」5 天，被复活者获得「复生虚弱」10 天\\n\\n<color=#FF7070> - 精神崩溃阈值 +10%（更易精神崩溃）</color></color>`
- 英文：`deathrealm interceptor` / `{PAWN_nameDef} walks the border between life and death, performing surgery with uncanny success and sometimes pulling the recently departed back from the brink.\\n\\n<color=#00FF00> - +25% surgery success chance\\n - Active ability: bio-resurrection (revive a human who died within 3 days; 3-day cooldown)\\n - Caster gains overexertion for 5 days; the revived pawn gains resurrection weakness for 10 days\\n\\n<color=#FF7070> - +10% mental break threshold (more prone to mental breaks)</color></color>`

**技能 `Miles_BioResurrection`**
- 中文：`生体复生` / `指定一具 3 天内死亡的人类尸体，将其复活。施法者将承受「超凡透支」，被复活者将承受「复生虚弱」。`
- 英文：`bio-resurrection` / `Target a human corpse dead for no more than 3 days to resurrect it. The caster suffers overexertion and the revived pawn suffers resurrection weakness.`

**状态**
- `Miles_Overexertion`：`超凡透支` / `overexertion` — `施法后的超凡透支：意识 -10%，工作速度 -10%，持续 5 天。` / `Overexertion from casting: consciousness -10%, work speed -10%, lasts 5 days.`
- `Miles_ResurrectionWeakness`：`复生虚弱` / `resurrection weakness` — `刚刚复生，身体虚弱：意识 -20%，移动速度 -20%，精神崩溃阈值 +20%，持续 10 天。` / `Weak after resurrection: consciousness -20%, moving -20%, +20% mental break threshold, lasts 10 days.`

## 5. 验证计划（批准后执行，如实汇报）

1. 用本机 Roslyn 针对 RimWorld 1.7 与 1.7 版 `0Harmony.dll` 编译 `Source/*.cs`，0 错误；核对补丁参数/getter 名称与 1.7 元数据一致。
2. 校验全部 XML 语法、新增 defName 唯一性、StatDef/AbilityDef/HediffDef 引用、DefInjected 键与结构一致。
3. 在 RimWorld 1.7 中启用模组启动，检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`）无本模组红错。
4. 游戏内实测（玩家实测或开发者工具）：
   - 拥有特性的小人角色面板：手术成功率 +25%、精神崩溃阈值 +10%。
   - 不征召状态下角色卡可见「生体复生」按钮；仅 3 天内人类尸体可选，动物/机械体/旧尸体/活人不可选。
   - 施放后目标复活；施法者获得「超凡透支」5 天（意识 -10%、工作速度 -10%）；被复活者获得「复生虚弱」10 天（意识 -20%、移动 -20%、崩溃阈值 +20% 且不超过 50%）；冷却 3 天。
   - 普通小人不显示该技能；读档后技能与 debuff 正常保留。
5. 如实列出实际执行的检查项；未执行的不报为通过。

## 6. 批准记录

- [x] v1 已批准（含第 2 节技术方案、各项数值与第 4 节文案）。
- [x] v1.1 已批准：技能授予改用 1.7 原生 `TraitDegreeData.abilities`（纯 XML），移除 `DefModExtension` 与 Harmony 补丁。
