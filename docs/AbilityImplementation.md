# 特殊能力实现手段总览（Miles' Traits）

> 目标版本：**RimWorld 1.7**
> 本文用途：把本模组所有“特殊能力”（除纯数值加成外的额外效果）的实现手段**分类归口**，并说明每类的**统一写法**（新增能力时直接照抄对应类别）。
> 数值/文本细节仍以各档位设计文档与实际 Def 为准；本文只讲**机制**。

---

## 1. 分类总表

| 类别 | 何时用 | 实现手段 | 数据载体 | 本模组实例 |
|---|---|---|---|---|
| **A. 纯 XML 数值** | 只改属性，无副作用 | `TraitDegreeData.statOffsets` / `statFactors` | XML | 绝大多数特性（包扎熟手、速建者、耐寒/耐热、播种熟手、灶台熟手、烹饪熟手、屠宰熟手、求生意志、无影灯下、兰心蕙性(常驻部分)、英雄气概(常驻部分)、血战(常驻部分)、丰饶之手(常驻部分)、奇迹医师、编织血肉、死境阻截、倾泻、战祸心魔(常驻部分)、医师道途×3） |
| **B. XML 心情 / 好感** | 心情或好感随条件变化 | `ThoughtDef` + 原版 `workerClass` + `requiredTraits`（+ `invert`） | XML | 早起鸟（`ThoughtWorker_IsDayForNightOwl` / `IsNightForNightOwl`）、裹身主义（`ThoughtWorker_NudistNude`）、战祸心魔（`ThoughtWorker_AlwaysActive`） |
| **C. 自定义 ThoughtWorker** | 心情/好感依赖**运行时集合**（同图有哪些人） | C# `ThoughtWorker` 子类 | C# | 领袖气质（心情 `ThoughtWorker_MilesNaturalLeaderMood`、好感 `ThoughtWorker_MilesNaturalLeaderOpinion`） |
| **D. 被动 Hediff（常驻载体）** | 需要一个**常驻可见**的载体承载无法用 `statOffsets` 表达的加值（如 `PawnCapacityDef`） | `TraitDef.modExtensions` → `PassiveTraitHediffExtension` → `HediffDef.stages.capMods` | XML + 通用同步器 | 英雄气概（意识 +30%）、牛寻思之力（`Miles_CattleThought`，severity=同伴数） |
| **E. 动态 Hediff（severity=数量）** | 加值随**动态数量**缩放（人数/层数） | `HediffDef` + `multiplyStatChangesBySeverity` + `HediffComp` 定期同步 severity | XML + C# | 牛寻思之力（同伴数，每 30 tick 同步）、战祸心魔（击杀层数 1~5） |
| **F. 概率被动（事件钩子）** | 某个**游戏事件**发生时按概率给效果 | `DefModExtension`（参数）+ Harmony `Postfix`/`Prefix` 挂在原版事件上 | XML + C# | 连珠 & 倾泻（共享 `ChainShotExtension`）、丰饶之手（`BountifulHandExtension`）、兰心蕙性·解语（`OrchidHeartJieyuExtension`）、奇迹医师（`TendUtility.DoTend`）、厄兆胃口（`Thing.Ingested`）、战祸心魔（`RecordsUtility.Notify_PawnKilled` + `Need_Rest.TickResting`） |
| **G. 主动技能** | 玩家**主动点击**释放 | `AbilityDef` + `CompAbilityEffect`（或 `AbilityComp` + 自定义 `gizmoClass`） | XML + C# | 肢体再生、生体复生（继承原版 `CompAbilityEffect_Resurrect`）、唤起迷雾、道途晋阶（`Command_MilesPathUpgrade`，不走原版施法 Job） |
| **H. StatPart 挂原版属性** | 加值是**按状态实时计算**的函数（不是常量） | `StatPart` 子类 + XML Patch 注入原版 `StatDef.parts` | C# + XML Patch | 血战·浴血（`StatPart_BathInBlood` 挂 `MeleeDamageFactor`） |
| **I. XML Patch（纯数据改写）** | 只需改原版 Def 的数据，不需要运行时逻辑 | `Patches/*.xml` 的 `PatchOperation*` | XML | 血战的「浴血」StatPart 挂载、夜猫子/裸体主义的对位互斥 |
| **J. 标签颜色动画** | 特性**名字的颜色**随时间变化 | `DefModExtension` + Harmony Postfix 改写 `Trait.Label`/`Trait.LabelCap` 返回串里的 `<color=#…>` | XML + C# | 迷雾之主（pulse 红色呼吸，暂停即静止） |

---

## 2. 统一后的公共设施（新增能力优先复用）

| 设施 | 文件 | 作用 |
|---|---|---|
| `MilesDefCache.Get<T>(defName)` | `Source/MilesUtility.cs` | **唯一**的 Def 解析入口：延迟解析 + 按类型/名称缓存；缺失的 Def 不入缓存 |
| `MilesDefCache.GetTraitsWithExtension<T>()` | 同上 | 列出所有带某类 `DefModExtension` 的 `TraitDef`（数据驱动被动用它自动生效） |
| `MilesTraitUtil.HasTrait(pawn, traitDef)` | 同上 | **唯一**的特性持有判定：1.7 原生 `TraitSet.HasTrait` 已把“被压制”视为不持有，与原生 `StatWorker` 跳过被压制特性加值的行为一致 |
| `MilesMote.ThrowText` / `ThrowTextKey` | 同上 | **唯一**的飘字输出入口（统一 Spawned/Map 判空与翻译） |
| `MilesHediffUtility.ApplyOrRefresh` | `Source/MilesHediffUtility.cs` | 给予或**重置** Hediff（按 `initialSeverity` 回满，用于按天衰减的 Hediff） |
| `MilesHediffUtility.ApplyOrRefreshTimed` | 同上 | 给予或**刷新计时** Hediff（用于 `HediffComp_Disappears` 定时消失的 Hediff） |
| `MilesAbilityUtility.ApplyCasterAndTargetHediffs` | `Source/MilesAbilityUtility.cs` | 主动技能“施法者代价 + 目标代价”统一写法 |
| `MilesAbilityUtility.IsValidHumanlikeTarget` | 同上 | 目标合法性统一判定（人类 + 有 `health`） |
| `HediffComp_TraitOwned` | `Source/HediffComp_TraitOwned.cs` | 特性拥有的 Hediff 在特性**被移除**时自动清理（comp 上声明 `trait`）；临时压制特性时保留层数 |
| `TraitLabelColorExtension` + `Patch_TraitLabel` / `Patch_TraitLabelCap` | `Source/TraitLabelColor.cs` | 特性名颜色的时间动画（pulse / hue），逐特性声明 |
| `PassiveTraitHediffExtension` + `MilesPassiveTraitHediffUtility` | `Source/PassiveTraitHediff.cs` | 特性↔被动 Hediff 的挂载/移除同步（特性变更、读档、角色编辑器增删时幂等执行） |
| `MilesTraitAbilityUtility` | `Source/Harmony_TraitAbilities.cs` | 特性授予/移除时的主动技能授予与回收（含角色编辑器兼容） |

---

## 3. 各类的“标准写法”

### A. 纯 XML 数值
```xml
<TraitDef>
  <defName>Miles_X_Foo</defName>
  <commonality>0.1</commonality>
  <degreeDatas><li>
    <label>&lt;color=#FFD700&gt;名称&lt;/color&gt;</label>
    <description>…</description>
    <statOffsets><SomeStat>0.1</SomeStat></statOffsets>
    <statFactors><OtherStat>0.69</OtherStat></statFactors>
  </li></degreeDatas>
</TraitDef>
```

### B. XML 心情 / 好感
复用原版 worker，用 `requiredTraits` 绑定特性；用 `invert` 取反（裹身主义）。
```xml
<ThoughtDef>
  <defName>Miles_X_Mood</defName>
  <workerClass>ThoughtWorker_NudistNude</workerClass>
  <requiredTraits><li>Miles_X_Foo</li></requiredTraits>
  <stages><li><label>…</label><description>…</description><baseMoodEffect>-4</baseMoodEffect></li></stages>
</ThoughtDef>
```

### C. 自定义 ThoughtWorker
继承 `ThoughtWorker`，覆写 `CurrentStateInternal`（心情）或 `CurrentSocialStateInternal`（好感）；
**必须缓存**：用 `MilesNaturalLeaderUtility.ActiveLeadersOnMap` 那样的按 (地图, 派系, tick) 缓存，避免每次重建 `MapPawns.FreeColonists`。

### D. 被动 Hediff（常驻载体）
```xml
<!-- TraitDef -->
<modExtensions><li Class="MilesTraits.PassiveTraitHediffExtension">
  <hediff>Miles_X_Carrier</hediff>
</li></modExtensions>
<!-- HediffDef：capMods 承载 PawnCapacityDef 加值 -->
<stages><li><minSeverity>0</minSeverity>
  <capMods><li><capacity>Consciousness</capacity><offset>0.3</offset></li></capMods>
</li></stages>
```

### E. 动态 Hediff（severity=数量）
`HediffDef` 写 `multiplyStatChangesBySeverity=true`，数值写在 stage 的 `statOffsets`；
severity 由 `HediffComp` 定期同步（数量类）或由事件直接加减（层数类）；
**特性被移除时**用 `HediffCompProperties_TraitOwned`（`<trait>` 指向特性）自动清理。

### F. 概率被动（事件钩子）
```csharp
// 1) 参数走 DefModExtension（XML 可调）
public class XExtension : DefModExtension { public float chance = 0.13f; }
// 2) 补丁：先判“持有特性”，再判概率，最后施加
[HarmonyPatch(typeof(SomeVanilla), nameof(SomeVanilla.SomeEvent))]
internal static class Patch_X
{
    private static void Postfix(/* 原版参数名 */)
    {
        TraitDef traitDef = MilesDefCache.Get<TraitDef>("Miles_X_Foo");
        if (!MilesTraitUtil.HasTrait(pawn, traitDef)) return;   // 早退，不给无关小人加开销
        XExtension ext = traitDef.GetModExtension<XExtension>();
        if (ext == null || ext.chance <= 0f || !Rand.Chance(ext.chance)) return;
        …
    }
}
```
**约定**：早退优先、参数用原版**参数名**（Harmony 3 按名绑定）、异常只记日志不抛。

### G. 主动技能
`AbilityDef`（冷却/图标/目标参数）+ `comps` 里放 `CompProperties_*`；
行为写在 `CompAbilityEffect` 子类（`Valid` 判目标合法性、`Apply` 施加）；
若要复用原版行为（如复活的提示与闪光），**继承**原版 comp（如 `CompAbilityEffect_Resurrect`）再扩展；
纯 UI 型按钮（不进原版施法流程）用 `gizmoClass` 指定自定义 `Command_Ability`（道途晋阶）。
**约定**：能力附带的 Hediff 统一用 `MilesAbilityUtility.ApplyCasterAndTargetHediffs`。

### H. StatPart
```csharp
public class StatPart_X : StatPart
{
    public override void TransformValue(StatRequest req, ref float val) { … }
    public override string ExplanationPart(StatRequest req) { … }   // 走 Keyed 文案
}
```
挂载用 `Patches/*.xml`（`PatchOperationAdd` 追加到原版 `StatDef.parts`）；
**必须**用 `MilesTraitUtil.HasTrait` 判定（被压制特性不生效），并覆写 `ExplanationPart` 输出解释。

### I. XML Patch
只改原版 Def 数据（如 `<label>`、`<statFactors>`）时，用 `Patches/` 下的 `PatchOperation*`；**但如果目的是"用自己的特性屏蔽某个原版思绪"，要用特性自带的 `disallowedThoughts` / `disallowedThoughtsFromIngestion`**（见机制 A），不要去改原版 ThoughtDef 的 `nullifyingTraits`——原版 `FoodUtility.TryAddIngestThought` 根本不查它。
不要直接改原版文件；跨模组补丁加 `PatchOperationFindMod` 或用 `LoadFolders.xml` 条件加载。

### J. 标签颜色动画
Unity 富文本的 `<color=#RRGGBB>` 是**静态**的，1.7 没有原生动画机制；
要动颜色只能在**每次取用特性名时重写标签串里的颜色段**。

1.7 实测（`Assembly-CSharp.dll` 元数据）的取名链路：
`Trait.Label` / `Trait.LabelCap` → `TraitDegreeData.GetLabelFor(gender)` / `GetLabelCapFor(gender)` → 原始 label 串。

**补丁打在链路末端的普通方法（`TraitDegreeData.GetLabelFor/GetLabelCapFor`，参数 `Gender`）上**，而不是打在
`Trait.get_Label` / `get_LabelCap` 上：
- `Trait.get_Label` / `get_LabelCap` 是**极小的 getter**，JIT 很可能内联，导致打在它们身上的补丁**永远不被调用**
  （本次实测就是这种情况：补丁无报错，但界面毫无变化）；
- Harmony 3.0 对内建 getter 直接打补丁有已知限制（别的模组在日志里踩到过 `NullReferenceException`）；
- 末端方法是带分支的普通方法，不会被内联，补丁可靠生效。

同时保留 `Trait.get_Label` / `get_LabelCap` 作为**兜底层**；为避免两层重复放大，改写是**幂等**的：
只有当串里的颜色值等于该特性自身 label 的原始色值时才改写，已经是动画色的串会被跳过。

```xml
<!-- TraitDef：逐特性声明，只有声明了扩展的特性才动画 -->
<modExtensions>
  <li Class="MilesTraits.TraitLabelColorExtension">
    <mode>pulse</mode>   <!-- pulse=明暗呼吸 / hue=色相流转 -->
    <clock>game</clock>  <!-- game=暂停即静止 / realtime=暂停也继续动 -->
    <period>3</period>   <!-- 周期（秒） -->
    <amplitude>0.35</amplitude>
  </li>
</modExtensions>
```

约定：
- **基准色不另存**：直接解析标签里已有的 `<color=#…>`，避免两处颜色配置打架。
- **不做通道缩放**：饱和色（如 `#FF0000`）的红通道已是 255，缩放会被钳制而几乎看不出变化；改为「暗端混向黑、亮端混向白」。
- **改 getter 链末端而不是改绘制路径**：尺寸计算（`CalcSize`）与实际绘制用同一字符串，不会出现文字与框宽不一致。
- **缓存**：按 (特性, 原标签串) 缓存改写结果；动画相位**量化成 64 步/周期**（相位查预计算的正弦表，无逐次三角函数），同一相位内直接复用缓存字符串。
- **时钟**：`clock=game` 用游戏 tick（暂停即静止）；`clock=realtime` 用真实时间（暂停也继续动）；**没有游戏时**（主菜单、角色编辑器）自动退回真实时间。
- **自检日志**：首次改色时输出 `[Miles' Traits] Trait label color active: <defName>`，便于在 `Player.log` 确认是否生效。
- **只对"持有该特性的实例"生效**：`TraitDef` 层面的静态列表（如角色编辑器的特性选择列表）读的是 Def 的原始标签，不经过这条路径，因此不会动画。

##### 性能（逐帧路径，必须守住）

补丁挂在**所有界面都会走到的取名方法**上，所以代价必须按"最坏情况"算。实测（1.7 `Assembly-CSharp.dll` IL）：

| 项 | 实测结果 | 处置 |
|---|---|---|
| `Verse.Find.TickManager` | `call Current.get_Game` → `ldfld Game.tickManager` → `ret`，**两次字段读取**，无 LINQ、无 `Find.All` 扫描 | 安全；但 `Current.gameInt` 在无游戏时为 null，而 `Find.TickManager` **不做 null 检查会抛 NRE** |
| `Verse.Current.get_Game` | `ldsfld Current.gameInt` → `ret` | 直接读，**不会抛异常** |
| `Verse.Game.tickManager` | 在 `Game::.ctor` 里 `new TickManager()` 赋值 | 只要 `Game` 存在就非 null |
| `Verse.TickManager.TicksGame` | `ldfld ticksGameInt` | 实例字段读取，最便宜 |

**因此时钟读取必须先判 `Current.Game == null`，再取 `Find.TickManager`**：
否则在主菜单 / 角色编辑器里每绘制一次特性名就抛一次 `NullReferenceException` 并被 `catch` 吃掉——
在 Mono 里一次异常的代价是几微秒到几十微秒，比正常路径贵三个数量级。
同时 `TickManager` 实例缓存起来（游戏对象换了就重新解析），稳态下时钟读取 = 2 次字段读 + 1 次引用比较。

其他守则：
- **无扩展的特性尽早返回**：先查 `TraitDef` 缓存 → 拿不到扩展立刻返回，只付出一次字典查询。
- **动画相位置信化**：相位分成 64 步/周期，**同一相位内不重建字符串**；只有相位变了才新建一次字符串。
  周期 3 秒 ⇒ 每秒约 21 次重建，每次 1 个约 30 字符的字符串（≈1.5 KB/s 的垃圾），可忽略。
- **缓存有上界**：每个标签最多 64 个字符串（量化步数），不会随时间增长。
- **`hue` 模式的相位必须先取模**：否则步号会随时间无限增长，字典会无界膨胀（旧实现有这个隐患，现已修掉）。

---

## 4. 新增能力时的选型决策树

1. 只是改数值 → **A**（XML）。
2. 只是心情/好感，且条件能用原版 worker 表达 → **B**；条件依赖运行时集合 → **C**。
3. 需要常驻可见的载体（能力值、健康面板展示）→ **D** 或 **E**。
4. 需要在某个游戏事件上按概率触发 → **F**。
5. 玩家主动释放 → **G**。
6. 加值是“按状态实时算出来的函数” → **H**。
7. 只需改原版 Def 的数据 → **I**。
8. 特性**名字的颜色**要随时间变 → **J**（Unity 富文本颜色标签是静态的，只能在每次取用标签时重写字符串）。

---

## 5. 统一后的结构变化（2027-01）

- 新增 `Source/MilesUtility.cs`（`MilesDefCache` / `MilesTraitUtil` / `MilesMote`）、
  `Source/MilesAbilityUtility.cs`、`Source/HediffComp_TraitOwned.cs`。
- 各特性原先各自维护的“延迟解析 Def 样板”（静态字段 + `resolved` 标志 + `GetNamedSilentFail`）统一到 `MilesDefCache`。
- 各处重复的 `pawn.story.traits.HasTrait(...)` 统一到 `MilesTraitUtil.HasTrait`。
- 解语/厄兆饱足两套私有 “AddHediff + 刷新 `ticksToDisappear`” 统一到 `MilesHediffUtility.ApplyOrRefreshTimed`。
- 连珠/倾泻/丰饶之手/解语/奇迹医师/厄兆胃口/战祸心魔/道途晋阶的飘字统一到 `MilesMote`。
- 战祸心魔的专属清理 comp 换成通用 `HediffComp_TraitOwned`（`trait` 在 XML 里声明）。
- 肢体再生/生体复生共用的“施法者代价 + 目标代价”统一到 `MilesAbilityUtility`。
