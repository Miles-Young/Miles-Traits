# 特性设计文档：速建者（Quick Builder）

> 状态：**v1（已获玩家批准，已按纯 XML 方案落地）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 概述

- **特性名称（中文）**：速建者
- **特性名称（英文）**：quick builder
- **定位**：简单的建造向正面特性（纯数值增益）。
- **核心体验**：该小人建造建筑时速度更快。
- **范围**：仅影响建造速度，不添加隐藏效果。

## 2. 玩家可见行为（按玩家已确认参数）

| 项目 | 值 |
|---|---|
| commonality | **2.0** |
| 效果 | 建造速度 **+25%**（`ConstructionSpeed` +0.25） |
| 冲突 | 无 |
| 等级 | 单等级（degree 0） |

- 不包含：建造成功率、平滑速度、修理速度、工作速度等其他加成。

## 3. 实现方案（纯 XML，零 C#）

- 使用原生 `TraitDef.degreeDatas/li/statOffsets` 增加 `ConstructionSpeed`。
- 无 PatchOperation、无 C#、无 Harmony、无新增 Thought/Hediff/Ability。
- 决策依据：AGENTS.md 第 3 节方案 1（原生 XML 字段）可完整表达需求。

## 4. 文件清单

```
1.7/Defs/TraitDefs/Miles_TraitDefs_QuickBuilder.xml          (新)
Languages/English/DefInjected/TraitDefs/Miles_QuickBuilder.xml (新)
docs/TraitDesign_Miles_QuickBuilder.md                        (本文档)
docs/TraitStatistics.md                                       (同步更新统计)
```

不修改：`About/About.xml`、`LoadFolders.xml`、现有 Def/Patch/代码、`packageId`、已有 `defName`。

## 5. 文案

**TraitDef `Miles_QuickBuilder`**
- 中文 label：`速建者`
- 中文 description：
  > `{PAWN_nameDef}干起建筑活来又快又利索，总能比别人更早把框架搭好。`
  > `\n\n<color=#00FF00> - 建造速度 +25%</color>`
- 英文 label：`quick builder`
- 英文 description：
  > `{PAWN_nameDef} works construction jobs quickly and efficiently, getting structures up faster than most.`
  > `\n\n<color=#00FF00> - +25% construction speed</color>`

## 6. 兼容性 / 风险

- **兼容性**：纯 XML 新增单个 TraitDef，无外部依赖、无 Harmony、无 Patch，冲突面极小。
- **版本风险**：`ConstructionSpeed` 为 RimWorld 常用 StatDef；已按 1.7 目标版本命名约定使用，但本工作区无 1.7 Core Defs/程序集可供自动核对，需在 RimWorld 1.7 内实测确认。
- **平衡风险**：+25% 建造速度、commonality 2.0 由玩家指定。

## 7. 验证计划（按实际执行汇报）

1. XML 语法与结构静态检查。
2. RimWorld 1.7 启用模组启动，检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`）无红错。
3. 游戏内（开发者模式）：生成带“速建者”的小人，确认特性显示、建造速度加成生效。
4. 未执行的测试不报为通过。

## 8. 批准记录

- [x] 玩家批准方案 A（建造速度 +25%，commonality 2.0）。
- [x] 玩家确认 defName/英文名：`Miles_QuickBuilder` / `quick builder`。
- [x] 玩家确认文案可用（按 +25% 调整）。
- [x] 玩家同意同步更新 `docs/TraitStatistics.md`。

**已按批准落地；RimWorld 1.7 游戏内实测未在本次执行。**
