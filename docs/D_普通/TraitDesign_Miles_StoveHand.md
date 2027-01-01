# 灶台熟手（Miles_D_StoveHand）设计说明

## 目标与玩家可见行为
- 新增正面特性 `Miles_D_StoveHand`（灶台熟手 / stove hand），commonality `2.0`。
- 常驻效果：
  - 烹饪速度 +25%（`CookSpeed +0.25`）
  - 屠宰速度 +5%（`ButcheryFleshSpeed +0.05`）
  - 普通工作速度 -5%（`GeneralLaborSpeed -0.05`）

## 实现方式（最小侵入）
- 使用 `TraitDef` 原生 `statOffsets`（`CookSpeed`、`ButcheryFleshSpeed`、`GeneralLaborSpeed`），纯 XML 实现。
- 不新增 C#、不新增 Harmony、不新增 Thought/Hediff。
- 英文本地化单独放在 `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_D.xml`。

## 数值/范围说明
- `CookSpeed` 影响烹饪相关工作速度（按 RimWorld 1.7 Core StatDef）。
- `ButcheryFleshSpeed` 仅影响屠宰生物速度；不包含 `ButcheryFleshEfficiency`、`DrugCookingSpeed` 等其他属性。
- `GeneralLaborSpeed` 影响普通劳动速度（按 RimWorld 1.7 Core StatDef）。

## 兼容性与风险
- 无新增依赖，无 Harmony。
- 仅新增自有 Def，不修改原版 Def，不改已有 defName。
- 与后续新增的「烹饪熟手」（`Miles_D_SkilledCook`）和「屠宰熟手」（`Miles_D_SkilledButcher`）存在烹饪/屠宰速度范围重叠；按玩家决定本特性**保留不动、不设互斥、并存可叠加**（例如烹饪熟手与灶台熟手同持时 `CookSpeed` offset 合计 +0.50，屠宰熟手与灶台熟手同持时 `ButcheryFleshSpeed` offset 合计 +0.30）。

## 验证计划（需实际执行）
- RimWorld 1.7 启动后检查 `Player.log` 无红错。
- 游戏内确认特性显示、烹饪速度与屠宰速度加成生效。
