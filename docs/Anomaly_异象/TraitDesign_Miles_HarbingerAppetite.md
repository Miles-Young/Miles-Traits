# 厄兆胃口（Miles_Anomaly_HarbingerAppetite）设计说明

## 目标与玩家可见行为
- 新增异象风味特性 `Miles_Anomaly_HarbingerAppetite`（厄兆胃口 / harbinger appetite），commonality `0`（不参与随机抽取，由事件/任务/角色编辑器给予）。
- **名称颜色动画**：特性名（标签）颜色会**脉动**——以标签自带的红金 `#C55A2B`（异象档统一色）为基准，在「向黑变暗」与「向白变亮」之间呼吸，周期 3 秒、幅度 35%；**游戏暂停时动画随之静止**（时钟源为游戏 tick）。与「迷雾之主」共用同一套 `TraitLabelColorExtension` 声明，异象档两个特性观感统一。
- 常驻：进食速度 `-50%`（`EatingSpeed -0.50`）。
- 常驻：社交效果 `-50%`（`SocialImpact` statFactor `0.5`）。
- 常驻：饥饿速率 `+100%`（`TraitDegreeData.hungerRateFactor` = `2.0`；`TraitSet.HungerRateFactor` 从 1.0 起相乘，2.0 即 ×2）。
- 常驻：血液循环 `+37%`、消化能力 `+27%`（`PawnCapacityDef` `BloodPumping` / `Metabolism`）。PawnCapacity 无法由 `TraitDef` 直接改写，改由隐藏 Hediff `Miles_HarbingerFeralBody`（「非人体魄」）的 `stages.capMods` 提供，通过 `PassiveTraitHediffExtension` 随特性自动挂载/移除（复用「英雄气概」的同一套机制，不新增 C#）。
- **特殊机制小标题**：描述里的 `【非人品味】`（红金 `#C55A2B`）即下面这条免疫 + 「厄兆饱足」；**行为未改**，只是定名。
- 常驻免疫：免疫食用尸体/人肉相关负面进食心情（`AteCorpse`、`AteHumanlikeMeatDirect`、`AteHumanlikeMeatAsIngredient`、`AteRawHumanlikeMeat`、`AteRottenFood`），并免疫观察尸体、屠宰人类、穿戴死者衣物/人皮衣物相关负面心情（`ObservedLayingCorpse`、`ObservedLayingRottingCorpse`、`ButcheredHumanlikeCorpse`、`KnowButcheredHumanlikeCorpse`、`ButcheredHumanlikeCorpseOpinion`、`DeadMansApparel`、`HumanLeatherApparelSad`）。
  - 尸体范围：1.7 的 `Verse.Corpse` 是人和动物共用的唯一尸体类（原版 `AteCorpse` 文案为 "a dead creature"），因此上述免疫对**人畜尸体一律生效**；吃动物尸体同样会触发「厄兆饱足」。
  - 生吃屠宰后的动物肉/生鱼仍按原版给 `AteRawFood`（-7），本次未纳入免疫范围。
  - **扭曲肉**（异象 DLC 的 `Meat_Twisted`，进食时给 `AteTwistedMeat` -10）**经玩家确认不纳入免疫范围**，保持原版扣心情。
- 触发：仅当 pawn **直接食用尸体（Corpse）** 后触发（Harmony Postfix on `Thing.Ingested(Pawn ingester, float nutritionWanted)`；该方法为 RimWorld 1.7 的进食主入口，已在 `1.7.5041` 的 `Assembly-CSharp` 元数据中确认存在，调用方为 `RimWorld.Toils_Ingest.FinalizeIngest`，殖民者进食尸体必经此路径）。
- 触发效果：获得/刷新 `Miles_HarbingerSatiety`（厄兆饱足）1 天（60000 ticks，可刷新）。Buff 提供心情 `+6`（ThoughtWorker_Hediff）与伤口愈合速度 `x11.0`（`InjuryHealingFactor` factor `11.0`）。

## 实现方式（最小侵入）
1. XML：新增 TraitDef（`statOffsets` + `modExtensions` 里的 `TraitLabelColorExtension` 名称颜色动画声明），新增 HediffDef（`HediffWithComps` + `HediffComp_Disappears` + `InjuryHealingFactor` factor）与 ThoughtDef（`ThoughtWorker_Hediff`）。
2. 思绪免疫：**用特性自带的原生字段**，不再改原版 ThoughtDef：
   - 进食类：`TraitDegreeData.disallowedThoughtsFromIngestion`（`meatSource=Humanlike` → `AteRawFood` / `AteHumanlikeMeatDirect` / `AteHumanlikeMeatAsIngredient`），与原版 `Cannibal` 特性写法完全一致；只针对人肉，吃生肉/生鱼等非人肉仍照常给 `AteRawFood`。
   - 其余（`AteCorpse`、`AteRottenFood`、`AteRawHumanlikeMeat`、`ObservedLayingCorpse`、`ObservedLayingRottingCorpse`、`ButcheredHumanlikeCorpse`、`KnowButcheredHumanlikeCorpse`、`ButcheredHumanlikeCorpseOpinion`、`DeadMansApparel`、`HumanLeatherApparelSad`）：`TraitDegreeData.disallowedThoughts`，由 `ThoughtUtility.CanGetThought` → `TraitSet.IsThoughtDisallowed` 统一拦截。
   - **为什么不再改原版 ThoughtDef 的 `nullifyingTraits`**：该字段只在"思绪已存在后把心情归零"时被查（`Thought.MoodOffset` → `ThoughtUtility.ThoughtNullified`）；而进食类思绪走的是 `FoodUtility.TryAddIngestThought`，那里只查 `NullifyingGene` / `NullifyingHediff` / `NullifyingPrecept` 与 `TraitSet.IsThoughtFromIngestionDisallowed`，**根本不查 `nullifyingTraits`**——之前的 XML Patch 方案因此实测无效（吃人肉仍扣心情）。
3. C#：新增小范围 Harmony Postfix（`Thing.Ingested`），仅在“被摄入物是 Corpse 且摄入者拥有该特性”时添加/刷新 buff；null-safe，无反射/DefDatabase 构造期查询。

## 兼容性与风险
- 无 DLC 硬依赖；仅异象风味命名（参考 Harbinger Tree）。
- 免疫范围按用户确认扩展到观察尸体/屠宰/穿死者衣物/人皮相关负面心情；不包含正面食人思绪或其他非列出思绪。
- 愈合倍率为用户确认的 `x11.0`（很强）。
- 补丁目标已按 RimWorld 1.7 实际程序集校正：1.7 的 `Pawn` 上**不存在** `Notify_IngestedThing`，进食入口为 `Thing.Ingested(Pawn ingester, float nutritionWanted)`（非虚方法，`ThingWithComps` 只重写 `PrePostIngested`/`PostIngested`，因此打补丁不会被子类绕过）。原实现因目标缺失而被 `Prepare()` 静默跳过，导致“直接吃尸体获得厄兆饱足”永不触发，已修正。
- DLL 已用 Roslyn（`Microsoft.Net.Compilers.Toolset 4.14.0` + `Microsoft.NETCore.App.Ref 10.0.16`，net10.0 引用程序集）编译通过并安装到 `1.7/Assemblies/MilesTraits.dll`；游戏内行为仍需玩家实测确认。

## 验证计划（需实际执行）
- 编译：通过（本机无 .NET 10 SDK，改用官方 Roslyn 编译器包 `Microsoft.Net.Compilers.Toolset 4.14.0` + `Microsoft.NETCore.App.Ref 10.0.16`，`/nostdlib+` + net10.0 引用程序集，0 错误）。
- RimWorld 1.7 启动后检查日志无红错（1.7 日志路径：`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`）。
- 游戏内：特性显示；进食速度下降；社交效果减半；饥饿速率翻倍；健康面板「非人体魄」显示血液循环 137% / 消化能力 127%；吃尸体/人肉无对应负面心情；观察尸体/屠宰/穿死者衣物或人皮无对应负面心情；直接吃尸体后获得 1 天“厄兆饱足”（心情+6、愈合明显加速）；重复吃尸体刷新时长；非尸体食物不触发。
