# 特性设计：战祸心魔（Miles_S_WarCalamityDemon）

## 1. 基本信息
- defName：`Miles_S_WarCalamityDemon`
- 档位：传奇（S）
- commonality：0.05
- 颜色：`#FFA030`（传奇橙）
- 目标版本：RimWorld 1.7

## 2. 定位与效果
- 定位：高风险近远战通用搏杀特性。常驻减伤与高疼痛阈值让其更能站场，但心魔带来心情负面；亲手击杀敌对目标会叠加“战祸”，换来更快出手与更高崩溃风险。
- 常驻（XML）：
  - `IncomingDamageFactor x0.69`（承伤系数 -31%，受伤降低 31%）
  - `PainShockThreshold +0.15`（疼痛休克阈值 +15%）
  - 心情 -4（`Miles_WarCalamityDemonMood`，`ThoughtWorker_AlwaysActive` + `requiredTraits`）

### 被动【战祸】
- 触发：持有者**亲手击杀**一名对其**敌对**的目标（`killed.HostileTo(killer)`）时获得 1 层。
- 目标范围：敌对的人类 / 动物 / 机械体均可触发（不按种族过滤，按敌对关系过滤）。
- 上限：5 层（Hediff `Miles_WarCalamity`，`severity = 层数`，`maxSeverity=5`）。
- 每层效果（按 severity 线性缩放）：
  - `MeleeCooldownFactor -0.05`（近战冷却时间 -5%/层）
  - `RangedCooldownFactor -0.05`（远程冷却时间 -5%/层）
  - `MentalBreakThreshold +0.05`（崩溃临界值 +5%/层，更易崩溃）
- 反馈：触发时弹出飘字“战祸”（Keyed：`Miles_WarCalamity_Triggered`）。
- 清除：睡觉/休息时清除全部层数（`Need_Rest.TickResting`）。
- 无主动按钮、无冷却按钮；击杀自动叠层。

## 3. 实现
- XML：
  - `1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`：TraitDef（statOffsets/statFactors + 描述）。
  - `1.7/Defs/HediffDefs/Miles_HediffDefs_WarCalamity.xml`：战祸 Hediff（severity 1~5，`multiplyStatChangesBySeverity=true`）。
  - `1.7/Defs/ThoughtDefs/Miles_Thoughts_WarCalamityDemon.xml`：常驻心情 -4。
- C#：`Source/Harmony_WarCalamity.cs`
  - `Patch_WarCalamity`：Postfix `RimWorld.RecordsUtility.Notify_PawnKilled(Pawn killed, Pawn killer)`（1.7 DLL 已核实签名）。
  - `Patch_WarCalamity_ClearOnSleep`：Postfix `RimWorld.Need_Rest.TickResting(float)`，睡觉/休息时清除战祸层数。
  - `HediffComp_TraitOwned`（通用，`Source/HediffComp_TraitOwned.cs`）：周期检查，若特性已被移除则清理残留战祸 Hediff（comp 上以 `<trait>` 声明归属特性）；特性临时被压制时保留层数。
- 语言：
  - `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`
  - `Languages/English/DefInjected/HediffDefs/Miles_WarCalamity.xml`
  - `Languages/English/DefInjected/ThoughtDefs/Miles_WarCalamityDemon.xml`
  - `Languages/ChineseSimplified/Keyed/Miles_WarCalamity.xml`
  - `Languages/English/Keyed/Miles_WarCalamity.xml`

## 4. 兼容/风险
- Harmony 目标 `RecordsUtility.Notify_PawnKilled(Pawn, Pawn)` 已按本机 RimWorld 1.7 `Assembly-CSharp.dll` 签名核实；未做游戏内实测。
- “敌对目标”按 `HostileTo(killer)` 判定；不要求目标必须为人类（含动物/机械体），符合玩家确认。
- `MentalBreakThreshold` 每层 +5% 会明显提高崩溃风险（5 层 +25%），与冷却收益并存，属玩家指定强度。
- 本特性只在击杀时写入/增加 Hediff；无持续轮询扫描（除 Hediff 自带低频 2500 tick 自检清理）。
