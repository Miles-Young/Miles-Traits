# 特性档位与 defName 分类（Miles' Traits）

> 目标版本：**RimWorld 1.7**  
> 最后整理：2026-12-30

## 1. 分类规则

- 本模组 `TraitDef` 的 `defName` 统一格式为 `Miles_<档位代码>_<特性名>`。
- 档位按 `commonality` 权重区间归档；**仅重命名 `defName`，不修改 `commonality`、数值、效果、标签或描述**。
- 关联 `ThoughtDef` / `HediffDef` / `AbilityDef` 的 `defName` 与 `Languages/*/Keyed` 键名保持不变；仅同步更新 `requiredTraits`、`nullifyingTraits`、`conflictingTraits`、DefInjected 键与 C# 字符串常量中的`特性`引用。

## 2. 档位表

| 档位 | 代码 | 基准权重 commonality | 标签颜色（玩家指定） | 当前特性 |
|---|---|---:|---|---|
| 普通 | `D` | 2 | 不设颜色（默认） | 包扎熟手、速建者、耐寒体质、耐热体质、播种熟手、灶台熟手、烹饪熟手、屠宰熟手 |
| 优良 | `C` | 1 | 绿色 `#6BCB77` | 早起鸟（1.3）、求生意志（1.0） |
| 卓越 | `B` | 0.5 | 蓝色 `#4D96FF` | 裹身主义（0.7）、领袖气质（0.4） |
| 史诗 | `A` | 0.2 | 紫色 `#B388FF` | 游刃知节、连珠 |
| 传奇 | `S` | 0.05 | 橙色 `#FFA030` | 无影灯下、兰心蕙性、英雄气概、血战、丰饶之手、战祸心魔 |
| 超凡 | `EX` | 0.01 | 金色 `#FFD700` | 奇迹医师、编织血肉、死境阻截、倾泻、牛寻思之力（雪牛娘联动，commonality 0） |
| 道途（独立分类） | `Path` | 0（不随机抽取） | `#8FE8FF` | 医师（阶级9 / 阶级8 / 阶级7，label 统一为「医师」） |
| 异象（独立分类） | `Anomaly` | 0（不随机抽取） | 暗金 `#B8860B` | 厄兆胃口、迷雾之主 |

- 非标准权重按最接近的基准权重归档，原 `commonality` 数值保留。
- 标签颜色写在各特性 `<label>`（及英文 DefInjected `label`）的 `<color=#RRGGBB>…</color>` 标签中，纯 XML 实现；`label` 内层颜色与描述文本互不影响。
- 描述写法：S 档与道途（Path）「医师」系列 `<description>`（中英统一）采用纯背景文案，不手写 `statOffsets` 对应的属性绿字（由 `statOffsets` 原生生效并在特性提示中自动列出属性修正）；主动技能、特殊效果等非属性说明文案一律保留。其他档位维持各自现有描述不变。
- `道途 (Path)` 为独立分类，不属于六档序列；用于职业/专精向特性（当前为「医师」道途系列：阶级9、阶级8、阶级7，阶数数字越小阶位越高），`commonality=0`，不参与随机特性抽取，由事件/任务或角色编辑器明确给予。「医师」三个阶位的 label 统一为「医师」（玩家指定，靠 `defName` 与描述首句阶位区分）；三者仍不写 `conflictingTraits`（玩家确认），并各自通过 `<abilities>` 授予「道途晋阶」能力（`Miles_PathUpgrade`）：点击确认后从 9 → 8 → 7 逐阶晋阶，自动移除同链已持有的其他阶位，仅保留新阶位；链顶（当前为阶级7）按钮保留但禁用并提示已臻至当前道途巅峰。外部工具若手动同时授予多个阶位仍可并存叠加，点一次晋阶按钮即可按规则收束（详见 `docs/Path_道途/TraitDesign_Miles_Physician.md`）。
- `异象 (Anomaly)` 为独立分类，不属于六档序列；`commonality=0`，不参与随机特性抽取。现有特性可通过怪奇盟友变体/事件授予。「厄兆胃口」无 Anomaly DLC 硬依赖；「迷雾之主」与其能力以 `MayRequire="Ludeon.RimWorld.Anomaly"` 限定，无异象 DLC 时不会出现。
- 异象档特性还可通过**怪奇盟友（Creepjoiner）加入事件**出现在加入的小人身上：本模组新增两个形态 ——「异象学者」`Miles_MistTouchedScholar`（携带迷雾之主，约 1/10）与「饥渴的陌生人」`Miles_HarbingTouchedStranger`（携带厄兆胃口，约 1/10），两者互斥不叠加。详见 `docs/Anomaly_异象/TraitDesign_Miles_AnomalyTouched.md`。
- **雪牛娘（Mugirl）联动**：EX 档新增「牛寻思之力」`Miles_EX_MugirlRuminance`（金色 `#FFD700`），`commonality=0`（不参与随机抽取，只能手动/事件给予）。该特性的 Def、补丁与英文翻译都放在**条件加载目录 `1.7/Mugirl/`**（`LoadFolders.xml` 中 `<li IfModActive="HAR.MugirlRace">1.7/Mugirl</li>`）：雪牛娘模组未启用时这些文件根本不加载，不会留下任何报错或残留效果。特性另受 `MayRequireAnyOf="Ludeon.RimWorld.Royalty,Ludeon.RimWorld.Biotech"` 限制（冥想效力 `MeditationFocusGain` StatDef 依赖）。详见 `docs/EX_超凡/TraitDesign_Miles_MugirlRuminance.md`。

## 3. defName 对照（旧 → 新）

| 中文名 | 档位 | 旧 defName | 新 defName | commonality |
|---|---|---|---|---:|
| 包扎熟手 | 普通 (D) | `Miles_SkilledBandager` | `Miles_D_SkilledBandager` | 2.0 |
| 速建者 | 普通 (D) | `Miles_QuickBuilder` | `Miles_D_QuickBuilder` | 2.0 |
| 耐寒体质 | 普通 (D) | `Miles_ColdTolerant` | `Miles_D_ColdTolerant` | 2.0 |
| 耐热体质 | 普通 (D) | `Miles_HeatTolerant` | `Miles_D_HeatTolerant` | 2.0 |
| 播种熟手 | 普通 (D) | `Miles_SkilledSower` | `Miles_D_SkilledSower` | 2.0 |
| 灶台熟手 | 普通 (D) | `Miles_StoveHand` | `Miles_D_StoveHand` | 2.0 |
| 烹饪熟手 | 普通 (D) | — | `Miles_D_SkilledCook` | 2.0 |
| 屠宰熟手 | 普通 (D) | — | `Miles_D_SkilledButcher` | 2.0 |
| 早起鸟 | 优良 (C) | `Miles_EarlyBird` | `Miles_C_EarlyBird` | 1.3 |
| 求生意志 | 优良 (C) | — | `Miles_C_WillToSurvive` | 1.0 |
| 裹身主义 | 卓越 (B) | `Miles_CoveringDoctrine` | `Miles_B_CoveringDoctrine` | 0.7 |
| 领袖气质 | 卓越 (B) | `Miles_NaturalLeader` | `Miles_B_NaturalLeader` | 0.4 |
| 游刃知节 | 史诗 (A) | — | `Miles_A_BetweenTheJoints` | 0.2 |
| 连珠 | 史诗 (A) | — | `Miles_A_ChainShot` | 0.2 |
| 奇迹医师 | 超凡 (EX) | `Miles_MiracleDoctor` | `Miles_EX_MiracleDoctor` | 0.01 |
| 编织血肉 | 超凡 (EX) | `Miles_WovenFlesh` | `Miles_EX_WovenFlesh` | 0.01 |
| 死境阻截 | 超凡 (EX) | `Miles_DeathrealmIntercept` | `Miles_EX_DeathrealmIntercept` | 0.01 |
| 倾泻 | 超凡 (EX) | — | `Miles_EX_Torrent` | 0.01 |
| 牛寻思之力 | 超凡 (EX) | — | `Miles_EX_MugirlRuminance` | 0（雪牛娘联动，仅手动给予） |
| 无影灯下 | 传奇 (S) | — | `Miles_S_ShadowlessLamp` | 0.05 |
| 兰心蕙性 | 传奇 (S) | — | `Miles_S_OrchidHeart` | 0.05 |
| 英雄气概 | 传奇 (S) | — | `Miles_S_HeroicMettle` | 0.05 |
| 血战 | 传奇 (S) | — | `Miles_S_BloodFight` | 0.05 |
| 丰饶之手 | 传奇 (S) | — | `Miles_S_BountifulHand` | 0.05 |
| 战祸心魔 | 传奇 (S) | — | `Miles_S_WarCalamityDemon` | 0.05 |
| 医师（阶级9） | 道途 (Path) | — | `Miles_Path_Physician` | 0 |
| 医师（阶级8，label 同为「医师」） | 道途 (Path) | — | `Miles_Path_Physician8` | 0 |
| 医师（阶级7，label 同为「医师」） | 道途 (Path) | — | `Miles_Path_Physician7` | 0 |
| 厄兆胃口 | 异象 (Anomaly) | `Miles_HarbingerAppetite` | `Miles_Anomaly_HarbingerAppetite` | 0 |
| 迷雾之主 | 异象 (Anomaly) | — | `Miles_Anomaly_MistLord` | 0 |

## 4. 文件组织（按档位整合）

### 4.1 Def 与翻译 XML

- `1.7/Defs/TraitDefs/`：按档位合并为 `Miles_TraitDefs_D.xml`、`Miles_TraitDefs_C.xml`、`Miles_TraitDefs_B.xml`、`Miles_TraitDefs_A.xml`、`Miles_TraitDefs_S.xml`、`Miles_TraitDefs_EX.xml`、`Miles_TraitDefs_Path.xml`、`Miles_TraitDefs_Anomaly.xml`；每个文件一个 `<Defs>` 根，内含该档位全部 `<TraitDef>`。
- `1.7/Mugirl/`：**雪牛娘模组（`HAR.MugirlRace`）专属的条件加载目录**（`LoadFolders.xml` → `IfModActive`），内含 `Defs/TraitDefs/Miles_TraitDefs_Mugirl.xml`（牛寻思之力）、`Defs/HediffDefs/Miles_HediffDefs_Mugirl.xml`（被动 Hediff「牛寻思」）、`Languages/English/DefInjected/`（TraitDefs + HediffDefs）；该目录下的文件仅在雪牛娘模组启用时加载。
- `1.7/MugirlBiotech/`：**雪牛娘模组 + Biotech 双条件**目录（`LoadFolders.xml` → `IfModActiveAll`），内含联动基因「雪牛大寻思」（`Defs/GeneDefs/Miles_GeneDefs_Mugirl.xml`）、基因英文翻译、以及给原模组 `Mugirl_Xenotype` 追加该基因的补丁（`Patches/Miles_MugirlGreatRuminance.xml`）；两个前提都满足时才加载。
- `Languages/English/DefInjected/TraitDefs/`：同名按档位合并为 8 个文件，键名不变；其他语言目录如有对应文件可按同样方式扩充。

### 4.2 设计文档目录

- `docs/` 根目录保留总索引类文档：`TraitStatistics.md`（特性统计总表）、`TraitTiers.md`（本文档）、`Performance.md`（运行期性能与代码审计：各补丁的调用频率、已做的优化、新增特性时的约定）、`AbilityImplementation.md`（特殊能力实现手段分类总览与统一写法，新增能力时先查此表选型）。
- 各特性的设计文档 `TraitDesign_*.md` 按档位放入子目录（文件名保留原命名，正文中的 `defName` 与 XML 文件路径已同步为当前值）。

| 档位目录 | 对应档位合并 XML | 包含的设计文档 |
|---|---|---|
| `docs/D_普通/` | `Miles_TraitDefs_D.xml` | `TraitDesign_Miles_TemperatureConstitution.md`（耐寒/耐热）、`TraitDesign_Miles_QuickBuilder.md`、`TraitDesign_Miles_SkilledBandager.md`、`TraitDesign_Miles_SkilledSower.md`、`TraitDesign_Miles_StoveHand.md`、`TraitDesign_Miles_SkilledCook.md`（烹饪熟手）、`TraitDesign_Miles_SkilledButcher.md`（屠宰熟手） |
| `docs/C_优良/` | `Miles_TraitDefs_C.xml` | `TraitDesign_Miles_EarlyBird.md`、`TraitDesign_Miles_WillToSurvive.md`（求生意志） |
| `docs/B_卓越/` | `Miles_TraitDefs_B.xml` | `TraitDesign_Miles_CoveringDoctrine.md`、`TraitDesign_Miles_NaturalLeader.md` |
| `docs/A_史诗/` | `Miles_TraitDefs_A.xml` | `TraitDesign_Miles_BetweenTheJoints.md`（游刃知节）、`TraitDesign_Miles_ChainShot.md`（连珠） |
| `docs/S_传奇/` | `Miles_TraitDefs_S.xml` | `TraitDesign_Miles_ShadowlessLamp.md`（无影灯下）、`TraitDesign_Miles_OrchidHeart.md`（兰心蕙性）、`TraitDesign_Miles_HeroicMettle.md`（英雄气概）、`TraitDesign_Miles_BloodFight.md`（血战）、`TraitDesign_Miles_BountifulHand.md`（丰饶之手）、`TraitDesign_Miles_WarCalamityDemon.md`（战祸心魔） |
| `docs/EX_超凡/` | `Miles_TraitDefs_EX.xml`（牛寻思之力的 Def 位于条件目录 `1.7/Mugirl/Defs/TraitDefs/Miles_TraitDefs_Mugirl.xml`） | `TraitDesign_Miles_MiracleDoctor.md`、`TraitDesign_Miles_WovenFlesh.md`、`TraitDesign_Miles_DeathrealmIntercept.md`、`TraitDesign_Miles_Torrent.md`（倾泻）、`TraitDesign_Miles_MugirlRuminance.md`（牛寻思之力） |
| `docs/Path_道途/` | `Miles_TraitDefs_Path.xml` | `TraitDesign_Miles_Physician.md`（医师阶级9/8/7 系列合并文档） |
| `docs/Anomaly_异象/` | `Miles_TraitDefs_Anomaly.xml` | `TraitDesign_Miles_HarbingerAppetite.md`（厄兆胃口）、`TraitDesign_Miles_MistLord.md`（迷雾之主）、`TraitDesign_Miles_AnomalyTouched.md`（被异象触碰的怪奇盟友） |

## 5. 兼容性与维护说明

- **存档兼容**：不做旧 defName 兼容；旧存档中带有旧特性 defName 的角色会丢失这些特性，需开新档或在角色编辑器中重新添加。
- 新增特性时，按目标 `commonality` 选择档位代码，并按 `Miles_<档位代码>_<特性名>` 命名，追加到对应档位 XML 文件；设计文档放入对应 `docs/<档位目录>/`，同时更新本文档与 `docs/TraitStatistics.md`。
- 设计文档 `TraitDesign_*.md` 正文中的特性 `defName` 与 TraitDef XML 路径已同步为当前值；关联 Thought/Hediff/Ability/Keyed 的名称保持原样。

