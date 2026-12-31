# 特性设计：求生意志（Miles_C_WillToSurvive）

## 1. 基本信息
- defName：`Miles_C_WillToSurvive`
- 档位：优良（C）
- commonality：1.0
- 颜色：`#6BCB77`（优良绿）
- 目标版本：RimWorld 1.7

## 2. 玩家可见效果
- 纯 XML `statOffsets`，无 C# 逻辑、无 Harmony 补丁：
  - `PainShockThreshold +0.08`（疼痛休克阈值 +8%）
  - `CrawlSpeed +0.3`（爬行速度 +0.3 格/秒；1.7 Core `CrawlSpeed` StatDef 已核实）
- 中文描述：`{PAWN_nameDef}求生的执念格外坚韧。哪怕身负重伤、濒临倒地，也会咬牙撑住意识，一寸寸向安全处爬去。`
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_C.xml`（label：`will to survive`）。

## 3. 实现与验证
- XML：`1.7/Defs/TraitDefs/Miles_TraitDefs_C.xml`
- 检查：全部模组的 Def/Languages XML 解析通过（59/59）。
- 未做：RimWorld 1.7 游戏内实测。
