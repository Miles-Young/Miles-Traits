# 特性设计文档：Miles_D_SkilledButcher（屠宰熟手）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7。
- **档位**：普通（D），基准权重 `commonality = 2.0`，标签不设颜色（默认色）。
- **设计定位**：D 档「熟手」系列的屠宰向成员（单项生物屠宰速度 +25%）。

## 1. Def 信息

- `defName`：`Miles_D_SkilledButcher`
- `label`：`屠宰熟手`（EN: `skilled butcher`，均无颜色标签）
- `commonality`：`2.0`
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_D.xml`（追加进 D 档合并文件）
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_D.xml`

## 2. 玩家可见效果

- 屠宰速度 `+25%`（`ButcheryFleshSpeed` `statOffsets` `+0.25`）。

无负面效果，无主动能力，无 C# 行为。

## 3. 作用范围与边界（已核对 1.7 Core StatDef 与配方）

- `ButcheryFleshSpeed` 定义于 `Data/Core/Defs/Stats/Stats_Pawns_WorkRecipes.xml`（继承 `ButcherySpeedBase`：`defaultBaseValue=1`、`PercentZero`、`skillNeedFactors` 烹饪技能 `0.4 + 0.06/级`），被生物屠宰配方（`Recipes_Butchery.xml`）以 `<workSpeedStat>ButcheryFleshSpeed</workSpeedStat>` 引用。
- **只作用于生物屠宰**（玩家明确确认）：**不包含**机械族拆解速度 `ButcheryMechanoidSpeed`（走手工技能），也不包含屠宰效率 `ButcheryFleshEfficiency`。与「灶台熟手」的屠宰属性口径一致。

## 4. 实现方式

- **纯 XML** 原生 `statOffsets`，无 PatchOperation、无 DefModExtension、无 C# / Harmony、无需重编 DLL。

## 5. 兼容性与约束

- 无 `conflictingTraits`、无 `MayRequire`（不依赖 DLC）。
- 与「灶台熟手」（屠宰速度 +5%）**保留不动、并存且可叠加**（玩家明确确认）：两者同持时屠宰速度 offset 合计 `+0.30`（即 +30%）。
- 与「游刃知节」（`Miles_A_BetweenTheJoints`）也不互斥，可叠加。
- 不做旧存档迁移（新 Def）。

## 6. 验证

- [x] XML 语法解析通过；颜色标签配对且正确转义；`ButcheryFleshSpeed` 为 1.7 Core 原生 StatDef。
- [ ] RimWorld 1.7 游戏内验证：角色编辑器可搜索到「屠宰熟手」，标签为默认色；属性面板屠宰速度加成生效，屠宰尸体/动物耗时缩短。
