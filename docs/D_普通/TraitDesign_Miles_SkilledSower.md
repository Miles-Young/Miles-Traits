# 特性设计文档：播种熟手（Skilled Sower）

> 状态：**v1（已获玩家批准，已按纯 XML 方案落地）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 概述

- **特性名称（中文）**：播种熟手
- **特性名称（英文）**：skilled sower
- **定位**：简单的种植向正面特性（纯数值增益）。
- **核心体验**：该小人进行植物相关工作时速度更快。
- **范围**：仅影响种植工作速度（按 `PlantWorkSpeed` stat），不添加隐藏效果。

## 2. 玩家可见行为（按玩家已确认参数）

| 项目 | 值 |
|---|---|
| commonality | **2.0** |
| 效果 | 种植速度 **+25%**（`PlantWorkSpeed` +0.25） |
| 冲突 | 无 |
| 等级 | 单等级（degree 0） |

- 不包含：收获产量、种植成功率、修剪速度等其他加成。

## 3. 实现方案（纯 XML，零 C#）

- 使用原生 `TraitDef.degreeDatas/li/statOffsets` 增加 `PlantWorkSpeed`。
- 无 PatchOperation、无 C#、无 Harmony、无新增 Thought/Hediff/Ability。
- 决策依据：AGENTS.md 第 3 节方案 1（原生 XML 字段）可完整表达需求。

## 4. 文件清单

```
1.7/Defs/TraitDefs/Miles_TraitDefs_D.xml          (新)
Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_D.xml (新)
docs/D_普通/TraitDesign_Miles_SkilledSower.md                        (本文档)
docs/TraitStatistics.md                                       (同步更新统计)
```

不修改：`About/About.xml`、`LoadFolders.xml`、现有 Def/Patch/代码、`packageId`、已有 `defName`。

## 5. 文案

**TraitDef `Miles_D_SkilledSower`**
- 中文 label：`播种熟手`
- 中文 description：
  > `{PAWN_nameDef}对播种和田间活计很上手，干起农活来又快又稳。`
  > `\n\n<color=#00FF00> - 种植速度 +25%</color>`
- 英文 label：`skilled sower`
- 英文 description：
  > `{PAWN_nameDef} has a deft hand for sowing and fieldwork, getting plant work done faster than most.`
  > `\n\n<color=#00FF00> - +25% plant work speed</color>`

## 6. 兼容性 / 风险

- **兼容性**：纯 XML 新增单个 TraitDef，无外部依赖、无 Harmony、无 Patch，冲突面极小。
- **版本/语义风险**：本工作区无 RimWorld 1.7 Core Defs/程序集，未对 `PlantWorkSpeed` 在 1.7 中的 StatDef 名称与作用范围做本地实证核对。该 Stat 在原版中通常覆盖植物工作速度（可能包含播种/收获等），实际作用范围需在 RimWorld 1.7 内实测确认。
- **平衡风险**：+25% 种植速度、commonality 2.0 由玩家指定。

## 7. 验证计划（按实际执行汇报）

1. XML 语法与结构静态检查。
2. RimWorld 1.7 启用模组启动，检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`）无红错。
3. 游戏内（开发者模式）：生成带“播种熟手”的小人，确认特性显示、种植/播种速度加成生效，并记录 `PlantWorkSpeed` 实际影响范围。
4. 未执行的测试不报为通过。

## 8. 批准记录

- [x] 玩家批准方案 A（commonality 2.0，`PlantWorkSpeed +0.25`）。
- [x] 玩家确认 defName/英文名：`Miles_D_SkilledSower` / `skilled sower`。
- [x] 玩家确认文案可用。
- [x] 玩家同意同步更新 `docs/TraitStatistics.md`。

**已按批准落地；RimWorld 1.7 游戏内实测未在本次执行。**
