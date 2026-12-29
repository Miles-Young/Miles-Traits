# 特性设计文档：Miles_Path_Physician（医师）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（本模组 `About.xml` 当前仅声明 1.7）。
- **档位**：道途（Path）—— 专精/职业向特性档，不参与随机抽取（`commonality=0`），由事件、任务或角色编辑器明确给予。
- **设计定位**：道途治疗向专精，让小人在伤患处理上更稳、手法更好；数值上治疗速度略低于（+25% vs +30%）、治疗质量明显低于（+8% vs +30%）EX 档「奇迹医师」。

## 1. Def 信息

- `defName`：`Miles_Path_Physician`
- `label`：医师（EN: `physician`），外包 `<color=#8FE8FF>…</color>`（玩家指定道途档专属色，写在 `<label>` 与英文 `label` 中，纯 XML 实现）
- `commonality`：`0`（**不参与随机特性抽取**；参考原版 Anomaly 的 `Occultist` / `BodyMastery` 写法）
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_Path.xml`
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_Path.xml`

## 2. 玩家可见效果

- 治疗速度 `+25%`（`MedicalTendSpeed +0.25`，玩家指定由原 +10% 上调）
- 治疗质量 `+8%`（`MedicalTendQuality +0.08`，玩家指定由原 +5% 上调）

无负面效果，无主动能力，无 C# 行为。

## 3. 实现方式

**纯 XML**，使用原生 `statOffsets` 字段：

- `MedicalTendSpeed` / `MedicalTendQuality` 均为 Core `StatDef`（`Data/Core/Defs/Stats/Stats_Pawns_WorkMedical.xml`），经原版定义与本模组「奇迹医师」实机验证可用于 `TraitDegreeData.statOffsets`。
- 不需要 PatchOperation、不需要 DefModExtension、不需要 C# / Harmony、不需要新建 DLL。

## 4. 兼容性与约束

- `commonality=0` → 不会出现在随机生成的殖民者/袭击者的特性池中；需要通过事件、剧本、任务或角色编辑器授予。
- 与「奇迹医师」（`Miles_EX_MiracleDoctor`，+30%/+30%）**不互斥**，允许叠加（玩家确认）。叠加后为 +55% 速度 / +38% 质量，属玩家确认的预期叠加结果。
- 无 `MayRequire`，不依赖 DLC。

## 5. 验证

- [x] XML 语法解析通过。
- [ ] RimWorld 1.7 游戏内验证：角色编辑器可添加「医师」；治疗速度/质量数值生效；随机生成小人不会自带该特性（commonality=0）。
