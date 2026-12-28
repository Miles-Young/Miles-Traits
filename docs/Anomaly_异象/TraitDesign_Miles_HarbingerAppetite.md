# 厄兆胃口（Miles_Anomaly_HarbingerAppetite）设计说明

## 目标与玩家可见行为
- 新增稀有异象风味特性 `Miles_Anomaly_HarbingerAppetite`（厄兆胃口 / harbinger appetite），commonality `0.01`。
- 常驻：进食速度 `-50%`（`EatingSpeed -0.50`）。
- 常驻免疫：免疫食用尸体/人肉相关负面进食心情（`AteCorpse`、`AteHumanlikeMeatDirect`、`AteHumanlikeMeatAsIngredient`、`AteRawHumanlikeMeat`），并免疫观察尸体、屠宰人类、穿戴死者衣物/人皮衣物相关负面心情（`ObservedLayingCorpse`、`ObservedLayingRottingCorpse`、`ButcheredHumanlikeCorpse`、`KnowButcheredHumanlikeCorpse`、`ButcheredHumanlikeCorpseOpinion`、`DeadMansApparel`、`HumanLeatherApparelSad`）。
- 触发：仅当 pawn **直接食用尸体（Corpse）** 后触发（Harmony Postfix on `Thing.Ingested(Pawn ingester, float nutritionWanted)`；该方法为 RimWorld 1.7 的进食主入口，已在 `1.7.5041` 的 `Assembly-CSharp` 元数据中确认存在，调用方为 `RimWorld.Toils_Ingest.FinalizeIngest`，殖民者进食尸体必经此路径）。
- 触发效果：获得/刷新 `Miles_HarbingerSatiety`（厄兆饱足）1 天（60000 ticks，可刷新）。Buff 提供心情 `+6`（ThoughtWorker_Hediff）与伤口愈合速度 `x11.0`（`InjuryHealingFactor` factor `11.0`）。

## 实现方式（最小侵入）
1. XML：新增 TraitDef（仅 `statOffsets`），新增 HediffDef（`HediffWithComps` + `HediffComp_Disappears` + `InjuryHealingFactor` factor）与 ThoughtDef（`ThoughtWorker_Hediff`）。
2. Patch：在 `Patches/` 中对原版 ThoughtDef 条件追加 `nullifyingTraits`（不修改原版 Def 源文件）。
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
- 游戏内：特性显示；进食速度下降；吃尸体/人肉无对应负面心情；观察尸体/屠宰/穿死者衣物或人皮无对应负面心情；直接吃尸体后获得 1 天“厄兆饱足”（心情+6、愈合明显加速）；重复吃尸体刷新时长；非尸体食物不触发。
