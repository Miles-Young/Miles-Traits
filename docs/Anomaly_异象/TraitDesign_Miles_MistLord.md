# 迷雾之主（Miles_Anomaly_MistLord）设计说明

## 目标与玩家可见行为
- 新增异象风味特性 `Miles_Anomaly_MistLord`（迷雾之主 / mist lord），commonality `0`（不参与随机抽取，由事件/任务/角色编辑器给予），归入异象（Anomaly）档。
- 常驻：移动速度 `+0.5`（`MoveSpeed` statOffset `0.5`；原版 `SpeedOffset` 特性最高只到 `0.4`）。
- 常驻：社交影响力 `-25%`（`SocialImpact` statFactor `0.75`）。
- 特殊增益：不受**灰帷**（`GrayPall`，Anomaly 游戏条件/天气，思绪 -3 / 暴露 -6）与**死灵尘**（`DeadlifeDust`，气体，思绪 -4/-8/-12）造成的负面心情影响。
- 主动技能**唤起迷雾**（`Miles_SummonMist`）：在自身周围释放**半径 5 格**的死灵尘；被死灵尘笼罩的尸体可能被唤醒为游荡者。冷却 5 天（`300000` ticks）。

## 实现方式（最小侵入）
1. XML（`1.7/Defs/TraitDefs/Miles_TraitDefs_Anomaly.xml`）：
   - `TraitDef` 带 `MayRequire="Ludeon.RimWorld.Anomaly"` —— 无异象 DLC 时该特性整个不出现（`Verse.LoadedModManager.ParseAndProcessXML` 会读取 Def 元素上的 `MayRequire` 属性并用 `ModLister.AllModsActiveNoSuffix` 校验）。
   - `statOffsets` / `statFactors` 表达常驻数值；`abilities` 挂 `Miles_SummonMist`。
2. XML（`1.7/Defs/AbilityDefs/Miles_AbilityDefs_SummonMist.xml`）：`AbilityDef` 同样带 `MayRequire`，`verbProperties` 参照原版 Anomaly 的 `ReleaseDeadlifeDust`（`targetRequired=false`、`targetable=false`、`canTargetSelf=true`、`drawAimPie=false`）。
3. XML（`1.7/Patches/Miles_Patch_MistLordNullify.xml`）：对 `GrayPall` 与 `DeadlifeDust` 两个 `ThoughtDef` 追加 `nullifyingTraits`（`Miles_Anomaly_MistLord`），不修改原版 Def 源文件。
   - 分支结构与厄兆胃口补丁一致：`nullifyingTraits` 不存在时整体新增该元素，已存在时**只追加 `<li>` 子元素**（若在已存在的列表里再塞一层同名元素，Verse 会静默忽略，免疫将完全不生效）。
   - 无异象 DLC 时原版这两个 ThoughtDef 根本不存在，补丁的 xpath 匹配不到任何东西，自然成为空操作。
4. C#（`Source/CompAbilityEffect_MilesSummonMist.cs`）：自定义 `CompAbilityEffect`，遵循本模组既有约定（类放在全局命名空间，XML 用 `Class="CompProperties_MilesSummonMist"` 引用）。
   - `GasUtility.AddGas(center, map, GasType.DeadlifeDust, radius)` —— 该重载按 `GenRadial.NumCellsInRadius(radius)` 给半径内**每一格**加 2 点气体，因此「半径 5 格」是精确的；原版 `CompProperties_AbilityReleaseGas` 只有 `cellsToFill`（气体量），没有半径参数，无法做到精确半径。
   - `GasUtility.AddDeadifeGas(center, map, caster.Faction, corpseGasAmount)` —— 保留原版「死灵尘标记尸体、可被唤醒为游荡者」的行为；该函数内部用 `GasGrid.EstimateGasDiffusion` 估算扩散范围，因此尸体被唤醒的范围由 `corpseGasAmount` 决定（默认 2，**经玩家确认保持不变**，需调整时改 AbilityDef 即可，无需重编 DLL）。

## 兼容性与风险
- **硬依赖异象 DLC**：特性与能力都用 `MayRequire="Ludeon.RimWorld.Anomaly"` 限定，无异象时不会出现；`GasUtility.AddDeadifeGas` 自身也带 `ModsConfig.AnomalyActive` 判断。About.xml 未把异象声明为强制依赖，仅在文档中说明。
- 免疫只覆盖**思绪**层面的负面心情：异象的灰帷与死灵尘对 pawn 的其他影响（灰帷的天气/游戏条件本身、气体造成的其他效果）不通过这两个思绪生效，本特性不改变它们。
- `SocialImpact` 是 Core 内的 `StatDef`（`StatDefOf.SocialImpact`），原版特性未使用它，但该 Stat 本身可用；影响的是「他人评价对心情的影响幅度」，不等于「别人对你的好感下降」。
- 技能会让附近尸体被唤醒为游荡者（游荡者只攻击敌人），属于原版死灵尘的既定行为，使用前需知情。

## 验证计划（需实际执行）
- 编译：`Microsoft.Net.Compilers.Toolset 4.14.0` + `Microsoft.NETCore.App.Ref 10.0.16`，net10.0 引用程序集，0 错误。
- RimWorld 1.7（启用异象 DLC）启动后检查 `Logs\Player.log` 无红错，且无 `Could not load reference to ... Miles_Anomaly_MistLord`。
- 游戏内：
  - 特性出现在生成列表（异象档位，commonality 0，不参与随机抽取），中文名「迷雾之主」。
  - 移动速度面板显示 +0.5；社交影响面板显示 -25%。
  - 处于灰帷天气中无「灰帷」负面心情；站在死灵尘中无「死灵尘」负面心情。
  - 释放「唤起迷雾」后，自身周围半径 5 格出现死灵尘（可见雾状覆盖），5 天冷却；重复释放会刷新冷却。
  - 无异象 DLC 的存档里不出现该特性，且加载日志无错。
