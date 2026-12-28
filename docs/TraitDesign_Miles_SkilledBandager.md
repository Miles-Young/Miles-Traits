# 特性设计文档：包扎熟手（Skilled Bandager）

> 状态：**v1（已获玩家批准，已按纯 XML 方案落地）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 概述

- **特性名称（中文）**：包扎熟手
- **特性名称（英文）**：skilled bandager
- **定位**：简单的医疗向正面特性（纯数值增益）。
- **核心体验**：该小人处理伤口、包扎治疗时速度更快。
- **范围**：仅影响治疗速度，不添加隐藏效果。

## 2. 玩家可见行为（按玩家已确认参数）

| 项目 | 值 |
|---|---|
| commonality | **2.0** |
| 效果 | 治疗速度 **+25%**（`MedicalTendSpeed` +0.25） |
| 冲突 | 无 |
| 等级 | 单等级（degree 0） |

- 不包含：治疗质量、手术成功率、手术速度等其他加成。

## 3. 实现方案（纯 XML，零 C#）

- 使用原生 `TraitDef.degreeDatas/li/statOffsets` 增加 `MedicalTendSpeed`。
- 无 PatchOperation、无 C#、无 Harmony、无新增 Thought/Hediff/Ability。
- 决策依据：AGENTS.md 第 3 节方案 1（原生 XML 字段）可完整表达需求。

## 4. 文件清单

```
1.7/Defs/TraitDefs/Miles_TraitDefs_SkilledBandager.xml          (新)
Languages/English/DefInjected/TraitDefs/Miles_SkilledBandager.xml (新)
docs/TraitDesign_Miles_SkilledBandager.md                        (本文档)
docs/TraitStatistics.md                                          (同步更新统计)
```

不修改：`About/About.xml`、`LoadFolders.xml`、现有 Def/Patch/代码、`packageId`、已有 `defName`。

## 5. 文案

**TraitDef `Miles_SkilledBandager`**
- 中文 label：`包扎熟手`
- 中文 description：
  > `{PAWN_nameDef}包扎伤口又快又稳，处理起伤情来手脚麻利。`
  > `\n\n<color=#00FF00> - 治疗速度 +25%</color>`
- 英文 label：`skilled bandager`
- 英文 description：
  > `{PAWN_nameDef} is quick and steady when dressing wounds, tending injuries faster than most.`
  > `\n\n<color=#00FF00> - +25% medical tend speed</color>`

## 6. 兼容性 / 风险

- **兼容性**：纯 XML 新增单个 TraitDef，无外部依赖、无 Harmony、无 Patch，冲突面极小。
- **版本风险**：`MedicalTendSpeed` 为本模组现有特性（奇迹医师、编制血肉）已使用的 StatDef；目标版本 1.7 语义一致性仍建议在游戏内实测确认。
- **平衡风险**：+25% 治疗速度、commonality 2.0 由玩家指定。

## 7. 验证计划（按实际执行汇报）

1. XML 语法与结构静态检查。
2. RimWorld 1.7 启用模组启动，检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`）无红错。
3. 游戏内（开发者模式）：生成带“包扎熟手”的小人，确认特性显示、治疗速度加成生效。
4. 未执行的测试不报为通过。

## 8. 批准记录

- [x] 玩家批准方案 A（治疗速度 +25%，commonality 2.0）。
- [x] 玩家确认 defName/英文名：`Miles_SkilledBandager` / `skilled bandager`。
- [x] 玩家确认文案可用。
- [x] 玩家同意同步更新 `docs/TraitStatistics.md`。

**已按批准落地；RimWorld 1.7 游戏内实测未在本次执行。**
