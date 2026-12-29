# 特性设计文档：医师道途系列（Miles_Path_Physician / Miles_Path_Physician8 / Miles_Path_Physician7）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（本模组 `About.xml` 当前仅声明 1.7）。
- **档位**：道途（Path）—— 专精/职业向特性档，不参与随机抽取（`commonality=0`），由事件、任务或角色编辑器明确给予。
- **设计定位**：「医师道途」的阶位序列，阶数数字越小阶位越高（阶级9 为觉醒道途的初阶，往上依次为阶级8、阶级7）。阶级9 专注治疗速度与质量；阶级8 起加入手术速度与手术质量（成功率），体现从敷药疗伤向执刀施术的进阶。

## 1. Def 信息

| 阶位 | `defName` | 中文 label | 英文 label | `commonality` | 状态 |
|---|---|---|---|---:|---|
| 阶级9（初阶觉醒） | `Miles_Path_Physician` | `<color=#8FE8FF>医师</color>` | `<color=#8FE8FF>physician</color>` | 0 | 原有特性调整数值与描述 |
| 阶级8 | `Miles_Path_Physician8` | `<color=#8FE8FF>医师</color>` | `<color=#8FE8FF>physician</color>` | 0 | 新增 |
| 阶级7 | `Miles_Path_Physician7` | `<color=#8FE8FF>医师</color>` | `<color=#8FE8FF>physician</color>` | 0 | 新增 |

- **命名与标签约定（玩家确认）**：
  - `Miles_Path_Physician` 保留原 `defName` 不变（代表阶级9，避免外部引用失效）；新增阶级8/7 分别命名为 `Miles_Path_Physician8` / `Miles_Path_Physician7`。
  - 三个特性的游戏内标签统一显示为「医师」（英文 `physician`），外包道途专属色 `#8FE8FF`，**不做标签文字区分**；区别在 `defName` 与描述首句写明的阶位。
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_Path.xml`
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_Path.xml`

## 2. 玩家可见效果

| 阶位 | 治疗速度 `MedicalTendSpeed` | 治疗质量 `MedicalTendQuality` | 手术速度 `MedicalOperationSpeed` | 手术质量（成功率）`MedicalSurgerySuccessChance` |
|---|---:|---:|---:|---:|
| 阶级9 | +42%（`0.42`） | +21%（`0.21`） | — | — |
| 阶级8 | +53%（`0.53`） | +26%（`0.26`） | +25%（`0.25`） | +13%（`0.13`） |
| 阶级7 | +60%（`0.6`） | +30%（`0.3`） | +42%（`0.42`） | +21%（`0.21`） |

- 四个字段均为 RimWorld 1.7 Core `StatDef`（`Data/Core/Defs/Stats/Stats_Pawns_WorkMedical.xml`），`defaultBaseValue=1`、`PercentZero` 显示，`statOffsets` 加值直接叠加到基础倍率上。
- 关于「手术质量」：1.7 没有单独名为「手术质量」的 StatDef，按本模组既有写法（「编制血肉」`+0.10`、「死境阻截」`+0.25`）使用 `MedicalSurgerySuccessChance`（手术成功率系数，1.7 手术配方的 `successChanceFactorFromSkill` 之外的品质/成功率乘区属性）。已在提案中向玩家说明并获批。
- 无负面效果，无主动能力，无 C# 行为。

### 描述文案（纯道途背景叙事，玩家指定格式）

- 约定：三个特性的 `<description>`（中）与英文 `description`（英）统一为**纯道途背景叙事**，**不手写属性绿字**（`statOffsets` 正常生效，游戏特性提示原生列出属性修正）。
- 因为三个特性 label 都叫「医师」，描述首句明确写出当前阶位（`阶级9` / `阶级8` / `阶级7`），方便玩家在角色面板上区分。
- 完整文案：

| 阶位 | 中文 `<description>` | 英文 `description`（DefInjected） |
|---|---|---|
| 阶级9 | `{PAWN_nameDef}觉醒了医师道途，踏上行医之道的阶级9。这是一条以救死扶伤为信念的医道：精研医理，洞悉皮肉筋骨之理，在生死边缘与时间角力。行走此道之人，越是命悬一线，双手越是沉稳精准。` | `{PAWN_nameDef} has awakened to the Physician's Path and stepped onto Rank 9 of the healer's way. It is the way of healing and saving lives: mastering medical lore, knowing flesh and bone, and contending with death itself at the very brink. Those who walk this path find their hands steadiest and their touch surest when a life hangs in the balance.` |
| 阶级8 | `{PAWN_nameDef}在医师道途上精进修行，登临阶级8。医者之道于身心间愈发圆融：辨伤识症愈加敏锐，敷药包扎行云流水，执刀行术亦初窥堂奥，能在生死一线间稳稳护住伤者的生机。` | `{PAWN_nameDef} has trained diligently along the Physician's Path and attained Rank 8. The healer's way grows ever more harmonious in body and mind: reading wounds and diagnosing ills grows keener, dressing and bandaging flows like water, and the surgeon's craft begins to reveal its depths, holding fast to a patient's flickering life at the brink of death.` |
| 阶级7 | `{PAWN_nameDef}在医师道途上更进一重，登临阶级7。救死扶伤已非技艺而成本能，望闻问切皆随心而动。无论是争分夺秒的急救还是凶险复杂的手术，其双手始终稳如磐石，屡屡将濒死之人从鬼门关前唤回。` | `{PAWN_nameDef} has advanced yet further along the Physician's Path and attained Rank 7. Healing and saving lives is no longer mere technique but instinct; diagnosis and remedy come naturally with every thought. Whether racing against time in emergency care or facing perilous, complex surgery, {PAWN_possessive} hands remain steady as stone, time and again calling the dying back from death's door.` |

## 3. 实现方式

**纯 XML**，使用原生 `statOffsets` 字段：

- 不需要 PatchOperation、不需要 DefModExtension、不需要 C# / Harmony、不需要新建 DLL。
- 三个 `<TraitDef>` 合并在 `1.7/Defs/TraitDefs/Miles_TraitDefs_Path.xml`；英文 key 为 `<defName>.degreeDatas.0.label` 与 `.description`。

## 4. 兼容性与约束

- `commonality=0` → 不会出现在随机生成的殖民者/袭击者的特性池中；需要通过事件、剧本、任务或角色编辑器授予。
- **阶位之间先不互斥（玩家确认）**：三者之间均**不写 `conflictingTraits`**，允许同一个小人同时持有并叠加。
  - 若日后由外部事件/脚本实现「升阶」，需由授予方先移除旧阶位特性再添加新阶位特性（当前设计不做自动升降阶逻辑）。
- 与其他医疗特性同样不互斥、可叠加：
  - 与「奇迹医师」（`Miles_EX_MiracleDoctor`，治疗速度 +30% / 治疗质量 +30%）：
    - 阶级9 + 奇迹医师：治疗速度 offset 合计 `+0.72`（+72%）、治疗质量 `+0.51`（+51%）。
    - 阶级8 + 奇迹医师：治疗速度 `+0.83`、治疗质量 `+0.56`、手术速度 `+0.25`、手术成功率 `+0.13`。
    - 阶级7 + 奇迹医师：治疗速度 `+0.90`、治疗质量 `+0.60`、手术速度 `+0.42`、手术成功率 `+0.21`。
  - 三阶同时持有（仅作叠加规则说明，非预期常规授予方式）：治疗速度 offset 合计 `+1.55`（+155%）、治疗质量 `+0.77`（+77%）、手术速度 `+0.67`（+67%）、手术成功率 `+0.34`（+34%）。
- 无 `MayRequire`，不依赖 DLC。

## 5. 验证

- [x] XML 语法解析通过；中英文 key 一一对应，`<label>` 颜色标签配对且正确转义，`description` 无手写绿字。
- [x] 全部 `statOffsets` 字段名在 RimWorld 1.7 Core `StatDef` 中存在且数值符合上表。
- [ ] RimWorld 1.7 游戏内验证：角色编辑器可分别添加三个「医师」特性；描述首句正确显示对应阶位；治疗/手术速度与成功率生效；随机生成小人不会自带（`commonality=0`）。
