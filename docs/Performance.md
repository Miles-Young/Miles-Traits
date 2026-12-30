# 运行期性能与代码审计（Miles' Traits）

> 目标版本：RimWorld 1.7　|　最后审计：2026-12-30
>
> 本文记录本模组所有 Harmony 补丁 / `StatPart` / `HediffComp` / `ThoughtWorker` 的**调用频率**与**成本**，以及已做的优化。
> 目的：后续加特性时能直接查表，避免把逐帧逻辑放进热路径。

## 1. 调用频率分级

| 频率 | 触发点 | 本模组涉及处 | 成本与处理 |
|---|---|---|---|
| **逐帧**（UI 每帧读取） | `Command.Tooltip` / `TopRightLabel`、`AbilityComp.GizmoDisabled` | 道途晋阶 `Command_MilesPathUpgrade` / `CompAbility_MilesPathUpgrade` | **已优化**：改为按小人缓存（`ConditionalWeakTable` + 60 tick 刷新），稳态下每秒只重建一次字符串 |
| **逐 tick**（每小人每 tick） | `HediffComp.CompPostTick` | 牛寻思 `HediffComp_CattleThoughtSync` | 只做计数器递减；**每 30 tick** 才真正重算同伴数 |
| **属性求值时**（近战命中、UI 刷新等） | `StatPart.TransformValue` | 血战·浴血 `StatPart_BathInBlood`（挂 Core `MeleeDamageFactor.parts`） | 扫描该小人的 Hediff 列表（通常个位数）并逐个判定 `Hediff_Injury` + `IsPermanent`；非逐 tick 路径，评估次数与战斗频率同阶，**维持现状** |
| **情绪 / 好感刷新** | `ThoughtWorker` | 领袖气质 `ThoughtWorker_MilesNaturalLeaderMood` / `...Opinion` | 心情工人每殖民者一次、好感工人每"小人对"一次；**已优化**：`MilesNaturalLeaderUtility` 按 (地图, 派系, tick) 缓存领袖列表，避免 `MapPawns.FreeColonists` 每次访问都重建列表 |
| **事件驱动**（低频） | `QuestManager.Notify_PlantHarvested`、`Thing.Ingested`、`TendUtility.DoTend`、`Pawn_InteractionsTracker.TryInteractWith`、`PawnDiedOrDownedThoughtsUtility.TryGiveThoughts` | 丰饶之手、厄兆胃口、奇迹医师、兰心蕙性·解语、领袖 mourning | 都是"有对应特性才继续"的早退结构，成本可忽略 |
| **特性变更时** | `TraitSet.GainTrait` / `RecacheTraits`、`Pawn.ExposeData` | `Harmony_TraitAbilities.cs`、`PassiveTraitHediff.cs` | 幂等同步（授予能力 + 挂载/摘除被动 Hediff）；`PassiveTraitHediff.EnsureCache()` 只扫一次全部 `TraitDef` 后缓存 |
| **读档时** | `Pawn.ExposeData` | 同上 | 延后到 `story` 与 `health` 都反序列化完成后再同步被动 Hediff |

## 2. 已做的优化（2026-12-30）

1. **道途晋阶 UI 缓存**（`Source/MilesPathUpgrade.cs`）
   - 原本 `GizmoDisabled` / `TopRightLabel` / `Tooltip` 逐帧重建：每次遍历特性、分配 `List<Trait>`、多次 `Translate()` + `string.Format` + `StringBuilder`。
   - 现在：按小人缓存链状态、能否晋阶、原因、右上角标签与 tooltip 文本；`ConditionalWeakTable` 持有（死人自动回收）；**最多每 60 tick 刷新一次**；`OpenConfirmDialog` / `ExecuteUpgrade` **强制刷新**，保证确认时重新校验、不会连跳两阶。
2. **领袖气质领袖列表缓存**（`Source/MilesLeaderDefs.cs`）
   - 原本单槽缓存（map + faction + tick），两张地图交替查询会每次失效重建。
   - 现在：每个 (地图, 派系) 一个缓存条目，超过 16 条整体清空，避免残留地图导致的无界增长。
3. **牛寻思同伴计数不再分配**（`Source/Hediff_MugirlRuminance.cs`）
   - 原本每次同步都 `new List<Pawn>(colonists)` 复制一份快照（`MapPawns.FreeColonists` 是共享缓存列表，每次访问都会清空重填）。
   - 现在：按索引遍历共享列表 + 整体 try/catch（失败按"本 tick 无变化"处理），**零分配**。
   - 悬停提示不再重新计数：**severity 本身就是同伴数**，直接取用（悬停提示逐帧重建）。
4. **异常不炸被动**（同上）
   - RimWorld 里 hediff 的 tick 抛异常会**直接移除该 hediff**（等于被动静默失效），因此计数与同步都包了 try/catch。

## 3. 约定（新增特性时遵守）

- **不要把逐帧逻辑放进 `Command` / `AbilityComp` 属性**：UI 每帧读取 tooltip / 标签 / disabled 状态，必须缓存。
- **不要在 `StatPart` / `ThoughtWorker` 里做无上限的分配**：属性求值与情绪刷新都可能高频触发；需要集合就复用静态缓存。
- **遍历 `MapPawns.FreeColonists` 之前先想清楚**：它是共享缓存列表，每次访问都会重建；要么自己缓存，要么按索引 + try/catch 遍历。
- **`HasTrait` 很便宜**（O(该小人特性数)），可以直接用；`HasNonSuppressedTrait` 更贵（带基因覆盖判定），只在必要时用。
- **Harmony 补丁一律早退**：先判"是否有对应特性"再干活，避免给无关小人/无关作业增加开销。
- **被动 Hediff 的 severity 尽量承载动态数值**：用 `multiplyStatChangesBySeverity` 把"份数"编码进 severity，天然随人数变化，也能在健康面板上直接显示当前实际值。
