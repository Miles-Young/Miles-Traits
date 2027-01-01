# 运行期性能与代码审计（Miles' Traits）

> 目标版本：RimWorld 1.7　|　最后审计：2026-12-30
>
> 本文记录本模组所有 Harmony 补丁 / `StatPart` / `HediffComp` / `ThoughtWorker` 的**调用频率**与**成本**，以及已做的优化。
> 目的：后续加特性时能直接查表，避免把逐帧逻辑放进热路径。

## 1. 调用频率分级

| 频率 | 触发点 | 本模组涉及处 | 成本与处理 |
|---|---|---|---|
| **逐帧**（UI 每帧读取） | `Command.Tooltip` / `TopRightLabel`、`AbilityComp.GizmoDisabled`、`TraitDegreeData.GetLabelFor` / `GetLabelCapFor` | 道途晋阶 `Command_MilesPathUpgrade` / `CompAbility_MilesPathUpgrade`；特性名颜色动画 `Patch_TraitDegreeDataGetLabelFor` / `...GetLabelCapFor`（+ `Patch_TraitLabel` / `Patch_TraitLabelCap` 兜底） | **已优化**：道途晋阶改为按小人缓存（`ConditionalWeakTable` + 60 tick 刷新），稳态下每秒只重建一次字符串。颜色动画：按 (特性, 原标签串) 缓存改写结果；相位量化成 **64 步/周期**并查预计算正弦表，**同一相位不重建字符串**（周期 3 秒 ⇒ 约 21 次/秒，每次 1 个短字符串）；无扩展的特性只多一次字典查询就早退 |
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

## 2.1 特性名颜色动画的成本（2026-01-01 实测）

补丁挂在**所有界面都会走到的取名方法**上，属于最热的路径之一，因此逐项做了 1.7 IL 实测：

| 项 | 实测（`Assembly-CSharp.dll` IL） | 结论 |
|---|---|---|
| `Verse.Find.TickManager` | `call Current.get_Game` → `ldfld Game.tickManager` → `ret` | 两次字段读取，没有 LINQ / `Find.All` 全资源扫描 |
| `Verse.Current.get_Game` | `ldsfld Current.gameInt` → `ret` | 静态字段读取，**不会抛异常** |
| `Verse.Game.tickManager` | `Game::.ctor` 里 `new TickManager()` 后赋值 | 只要 `Game` 存在就非 null |
| `Verse.TickManager.TicksGame` | `ldfld ticksGameInt` | 最便宜的一条 |

**踩到的坑**：`Find.TickManager` **不做 null 检查**，而 `Current.gameInt` 在没有游戏时（主菜单、角色编辑器）是 null。
早期实现直接调 `Find.TickManager` 并靠 `catch` 兜底 ⇒ 在主菜单/角色编辑器里**每绘制一次特性名就抛一次异常**，
Mono 里一次异常比正常路径贵三个数量级。
**现行做法**：先读 `Current.Game`（静态字段读，不会抛）判 null，再取 `Find.TickManager`；并缓存 `TickManager` 实例（换游戏才重新解析）。
稳态下时钟读取 = 2 次字段读 + 1 次引用比较。

其余成本控制：
- 无扩展的特性在第一次字典查询后就早退（不读时钟、不碰字符串）。
- 相位量化 64 步/周期 + 预计算正弦表：**同一相位不重建字符串**，每秒约 21 次短字符串分配（≈1.5 KB/s）。
- 缓存有上界（每标签 ≤ 64 个字符串），不会随时间增长。
- `hue` 模式的相位先取模，避免步号无限增长导致字典无界膨胀。

## 3. 约定（新增特性时遵守）

- **不要把逐帧逻辑放进 `Command` / `AbilityComp` 属性**：UI 每帧读取 tooltip / 标签 / disabled 状态，必须缓存。
- **不要在 `StatPart` / `ThoughtWorker` 里做无上限的分配**：属性求值与情绪刷新都可能高频触发；需要集合就复用静态缓存。
- **遍历 `MapPawns.FreeColonists` 之前先想清楚**：它是共享缓存列表，每次访问都会重建；要么自己缓存，要么按索引 + try/catch 遍历。
- **`HasTrait` 很便宜**（O(该小人特性数)），可以直接用；`HasNonSuppressedTrait` 更贵（带基因覆盖判定），只在必要时用。
- **Harmony 补丁一律早退**：先判"是否有对应特性"再干活，避免给无关小人/无关作业增加开销。
- **被动 Hediff 的 severity 尽量承载动态数值**：用 `multiplyStatChangesBySeverity` 把"份数"编码进 severity，天然随人数变化，也能在健康面板上直接显示当前实际值。

## 4. 公共设施（新增能力时直接复用，不要重复造）

| 设施 | 用途 | 位置 |
|---|---|---|
| `MilesDefCache.Get<T>(defName)` | 唯一的 Def 解析入口（延迟解析 + 缓存） | `Source/MilesUtility.cs` |
| `MilesDefCache.GetTraitsWithExtension<T>()` | 列出所有带某类 `DefModExtension` 的特性（数据驱动被动自动生效） | 同上 |
| `MilesTraitUtil.HasTrait(pawn, traitDef)` | 唯一的特性持有判定（被压制视为不持有，与原生一致） | 同上 |
| `MilesMote.ThrowText` / `ThrowTextKey` | 唯一的飘字输出入口 | 同上 |
| `MilesHediffUtility.ApplyOrRefresh` | 给予/重置 Hediff（按天衰减型） | `Source/MilesHediffUtility.cs` |
| `MilesHediffUtility.ApplyOrRefreshTimed` | 给予/刷新计时 Hediff（`Disappears` 型） | 同上 |
| `MilesAbilityUtility.ApplyCasterAndTargetHediffs` | 主动技能的"施法者代价 + 目标代价" | `Source/MilesAbilityUtility.cs` |
| `MilesAbilityUtility.IsValidHumanlikeTarget` | 主动技能目标合法性判定 | 同上 |
| `HediffComp_TraitOwned` | 特性拥有的 Hediff 在特性**被移除**时自动清理（临时压制时保留层数） | `Source/HediffComp_TraitOwned.cs` |
| `TraitLabelColorExtension` + `Patch_TraitDegreeDataGetLabelFor` / `...GetLabelCapFor`（+ `Patch_TraitLabel` / `Patch_TraitLabelCap` 兜底） | 特性名颜色动画（仅声明了扩展的特性） | `Source/TraitLabelColor.cs` |
| `PassiveTraitHediffExtension` | 特性↔被动 Hediff 的挂载/移除同步 | `Source/PassiveTraitHediff.cs` |

> 机制分类与各类标准写法见 `docs/AbilityImplementation.md`。
