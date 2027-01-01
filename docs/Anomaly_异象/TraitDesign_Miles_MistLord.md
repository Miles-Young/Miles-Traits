# 迷雾之主（Miles_Anomaly_MistLord）设计说明

## 目标与玩家可见行为
- 新增异象风味特性 `Miles_Anomaly_MistLord`（迷雾之主 / mist lord），commonality `0`（不参与随机抽取，由事件/任务/角色编辑器给予），归入异象（Anomaly）档。
- 常驻：移动速度 `+0.5`（`MoveSpeed` statOffset `0.5`；原版 `SpeedOffset` 特性最高只到 `0.4`）。
- 常驻：社交影响力 `-25%`（`SocialImpact` statFactor `0.75`）。
- 特殊增益：不受**灰帷**（`GrayPall`，Anomaly 游戏条件/天气，思绪 -3 / 暴露 -6）与**死灵尘**（`DeadlifeDust`，气体，思绪 -4/-8/-12）造成的负面心情影响。
- 主动技能**唤起迷雾**（`Miles_SummonMist`）：在自身周围释放**半径 5 格**的死灵尘；被死灵尘笼罩的尸体可能被唤醒为游荡者。冷却 5 天（`300000` ticks）。
- **名称颜色动画**：特性名（标签）颜色会**脉动**——以标签自带的红金 `#C55A2B`（异象档统一色）为基准，在「向黑变暗」与「向白变亮」之间呼吸，周期 3 秒、幅度 35%；**游戏暂停时动画随之静止**（时钟源为游戏 tick，`clock=realtime` 可改为暂停也继续动）。
  - 该名称出现在**所有显示特性名的界面**：角色卡（Character 页签）、社会卡、成长时刻选择框、属性说明与各类 tooltip。
  - 颜色动画是**逐特性声明**的（只有带 `TraitLabelColorExtension` 的特性才动画，其余特性完全不受影响）。
  - 加载后可在 `Player.log` 搜 `[Miles' Traits] Trait label color active:` 确认是否生效。
  - **动画只作用于"持有该特性的实例"**：角色卡、社会卡、tooltip 读的是实例名（会动画）；角色编辑器的**特性列表**读的是 Def 原始标签（不动画）。

## 实现方式（最小侵入）
1. XML（`1.7/Defs/TraitDefs/Miles_TraitDefs_Anomaly.xml`）：
   - `TraitDef` 带 `MayRequire="Ludeon.RimWorld.Anomaly"` —— 无异象 DLC 时该特性整个不出现（`Verse.LoadedModManager.ParseAndProcessXML` 会读取 Def 元素上的 `MayRequire` 属性并用 `ModLister.AllModsActiveNoSuffix` 校验）。
   - `statOffsets` / `statFactors` 表达常驻数值；`abilities` 挂 `Miles_SummonMist`。
2. XML（`1.7/Defs/AbilityDefs/Miles_AbilityDefs_SummonMist.xml`）：`AbilityDef` 同样带 `MayRequire`，`verbProperties` 参照原版 Anomaly 的 `ReleaseDeadlifeDust`（`targetRequired=false`、`targetable=false`、`canTargetSelf=true`、`drawAimPie=false`）。
3. XML：直接在 `TraitDegreeData.disallowedThoughts` 里列出 `GrayPall` 与 `DeadlifeDust`（原生机制，由 `ThoughtUtility.CanGetThought` → `TraitSet.IsThoughtDisallowed` 统一拦截），不改原版 Def 源文件。
   - 原先的做法是往原版 ThoughtDef 追加 `nullifyingTraits`（`Miles_Anomaly_MistLord`），**已废弃**：该字段只在"思绪已存在后把心情归零"时被查（`Thought.MoodOffset` → `ThoughtUtility.ThoughtNullified`），对进食类思绪完全无效；改用特性自带的原生字段更直接、也更可靠。

   - 无异象 DLC 时原版这两个 ThoughtDef 根本不存在，补丁的 xpath 匹配不到任何东西，自然成为空操作。
4. C#（`Source/CompAbilityEffect_MilesSummonMist.cs`）：自定义 `CompAbilityEffect`，遵循本模组既有约定（类放在全局命名空间，XML 用 `Class="CompProperties_MilesSummonMist"` 引用）。
   - `GasUtility.AddGas(center, map, GasType.DeadlifeDust, radius)` —— 该重载按 `GenRadial.NumCellsInRadius(radius)` 给半径内**每一格**加 2 点气体，因此「半径 5 格」是精确的；原版 `CompProperties_AbilityReleaseGas` 只有 `cellsToFill`（气体量），没有半径参数，无法做到精确半径。
   - `GasUtility.AddDeadifeGas(center, map, caster.Faction, corpseGasAmount)` —— 保留原版「死灵尘标记尸体、可被唤醒为游荡者」的行为；该函数内部用 `GasGrid.EstimateGasDiffusion` 估算扩散范围，因此尸体被唤醒的范围由 `corpseGasAmount` 决定（默认 2，**经玩家确认保持不变**，需调整时改 AbilityDef 即可，无需重编 DLL）。
5. 名称颜色动画（`Source/TraitLabelColor.cs`）：
   - Unity 富文本的 `<color=#RRGGBB>` 标签本身是**静态**的，1.7 没有任何原生动画机制；要让颜色随时间变化，只能在**每次取用特性名时重写标签串里的颜色段**。
   - 1.7 实测（`Assembly-CSharp.dll` 元数据）的取名链路：`Trait.Label` / `Trait.LabelCap` → `TraitDegreeData.GetLabelFor(gender)` / `GetLabelCapFor(gender)` → 原始 label 串。
   - 实现：`TraitLabelColorExtension`（`DefModExtension`，声明在 `TraitDef.modExtensions`）+ Harmony 补丁：
     - **主补丁**打在链路末端的普通方法 `TraitDegreeData.GetLabelFor(Gender)` / `GetLabelCapFor(Gender)` 上；`Trait.get_Label` / `get_LabelCap` 是极小 getter，JIT 会内联，打在它们身上的补丁不会被调用（本次实测即为此情形）；Harmony 3.0 对内建 getter 直接打补丁也有已知限制。
     - **兜底层**另打 `Trait.get_Label` / `get_LabelCap`；改写是幂等的（只改写等于该特性原始色值的颜色），两层不会重复放大。
     - **基准色不另存**：直接解析标签里已有的 `<color=#…>`，避免两处颜色配置打架。
     - 模式：`pulse`（明暗呼吸，**暗端混向黑、亮端混向白**，不用通道缩放——饱和色的通道会被钳制而几乎看不出变化）/ `hue`（色相流转）。
     - 时钟：`game`（游戏 tick，**暂停即静止**）/ `realtime`（真实时间，暂停也继续动）；**没有游戏时**（主菜单、角色编辑器）自动退回真实时间。
     - 缓存：按 (特性, 原标签串) 缓存改写结果，同一 tick 内复用；无扩展的特性只多一次缓存查表。
   - 结论：改 getter 链末端而不是改绘制路径 → 尺寸计算（`CalcSize`）与实际绘制用的是同一字符串，不会出现文字与框宽不一致。

## 兼容性与风险
- **硬依赖异象 DLC**：特性与能力都用 `MayRequire="Ludeon.RimWorld.Anomaly"` 限定，无异象时不会出现；`GasUtility.AddDeadifeGas` 自身也带 `ModsConfig.AnomalyActive` 判断。About.xml 未把异象声明为强制依赖，仅在文档中说明。
- 免疫只覆盖**思绪**层面的负面心情：异象的灰帷与死灵尘对 pawn 的其他影响（灰帷的天气/游戏条件本身、气体造成的其他效果）不通过这两个思绪生效，本特性不改变它们。
- `SocialImpact` 是 Core 内的 `StatDef`（`StatDefOf.SocialImpact`），原版特性未使用它，但该 Stat 本身可用；影响的是「他人评价对心情的影响幅度」，不等于「别人对你的好感下降」。
- 技能会让附近尸体被唤醒为游荡者（游荡者只攻击敌人），属于原版死灵尘的既定行为，使用前需知情。
- 名称颜色动画只影响**显示**，不改变任何玩法数值；因为改的是 getter 返回的字符串，角色的实际特性判定（`TraitSet.HasTrait` 等）不受影响。
- 颜色动画作用于**所有**显示特性名的界面（含各类 tooltip），这是原版读取路径决定的，无法只限定在角色卡（改绘制路径会导致尺寸计算与绘制用不同字符串）。

## 验证计划（需实际执行）
- 编译：`Microsoft.Net.Compilers.Toolset 4.14.0` + `Microsoft.NETCore.App.Ref 10.0.16`，net10.0 引用程序集，0 错误。
- RimWorld 1.7（启用异象 DLC）启动后检查 `Logs\Player.log` 无红错，且无 `Could not load reference to ... Miles_Anomaly_MistLord`。
- 游戏内：
  - 特性出现在生成列表（异象档位，commonality 0，不参与随机抽取），中文名「迷雾之主」。
  - 移动速度面板显示 +0.5；社交影响面板显示 -25%。
  - 处于灰帷天气中无「灰帷」负面心情；站在死灵尘中无「死灵尘」负面心情。
  - 释放「唤起迷雾」后，自身周围半径 5 格出现死灵尘（可见雾状覆盖），5 天冷却；重复释放会刷新冷却。
  - **名称颜色动画**：角色卡上「迷雾之主」的名字呈红色明暗呼吸（约 3 秒一个来回）；游戏暂停时颜色定格不动。
  - 无异象 DLC 的存档里不出现该特性，且加载日志无错。
