# 特性设计文档：领袖气质（Natural Leader）

> 状态：**v4（已获玩家批准，已实现；常驻增益增强；玩家实测未更新）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 概述

- **特性名称（中文）**：领袖气质
- **特性名称（英文）**：natural leader
- **定位**：社交/氛围型特性。拥有该特性的殖民者能稳定鼓舞身边的同伴，并赢得他人的敬佩。
- **核心体验**：领袖在场时，其他殖民者心情更好，且对领袖本人好感度更高。
- **范围**：影响其他殖民者的心情（Thought/Mood）、对领袖的看法（Opinion）、领袖身故后的短期哀悼心情减益；并为领袖本人提供少量常驻社交/抗压增益（见第 2 节）。不添加其他隐藏效果。

## 2. 玩家可见行为

| 效果 | 作用对象 | 数值 | 条件 |
|---|---|---:|---|
| 常驻社交效果 | 领袖本人 | **+10%（已确认）** | 始终生效（`SocialImpact` +0.10） |
| 常驻谈判能力 | 领袖本人 | **+10%（已确认）** | 始终生效（`NegotiationAbility` +0.10） |
| 常驻抗压 | 领袖本人 | **-10% 精神崩溃阈值（已确认，更不易崩溃）** | 始终生效（`MentalBreakThreshold` -0.10） |
| 心情加成 | 同地图其他殖民者 | **+6（已确认）** | 领袖存活、未倒地、未精神崩溃、同地图、同阵营；领袖本人不获得此心情 |
| 对领袖好感 | 同地图其他殖民者对领袖的 opinion | **+25（已确认）** | 同上 |
| 领袖身故哀悼 | 同地图其他殖民者（同阵营） | **-12（已确认），持续 6 天（已确认）** | 拥有 `Miles_B_NaturalLeader` 的小人**死亡**时给予一次性记忆思绪；人数/叠加规则见下 |

- **commonality**：**0.4**（已确认，偏稀有）。
- **多领袖规则**：**不叠加**（已确认）。地图上存在多名合格领袖时，其他殖民者只获得 1 份心情加成；对每位领袖的好感度按各自独立关系计算（但心情不重复堆叠）。
- **生效条件**（已确认）：领袖必须存活、未倒地（Downed）、未精神崩溃（MentalState），且与目标殖民者同地图、同阵营。
- **身故哀悼细则（第 5 条，已确认）**：
  - 触发时机：拥有 `Miles_B_NaturalLeader` 的小人死亡时（倒地/精神崩溃不触发）。
  - 作用对象：**同地图、同阵营的其他殖民者**（已确认；领袖本人不获得）。
  - 时长：**6 天**（已确认，与原版 `KnowColonistDied` 一致）。
  - 叠加：`stackLimitForSameOtherPawn=1`（同一位领袖死亡每人最多 1 条）；多名不同领袖先后死亡可叠加但有总 `stackLimit`（按原版记忆思绪惯例，已确认）。
  - 免疫：`Psychopath`/`Bloodlust` 免疫（与原版 `KnowColonistDied` 一致，已确认）。
  - 数值：**-12**（已确认）。
- **不生效/不包含**：领袖本人不受自身光环影响；倒地/崩溃/离图后光环效果消失；不影响囚犯/敌对派系（按原版同阵营判断）；无属性加成、无能力、无其他隐藏机制。

## 3. 命名

| 项目 | 值 |
|---|---|
| TraitDef defName | `Miles_B_NaturalLeader` |
| 中文 label | 领袖气质 |
| 英文 label | natural leader |
| 心情 ThoughtDef | `Miles_NaturalLeader_Mood` |
| 好感 ThoughtDef | `Miles_NaturalLeader_Opinion` |
| 身故哀悼 ThoughtDef | `Miles_NaturalLeader_DeathMourning`（-12 / 6 天） |

## 4. 实现方案（需批准：引入小型 C# 程序集）

### 4.1 为什么需要 C#
“影响**其他**殖民者”的光环效果无法用纯 XML 表达：`ThoughtDef.requiredTraits` 只会把 thought 应用到拥有该特性的 pawn 自己。需要自定义 `ThoughtWorker` 在运行时扫描同地图合格领袖。

### 4.2 基础光环方案（最小侵入 C#，无 Harmony）
- **TraitDef**（XML）：`Miles_B_NaturalLeader`，commonality 0.4，含少量常驻 `statOffsets`（SocialImpact/NegotiationAbility/MentalBreakThreshold）。
- **ThoughtDef（心情）**（XML）：`Miles_NaturalLeader_Mood`，`workerClass` 指向自定义 C# `ThoughtWorker_MilesNaturalLeaderMood`，`stages` 含 +6 心情；worker 只要找到任一合格领袖即 Active，天然不叠加。
- **ThoughtDef（好感）**（XML）：`Miles_NaturalLeader_Opinion`，`thoughtClass=Thought_SituationalSocial`，`workerClass` 指向自定义 C# `ThoughtWorker_MilesNaturalLeaderOpinion`，`stages` 含 +25 opinion。
- **C#**（新，小型）：
  - `ThoughtWorker_MilesNaturalLeaderMood`：对非本人 pawn 检查同地图同阵营是否存在任一合格领袖（有 `Miles_B_NaturalLeader`、存活、未 Downed、未 InMentalState）；存在则返回 Active，否则 Inactive。只产生一份心情（不因多领袖叠加）。
  - `ThoughtWorker_MilesNaturalLeaderOpinion`：对 `(pawn, otherPawn)` 检查 `otherPawn` 是否为合格领袖；是则 Active。用于社交 opinion。
  - 代码仅做空值/地图/状态检查，不使用 Harmony，不反射，不查 DefDatabase 于构造期，不修改全局状态。
- **无 Harmony**、无原版 Def 源文件修改、无 PatchOperation（本特性不需要与原版特性互斥，除非你额外要求）。

### 4.3 身故哀悼（第 5 条；已批准窄 Harmony 补丁）
- 原版 `Thought_Memory`（`durationDays`）必须在死亡事件发生时由代码主动施加；仅靠 XML/ThoughtWorker 无法在领袖死亡瞬间给其他人生成“持续 6 天”的记忆思绪。原版是通过 `PawnDiedOrDownedThoughtsUtility.TryGiveThoughts` 施加 `KnowColonistDied` 等记忆（已核实 1.7 `Assembly-CSharp.dll` 中存在该类与 `TryGiveThoughts` 方法名）。
- **方案**：新增 `ThoughtDef` `Miles_NaturalLeader_DeathMourning`（`class=Thought_Memory`，`durationDays=6`，`baseMoodEffect=-12`；`nullifyingTraits` 与 `stackLimit` 按第 2 节），并添加**一条窄 Harmony Postfix** 到 `PawnDiedOrDownedThoughtsUtility.TryGiveThoughts`：当死者拥有 `Miles_B_NaturalLeader` 且为殖民者时，给同地图、同阵营的其他殖民者施加该记忆思绪。补丁幂等、快速、空值安全，不改原版返回值。
- 实现前会进一步核实目标方法在 1.7 中的精确签名与补丁点。

### 4.4 构建/程序集
- 新增 `Source/`（csproj + cs）与 `1.7/Assemblies/MilesTraits.dll`。
- `Assembly-CSharp`、`UnityEngine` 等引用 `Private=False`；目标框架按项目/1.7 环境确定（实现时核实）。
- 不手改 DLL；构建产物输出到 `1.7/Assemblies/`。
- 这将是本模组第一个 C# 子系统，**需要你明确批准**。

## 5. 文案（已批准）

**TraitDef `Miles_B_NaturalLeader`**
- 中文 label：`领袖气质`
- 中文 description（草案）：
  > `{PAWN_nameDef}天生具有号召力，能让身边的人感到安心与振奋。众人也更愿意追随和敬佩{PAWN_objective}。`
  > `\n\n<color=#00FF00> - 社交效果 +10%\n - 谈判能力 +10%\n - 精神崩溃阈值 -10%（更不易精神崩溃）\n - 同地图其他殖民者心情 +6\n - 同地图其他殖民者对{PAWN_objective}好感 +25\n - 若{PAWN_pronoun}身故，同地图其他殖民者心情 -12 持续 6 天\n - 倒地或精神崩溃时光环失效；多名领袖不叠加</color>`
- 英文 label：`natural leader`
- 英文 description：
  > `{PAWN_nameDef} has a natural presence that steadies and inspires those nearby. Others are more inclined to trust and admire {PAWN_objective}.`
  > `\n\n<color=#00FF00> - +10% social impact\n - +10% negotiation ability\n - -10% mental break threshold (less prone to mental breaks)\n - +6 mood to other colonists on the same map\n - +25 opinion of {PAWN_objective} from other colonists on the same map\n - -12 mood to other colonists on the same map for 6 days if {PAWN_pronoun} dies\n - Aura inactive while downed or in mental break; multiple leaders do not stack</color>`

**ThoughtDef `Miles_NaturalLeader_Mood`**（+6）
- 中文：`领袖鼓舞` / `有领袖在身边，我感到更安心。`
- 英文：`inspired by a leader` / `Having a capable leader nearby makes me feel more at ease.`

**ThoughtDef `Miles_NaturalLeader_Opinion`**（+25）
- 中文/英文 opinion label：`领袖气质` / `natural leader`

**ThoughtDef `Miles_NaturalLeader_DeathMourning`**（-12 / 6 天）
- 中文：`领袖逝去` / `一位领袖离开了我们，营地仿佛失去了主心骨。`
- 英文：`lost a leader` / `A leader is gone. The colony feels like it lost its anchor.`

## 6. 计划文件清单（批准后才创建）

```
1.7/Defs/TraitDefs/Miles_TraitDefs_B.xml      (新)
1.7/Defs/ThoughtDefs/Miles_Thoughts_NaturalLeader.xml     (新)
Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_B.xml   (新)
Languages/English/DefInjected/ThoughtDefs/Miles_NaturalLeader.xml (新)
Source/MilesTraits.csproj                                   (新)
Source/ThoughtWorker_MilesNaturalLeaderMood.cs              (新)
Source/ThoughtWorker_MilesNaturalLeaderOpinion.cs           (新)
Source/Harmony_LeaderDeathMourning.cs                       (新，需批准)
1.7/Assemblies/MilesTraits.dll                              (构建产物)
docs/B_卓越/TraitDesign_Miles_NaturalLeader.md                     (本文档)
```

可能按构建惯例新增（机械性）：`Source/Properties/` 或 SDK-style csproj 无需 Properties；按 RimWorld 1.7 惯例在 `About/About.xml` 中补充 Harmony 依赖声明（具体引用方式实现时按 1.7 环境核实）。

不修改：`LoadFolders.xml`、现有 Def/Patch/翻译、`packageId`、已有 `defName`；`About/About.xml` 仅补充 Harmony 依赖声明（以及你要求的简介更新）。

## 7. 兼容性 / 风险

- **兼容性**：若第 5 条获批，将新增 1 条窄 Harmony Postfix（仅挂钩原版死亡思绪工具，不改返回值）与 1 个 Harmony 依赖；主要风险是新程序集加载、Harmony 与 1.7 API 兼容性，以及其他模组同样补丁该方法的加载顺序（实现时按 1.7 程序集核实精确签名并保持补丁幂等）。
- **性能**：ThoughtWorker 会在心情/opinion 刷新时被调用；实现将使用简单同地图遍历与早返回，避免重逻辑/分配。
- **规则边界**：需在实现时按 1.7 API 明确 `IsColonist`/同阵营/倒地/精神崩溃的判定方法（以 1.7 程序集为准）。
- **多领袖不叠加**：心情 worker 只要找到任一合格领袖即返回 Active（单一 stage），天然不叠加；opinion 是按“对某个具体他人”的 social thought，每个领袖各自一条是合理的（表示“我敬佩这位领袖”），但心情不重复叠加。

## 8. 验证计划（批准后执行，如实汇报）

1. C# 针对 RimWorld 1.7 程序集编译通过（记录编译命令/结果）。
2. XML 语法/Def 引用检查。
3. RimWorld 1.7 启用模组启动，确认无红错；检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`）。
4. 游戏内验证：
   - 领袖与其他殖民者同地图同阵营：他人获得 +6 心情、对领袖 +25 好感。
   - 领袖本人不获得该心情。
   - 领袖倒地/精神崩溃/离开地图/死亡：效果消失。
   - 两名领袖同时在场：心情不叠加（仍为单一 +6）。
   - 拥有 `Miles_B_NaturalLeader` 的小人死亡：同地图其他殖民者获得 `领袖逝去` 减益，持续 6 天后消失；倒地/精神崩溃不触发；`Psychopath`/`Bloodlust` 不获得该减益。
5. 列出实际执行的检查项；未执行的测试不报为通过。

## 9. 批准与实现状态

已获玩家批准并已实现：含义 A、名称与 commonality 0.4、心情 +6、好感 +25、多领袖不叠加、生效条件（存活/未倒地/未精神崩溃/同地图）、引入小型 C# 程序集；第 5 条：哀悼 -12 / 6 天、同地图同阵营其他殖民者、同一领袖每人最多 1 条且不同领袖可叠加（上限 5）、`Psychopath`/`Bloodlust` 免疫、一条窄 Harmony Postfix + `brrainz.harmony` 依赖、第 5 节文案可用。

### 实测与修复记录（2026-12-26）
- 玩家在 RimWorld 1.7 实测：拥有领袖气质的小人被杀死时，未出现哀悼减益。
- 查 `Logs\Player.log` 定位到根因：Harmony 3.0.5 按**参数名**绑定 Postfix 参数；原版 1.7 目标方法 `PawnDiedOrDownedThoughtsUtility.TryGiveThoughts(Pawn victim, DamageInfo? dinfo, PawnDiedOrDownedThoughtsKind thoughtsKind)` 的参数名为 `victim` / `dinfo` / `thoughtsKind`，而补丁写成了 `deadPawn` / `dinfo` / `kind`，导致 `Parameter "deadPawn" not found`，静态构造异常、`PatchAll` 中止，整条补丁未生效。
- 修复：`Source/Harmony_LeaderDeathMourning.cs` 中 Postfix 参数名改为与 1.7 原版完全一致并重新编译 `1.7/Assemblies/MilesTraits.dll`；已用元数据核对两侧参数名一致。
- 修复后玩家再次于 RimWorld 1.7 实测，确认领袖身故哀悼减益正常出现。

### 静态验证（已执行）
1. 用本机 Roslyn 针对 RimWorld 1.7 程序集与 1.7 版 `0Harmony.dll` 编译 `Source/*.cs`，0 错误 0 警告；产物引用 `System.Private.CoreLib 10.0.0.0`、`Assembly-CSharp 1.7.9846.31964`、`0Harmony 3.0.0.0`。
2. 元数据核对：Postfix 参数名与 1.7 `TryGiveThoughts` 原版参数名逐字一致；`PawnDiedOrDownedThoughtsKind.Died = 0`，`Pawn.DropBeforeDying` 传入 `0` 后调用 `TryGiveThoughts`，此时 `victim.Map` 仍有效。
3. 仓库全部 XML 语法解析通过；日志中无本模组 Def/翻译配置错误。
4. 修复后 RimWorld 1.7 游戏内复测：玩家确认领袖身故哀悼减益正常；第 8 节其余逐项场景未逐一实测。



### v4 增强记录（2026-12-28）
- 玩家批准：在方案 A 基础上再增加 `MentalBreakThreshold -0.10`（-10% 崩溃临界值，更不易精神崩溃），保持 `defName` 不变并同步文档。
- 实现：为 `Miles_B_NaturalLeader` 增加常驻 `statOffsets`（`SocialImpact +0.10`、`NegotiationAbility +0.10`、`MentalBreakThreshold -0.10`），同步中英文文案与统计文档。
- 验证：已做 XML 静态解析检查；未在 RimWorld 1.7 内实测，未检查 `Player.log`。
