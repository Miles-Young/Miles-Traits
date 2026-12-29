# 特性设计文档：Miles_D_SkilledCook（烹饪熟手）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7。
- **档位**：普通（D），基准权重 `commonality = 2.0`，标签不设颜色（默认色，玩家指定 D 档不设颜色）。
- **设计定位**：D 档「熟手」系列（包扎熟手、播种熟手、速建者均为单项工作速度 +25%）的烹饪向成员。

## 1. Def 信息

- `defName`：`Miles_D_SkilledCook`
- `label`：`烹饪熟手`（EN: `skilled cook`，均无颜色标签）
- `commonality`：`2.0`
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_D.xml`（追加进 D 档合并文件）
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_D.xml`

## 2. 玩家可见效果

- 烹饪速度 `+25%`（`CookSpeed` `statOffsets` `+0.25`，与灶台熟手的烹饪加成同一写法）。

无负面效果，无主动能力，无 C# 行为。

## 3. 作用范围与边界（已核对 1.7 Core StatDef）

- `CookSpeed` 定义于 `Data/Core/Defs/Stats/Stats_Pawns_WorkRecipes.xml`（`defaultBaseValue=0`、`PercentZero`、`skillNeedOffsets` 烹饪技能每级 +1），控制烹饪餐食的工作速度。
- **不影响**制药/酿酒速度（`DrugCookingSpeed`），也不直接改变屠宰速度（`ButcheryFleshSpeed`）或屠宰效率。

## 4. 实现方式

- **纯 XML** 原生 `statOffsets`，无 PatchOperation、无 DefModExtension、无 C# / Harmony、无需重编 DLL。

## 5. 兼容性与约束

- 无 `conflictingTraits`、无 `MayRequire`（不依赖 DLC）。
- 与已有的「灶台熟手」（`Miles_D_StoveHand`，烹饪速度 +25%、屠宰速度 +5%）**保留不动、并存且可叠加**（玩家明确确认）：两者同时持有时 `CookSpeed` offset 合计 `+0.50`。
- 与「屠宰熟手」「游刃知节」也无冲突（属性不同，互不干扰）。
- 不做旧存档迁移（新 Def）。

## 6. 验证

- [x] XML 语法解析通过；颜色标签配对且正确转义；`CookSpeed` 为 1.7 Core 原生 StatDef。
- [ ] RimWorld 1.7 游戏内验证：角色编辑器可搜索到「烹饪熟手」，标签为默认色；属性面板烹饪速度加成生效，与灶台熟手同持时叠加。
