# 特性设计文档：Miles_S_ShadowlessLamp（无影灯下）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（本模组 `About.xml` 当前仅声明 1.7）。
- **档位**：传奇（S），基准权重 `commonality = 0.05`（玩家指定：传奇档权重为 0.05）。
- **设计定位**：顶级医疗专精向特性——「无影灯下」代表医疗中最精密、最专注、最关乎生死的时刻与空间。同时确立传奇（S）档的专属特性标签颜色。

## 1. Def 信息

- `defName`：`Miles_S_ShadowlessLamp`
- `label`：`无影灯下`（EN: `under the shadowless lamp`）
  - 标签带颜色标签：`<color=#FFA030>无影灯下</color>`（XML 转义为 `&lt;color=#FFA030&gt;…&lt;/color&gt;`）
- `commonality`：`0.05`（传奇 S 档基准权重，可随机出现）
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`

## 2. 玩家可见效果

- 治疗速度 `+50%`（`MedicalTendSpeed +0.5`）
- 手术速度 `+25%`（`MedicalOperationSpeed +0.25`）
- 特性名称显示为传奇档专属色（橙色 `#FFA030`）

无负面效果，无主动能力，无 C# 行为。

## 3. 档位专属标签颜色

- **传奇（S）档色值**：橙色 `#FFA030`（玩家指定配色方案中的「传奇为橙色」；此前临时用过的 `#8FE8FF` 已改配给道途 Path 档）。
- **全档位配色方案（玩家指定）**：
  - D 普通：不设颜色（默认）
  - C 优良：绿色 `#6BCB77`
  - B 卓越：蓝色 `#4D96FF`
  - A 史诗：紫色 `#B388FF`
  - S 传奇：橙色 `#FFA030`
  - EX 超凡：金色 `#FFD700`
  - Path 道途：`#8FE8FF`
  - Anomaly 异象：红色 `#FF4D4D`
- **实现方式（纯 XML，无 C#）**：
  - 经核对 RimWorld 1.7 `Assembly-CSharp.dll` IL：`TraitDef` 与 `TraitDegreeData` 均**无原生颜色字段**；但标签文本 `GetLabelCapFor` → `GenText.CapitalizeFirst` 内部调用 `GenText.FirstLetterBetweenTags`（专门跳过 `<…>` 标签处理首字母），因此 `label` 中的 `<color=…>` 会被完整保留；人物面板 `CharacterCardUtility.DoLeftSection` 通过 `Widgets.Label(rect, tr.LabelCap)` 绘制（富文本渲染），且全部 `Trait.Label` 调用方均不调用 `StripRichTextTags`。
  - 因此把各档位对应的 `<color=#RRGGBB>` 直接写进 `<label>`（中）与英文 DefInjected `label`（英）即可让特性名称显示专属色。
  - **描述文案约定（玩家确认）**：S 档特性的 `<description>`（中）与英文 `description`（英）统一为**纯背景文案**，不手写 `statOffsets` 对应的属性绿字数值行（属性加成仍由 `statOffsets` 正常生效，游戏特性提示会原生列出属性修正）；若特性日后包含主动技能或特殊效果，这类技能/特效说明文案**保留不删**。

## 4. 实现方式

**纯 XML**，使用原生 `statOffsets` 字段：

- `MedicalTendSpeed`（治疗速度）与 `MedicalOperationSpeed`（手术/操作速度）均为 Core `StatDef`（`Data/Core/Defs/Stats/Stats_Pawns_WorkMedical.xml`）。手术配方（如 `Recipes_Surgery_Misc.xml`）以 `<workSpeedStat>MedicalOperationSpeed</workSpeedStat>` 驱动手术执行速度，而治疗动作由 `MedicalTendSpeed` 驱动，两者互不混用，正好对应“治疗速度 +50% / 手术速度 +25%”。
- 不需要 PatchOperation、不需要 DefModExtension、不需要 C# / Harmony、不需要新建或重编 DLL。

## 5. 兼容性与约束

- 与「奇迹医师」（`Miles_EX_MiracleDoctor`，+30% 治疗速度）和「医师」道途系列（`Miles_Path_Physician` 为阶级9、治疗速度 +42%；另有阶级8 +53% / `Miles_Path_Physician8`、阶级7 +60% / `Miles_Path_Physician7`）**均不互斥，允许叠加**（玩家确认）。以阶级9 为例，与奇迹医师三者同时拥有时治疗速度加成合计 +122%、手术速度 +25%，属玩家确认的预期叠加。
- 无 `MayRequire`，不依赖 DLC。
- 沿用模组既有规则：不做旧存档迁移（该特性为新 Def，无旧名称问题）。

## 6. 验证

- [x] XML 语法解析通过；`<label>` 颜色标签正确转义，`description` 为纯背景文案（中英一致、无手动属性绿字）。
- [ ] RimWorld 1.7 游戏内验证：
  - 角色编辑器可搜索到「无影灯下」，且标签显示为橙色（`#FFA030`）而非原样显示 `<color=…>` 字符（其他档位同理显示各自配色）；
  - 人物信息页 / 属性面板中治疗速度 +50%、手术速度（medical operation speed）+25% 生效；
  - 与奇迹医师或医师同时存在时正常叠加。
