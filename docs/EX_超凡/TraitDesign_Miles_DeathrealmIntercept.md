# 特性设计文档：死境阻截（Deathrealm Intercept）

> 状态：**v1.5（2026-12-31 描述与被动数值重设计；已批准，XML 解析已验证，待玩家功能实测）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 目标与玩家可见行为

新增一个极稀有特性，让医术高明的角色在「死境」边缘把人拉回来，但代价沉重：手术与治疗质量极高、动作却更慢，且反复游走生死也让自身精神格外脆弱。

| 项目 | 内容 | 数值 / 规则 |
|---|---|---|
| 特性名 | `死境阻截` / `deathrealm interceptor` | `defName = Miles_EX_DeathrealmIntercept`，`commonality = 0.01` |
| 正面属性① | 手术成功率 | `statOffsets MedicalSurgerySuccessChance 0.36`（加算 +36 个百分点） |
| 正面属性② | 治疗质量 | `statOffsets MedicalTendQuality 0.30`（+30%） |
| 负面属性① | 手术速度 | `statOffsets MedicalOperationSpeed -0.17`（-17%） |
| 负面属性② | 治疗速度 | `statOffsets MedicalTendSpeed -0.17`（-17%） |
| 混合属性 | 精神崩溃阈值 | `statOffsets MentalBreakThreshold 0.15`（字面 +15 个百分点；原版语义为**更容易**精神崩溃，属玩家明确要求的正负混合设计） |
| 主动技能 | `生体复生` / `bio-resurrection` | 指定 3 天内死亡的人类尸体并复活；射程 9.9 格；冷却 **40 天**（2400000 ticks）；不征召也可使用；AI 不自动施放 |
| 释放代价 | 负面状态 `超凡透支` / `overexertion` | 施加于施法者，持续 **5 天**；意识 -10%（`capMods Consciousness offset -0.10`）、工作速度 -10%（`statFactors WorkSpeedGlobal 0.9`） |
| 接受代价 | 负面状态 `复生虚弱` / `resurrection weakness` | 施加于被复活者，持续 **10 天**；意识 -20%（`capMods Consciousness offset -0.20`）、移动速度 -20%（`statFactors MoveSpeed 0.8`）、精神崩溃阈值 +20 个百分点（`statOffsets MentalBreakThreshold 0.20`，原版上限 0.50 截断） |

- **复活实现**：调用 1.7 原版 `ResurrectionUtility.TryResurrectWithSideEffects(pawn)`，沿用原版复活病（`ResurrectionSickness`）与尸体腐烂相关的副作用曲线；3 天内新鲜尸体通常无/极低腐烂副作用。
- **目标校验**（自定义 AbilityComp）：必须是已生成在地图上的 `Corpse`；`InnerPawn.RaceProps.Humanlike == true`；非 `Discarded`；`Find.TickManager.TicksGame - corpse.timeOfDeath <= 108000`（3 天）；不含动物、机械体、已火化/消失的尸体。
- **代价刷新**：同一角色再次施放时，先把已有的 `Miles_Overexertion` 重置为满持续（避免无限叠加意识归零）；被复活者若已有 `Miles_ResurrectionWeakness` 也同样刷新。
- **不包含**：不新增自定义贴图/音效、不新增 Keyed 弹窗文字（沿用原版复活消息与状态栏显示）、不修改原版复活公式、不改任何已有 Def 的 defName 或 `About.xml`。

## 2. 实现方案与决策顺序

按 AGENTS.md 的 least-invasive 顺序：

1. **纯 XML 部分**（首选）：
   - `TraitDef` 的 `statOffsets` 实现上方 5 条属性（v1.5 由原 +0.25 手术成功率 / +0.10 崩溃阈值扩展为 5 条）；`degreeDatas/li/abilities` 声明「生体复生」（1.7 确有 `TraitDegreeData.abilities` 字段）。
   - 两个 `HediffDef`（`hediffClass = HediffWithComps`，因带 comps）通过 `stages/li/capMods` 与 `stages/li/statOffsets|statFactors` 实现全部 debuff；用 `HediffCompProperties_SeverityPerDay` 的 `-0.2`/`-0.1`（`initialSeverity = 1`，`minSeverity = 0`）实现 5 天 / 10 天自然消退，无需 C# 计时器。
   - `AbilityDef` 定义技能面板、射程、目标参数（`<canTargetCorpses>true</canTargetCorpses>`、`<onlyTargetCorpses>true</onlyTargetCorpses>`、`<canTargetHumans>true</canTargetHumans>`、其余目标类型为 false）、冷却；图标复用 Core 已有的 `UI/Icons/ThingCategories/Medicine`（不依赖 DLC 贴图）；不设置 `jobDef`，沿用 Core 的 `CastAbilityOnThing`。
2. **自定义 AbilityComp**（确需运行时逻辑）：
   - `CompProperties_MilesBioResurrection : CompProperties_Resurrect`（数据驱动尸体年龄上限与两个 debuff Def 引用）与 `CompAbilityEffect_MilesBioResurrection : CompAbilityEffect_Resurrect`，重写 `CanApplyOn`、`Valid` 与 `Apply`：复用原版复活能力的腐烂校验、原版复活消息与闪光效果，并仅对符合条件的尸体调用原版 `ResurrectionUtility.TryResurrectWithSideEffects`，为施法者/被复活者添加或刷新状态。
   - 无全局状态、无 Def 构造期 `DefDatabase` 查询；Def 引用全部通过 AbilityDef XML 字段解析，缺失时安全跳过。
   - 1.7 API 已核实：`TraitDegreeData.abilities`、`TraitSet.GainTrait`/`RemoveTrait`、`AbilityComp`/`CompAbilityEffect.CanApplyOn`/`Apply`、`ResurrectionUtility.TryResurrectWithSideEffects`、`Corpse.timeOfDeath`、`HediffCompProperties_SeverityPerDay`、`PawnCapacityModifier.offset`、`MedicalSurgerySuccessChance`、`MentalBreakThreshold` 均存在。
3. **技能授予补授补丁**（v1.2 新增，v1.3 补上角色编辑器兼容，见第 2.1 节）：1.7 只在 `TraitSet.GainTrait` 里授予 `TraitDegreeData.abilities`，其它途径拿到特性时不会授予，需要窄补丁兜底。

### 2.1 技能授予补授补丁（v1.2 / v1.3）

**问题**：1.7 的 `TraitSet.GainTrait` 才会在授予特性的瞬间把 `TraitDegreeData.abilities` 里的技能塞进 `pawn.abilities`（`Pawn_AbilityTracker`）。以下两种情况小人「有特性、没技能」：

- 第三方编辑器/工具直接往 `TraitSet.allTraits`（1.7 里是 **public** 字段）写 Trait，绕过 `GainTrait`（**角色编辑器 Character Editor 就是这样**：`CharacterEditor.TraitTool.AddTrait`/`RemoveTrait` 直接改 `allTraits`，从不调用 `GainTrait`/`RemoveTrait`/`RecacheTraits`）；
- 存档里本来就有该特性、但当时技能没被授予：`TraitSet.ExposeData` 只恢复特性列表，不会补授技能（技能是否在存档里取决于 `Pawn_AbilityTracker.ExposeData`）。

**方案**：`Source/Harmony_TraitAbilities.cs`，四个窄补丁（幂等，`Pawn_AbilityTracker.GainAbility` 自带去重）：

| 补丁 | 目标（1.7 已核实存在） | 作用 |
|---|---|---|
| `Patch_TraitSetGainTrait` | `TraitSet.GainTrait(Trait, bool)`（public） | 兜底：万一原版那条路径没生效（其它模组干扰） |
| `Patch_TraitSetRecacheTraits` | `TraitSet.RecacheTraits()`（**private**，故用字符串名） | 特性列表变动（新增/移除/读档/被别的模组改写）后补授 |
| `Patch_PawnExposeData` | `Verse.Pawn.ExposeData()`（public **virtual**） | 读档后补授。此处特性与存档技能列表都已就绪。注意 `Pawn_AbilityTracker.ExposeData` / `TraitSet.ExposeData` 都是 **final**，无法打补丁，所以只能挂在 `Pawn.ExposeData` 上 |
| `MilesCharacterEditorCompat` | `CharacterEditor.TraitTool.AddTrait` / `RemoveTrait`（**可选集成**，模组不存在就跳过） | 角色编辑器改特性后补授 / 收回 |

角色编辑器那一对补丁用 `__args` 取参数，不依赖其参数名；收回时只回收「没有别的特性再提供」的技能（`IsProvidedByOtherTrait`）。

补丁只做「按 `TraitDegreeData.abilities` 补授」，撤销仍由原版 `TraitSet.RemoveTrait` 负责（角色编辑器不走原版，所以由兼容补丁代劳）。

### 预期变更文件

```text
1.7/Defs/TraitDefs/Miles_TraitDefs_EX.xml          (新)
1.7/Defs/AbilityDefs/Miles_AbilityDefs_BioResurrection.xml          (新)
1.7/Defs/HediffDefs/Miles_HediffDefs_DeathrealmIntercept.xml        (新)
Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_EX.xml   (新)
Languages/English/DefInjected/AbilityDefs/Miles_BioResurrection.xml     (新)
Languages/English/DefInjected/HediffDefs/Miles_DeathrealmIntercept.xml  (新)
Source/CompAbilityEffect_MilesBioResurrection.cs                    (新：自定义 AbilityComp)
Source/Harmony_TraitAbilities.cs                                    (新：技能授予补授补丁)
1.7/Assemblies/MilesTraits.dll                                      (重编)
docs/EX_超凡/TraitDesign_Miles_DeathrealmIntercept.md                       (本文档)
```

不修改：`About/About.xml`、已有 Def/Patch/翻译、`packageId`、`supportedVersions`（保持仅 `1.7`）。

## 3. 兼容性 / 风险

- **依赖**：仅已有 `brrainz.harmony`（`About.xml` 已声明）；本特性新增 4 处 Harmony 补丁（3 处特性授予补授 + 1 处角色编辑器可选集成），均无参数改写、无全局状态。技能图标与 JobDef 均用 Core 资源，无 DLC 要求。
- **冲突面**：新增自定义 `AbilityComp` + 4 处补丁；补丁只补授/收回技能、不改原版行为，其它改写复活流程的模组通常可共存。若其他模组也改写 `ResurrectionUtility` 或尸体目标校验，需实测确认顺序。移除特性时原版 `TraitSet.RemoveTrait` 会自动移除技能；角色编辑器不走原版，由兼容补丁代劳。
- **平衡与语义风险**：
  - `MentalBreakThreshold` 两个 +10 / +20 均为**字面提高**（更易崩溃），且 `0.50` 为原版上限，被复活者实际阈值通常会被截断在 0.50；这是按玩家明确口径实现。
  - 复活技能强度很高（每 40 天可复活 1 名 3 天内死亡的人类），已配 0.01 权重、40 天冷却与两个长持续 debuff。
  - 5/10 天 debuff 用 severity 衰减显示倒计时；如果其他模组修改了 severity 规则，时长可能受影响。
- **存档兼容**：无新增持久组件或全局状态；技能与 hediff 均由原版 `ExposeData` 存档。特性被移除时技能随之收回（原版 `TraitSet.RemoveTrait` 或角色编辑器兼容补丁）；只有「特性在、但技能从未被授予」的旧存档会在读档时由 `Pawn.ExposeData` 补丁补上。

## 4. 文案（现行）

**特性 `Miles_EX_DeathrealmIntercept`**
- 中文：`死境阻截` / `{PAWN_nameDef}游走于生死之间，手术台上的落刀精准得近乎不可思议，甚至能把刚逝去的人从死境拉回；然而反复与死亡擦肩，也让{PAWN_pronoun}自己的精神格外脆弱。\\n\\n<color=#FFD700>【生体复生】\\n（复活 3 天内死亡的人类，冷却 40 天）\\n - 施法者获得「超凡透支」5 天，被复活者获得「复生虚弱」10 天</color>\\n\\n<color=#FF7070> - 精神崩溃阈值 +15%（更易精神崩溃）</color>`
- 英文：`deathrealm interceptor` / `{PAWN_nameDef} walks the border between life and death, wielding a surgeon's precision that borders on the uncanny and sometimes pulling the recently departed back from the brink. Yet brushing against death so often has left {PAWN_pronoun}'s own mind fragile.\\n\\n<color=#00FF00> - +36% surgery success chance\\n - +30% medical tend quality\\n - -17% medical operation speed\\n - -17% medical tend speed\\n - Active ability: bio-resurrection (revive a human who died within 3 days; 40-day cooldown)\\n - Caster gains overexertion for 5 days; the revived pawn gains resurrection weakness for 10 days</color>\\n\\n<color=#FF7070> - +15% mental break threshold (more prone to mental breaks)</color>`

**技能 `Miles_BioResurrection`**
- 中文：`生体复生` / `指定一具 3 天内死亡的人类尸体，将其复活。施法者将承受「超凡透支」，被复活者将承受「复生虚弱」。`
- 英文：`bio-resurrection` / `Target a human corpse dead for no more than 3 days to resurrect it. The caster suffers overexertion and the revived pawn suffers resurrection weakness.`

**状态**
- `Miles_Overexertion`：`超凡透支` / `overexertion` — `施法后的超凡透支：意识 -10%，工作速度 -10%，持续 5 天。` / `Overexertion from casting: consciousness -10%, work speed -10%, lasts 5 days.`
- `Miles_ResurrectionWeakness`：`复生虚弱` / `resurrection weakness` — `刚刚复生，身体虚弱：意识 -20%，移动速度 -20%，精神崩溃阈值 +20%，持续 10 天。` / `Weak after resurrection: consciousness -20%, moving -20%, +20% mental break threshold, lasts 10 days.`

## 5. 验证计划（批准后执行，如实汇报）

1. 用本机 Roslyn 针对 RimWorld 1.7 与 1.7 版 `0Harmony.dll` 编译 `Source/*.cs`，0 错误；核对补丁参数/getter 名称与 1.7 元数据一致。**✅ 已执行（net10.0 / 0 错误 0 警告；`1.7/Assemblies/MilesTraits.dll` 已重编，引用 `Assembly-CSharp 1.7.9846.31964` 与游戏一致）**
2. 校验全部 XML 语法、新增 defName 唯一性、StatDef/AbilityDef/HediffDef 引用、DefInjected 键与结构一致。**✅ 已执行（用游戏自带的 `Verse.DirectXmlToObjectNew` 在真实 1.7 运行时里解析本模组 XML：`Miles_EX_DeathrealmIntercept.degreeDatas[0].abilities` 解析出 1 条并成功交叉引用到 `Miles_BioResurrection`）**
3. 在 RimWorld 1.7 中启用模组启动，检查 `Player.log` 无本模组红错。**✅ 已执行（最近一次会话的 Player.log 中没有 `Miles_BioResurrection` / `Miles_EX_DeathrealmIntercept` 相关的任何报错或未解析交叉引用）**
4. Harmony 补丁在真实 1.7 运行时里的行为验证（用游戏自带运行时跑探针，非游戏内实测）：**✅ 已执行**
   - 触发模组的 `[StaticConstructorOnStartup]` 后，Harmony 实际打上的方法为：`TraitSet.GainTrait(Trait, Boolean)`、`TraitSet.RecacheTraits()`、`Verse.Pawn.ExposeData()`、`CharacterEditor.TraitTool.AddTrait(...)`、`CharacterEditor.TraitTool.RemoveTrait(Pawn, Trait)`（角色编辑器 DLL 已一并载入验证）。
   - 模拟「正常获得特性」→ 授予成功；
   - 模拟「特性直接写进 public 的 `TraitSet.allTraits`」→ 补授成功；
   - 模拟「读档」→ 补授成功；
   - 模拟「角色编辑器加特性」→ 授予成功；「角色编辑器删特性」→ 技能被收回。
   - ⚠️ 过程中发现并修正两处：`Pawn_AbilityTracker.ExposeData` 是 **final** 打不了补丁（改挂 `Verse.Pawn.ExposeData`）；角色编辑器 `RemoveTrait` 的参数名是 `t` 不是 `trait`（改用 `__args`）。
5. 游戏内实测（玩家实测或开发者工具）——**尚未执行，需在游戏里跑**：
   - 拥有特性的小人角色面板：手术成功率 +36%、治疗质量 +30%、手术速度 -17%、治疗速度 -17%、精神崩溃阈值 +15%。
   - 不征召状态下角色卡可见「生体复生」按钮；仅 3 天内人类尸体可选，动物/机械体/旧尸体/活人不可选。
   - 施放后目标复活；施法者获得「超凡透支」5 天（意识 -10%、工作速度 -10%）；被复活者获得「复生虚弱」10 天（意识 -20%、移动 -20%、崩溃阈值 +20% 且不超过 50%）；冷却 40 天。
   - 普通小人不显示该技能；读档后技能与 debuff 正常保留。
   - **用角色编辑器给小人加/删「死境阻截」后，技能按钮的出现与消失**（本次修复的目标场景）。
6. 如实列出实际执行的检查项；未执行的不报为通过。

## 6. 批准记录

- [x] v1 已批准（含第 2 节技术方案、各项数值与第 4 节文案）。
- [x] v1.1 已批准：技能授予改用 1.7 原生 `TraitDegreeData.abilities`（纯 XML），移除 `DefModExtension` 与 Harmony 补丁。
- [x] v1.2 已批准：诊断出 1.7 只在 `TraitSet.GainTrait` 授予 `TraitDegreeData.abilities`，其它途径拿到的特性不会有技能；按玩家选择采用「方案 A」，新增窄 Harmony 后置补丁补授技能（第 2.1 节）。
- [x] v1.3 已批准：按玩家要求参考 `Qing's.More.Traits 2`（3660313939）的做法，补上角色编辑器兼容补丁，并修正 `Pawn_AbilityTracker.ExposeData` 为 final 无法打补丁的问题（改挂 `Verse.Pawn.ExposeData`）。
- [x] v1.4 已批准：按玩家要求把「生体复生」冷却由 3 天改为 **40 天**（180000 → 2400000 ticks），中英文描述同步更新。
- [x] v1.5 已批准（2026-12-31）：重写描述（游走于生死之间、自身精神也脆弱）；被动改为手术成功率 +36% / 手术速度 -17% / 治疗质量 +30% / 治疗速度 -17% / 崩溃阈值 +15%；保留主动技能「生体复生」及副作用不变。
