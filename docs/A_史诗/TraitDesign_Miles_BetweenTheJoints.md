# 特性设计文档：Miles_A_BetweenTheJoints（游刃知节）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7。
- **档位**：史诗（A），基准权重 `commonality = 0.2`（本模组首个史诗 A 档特性）。
- **意象与英文名**：「游刃知节」表示**刀刃游走于间隙、熟知每一处骨节**，形容屠宰者对生物结构烂熟于心、下刀从容（取庖丁解牛之意）。
  - 英文标签由玩家选定为 `between the joints`（与传奇档 `under the shadowless lamp` 同为介词短语画面感句式）。
- **档位颜色**：史诗（A）专属标签色 **紫色 `#B388FF`**（玩家指定配色：A 史诗为紫色）。

## 1. Def 信息

- `defName`：`Miles_A_BetweenTheJoints`
- `label`：`游刃知节`（EN: `between the joints`）
  - 标签带颜色标签：`<color=#B388FF>游刃知节</color>` / `<color=#B388FF>between the joints</color>`（XML 转义为 `&lt;color=#B388FF&gt;…&lt;/color&gt;`）
- `commonality`：`0.2`（史诗 A 档基准权重，参与随机抽取）
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_A.xml`（新建 A 档合并文件）
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_A.xml`（新建）

## 2. 玩家可见效果

- 屠宰速度 `+65%`（`ButcheryFleshSpeed` `statOffsets` `+0.65`）
- 屠宰效率 `+13%`（`ButcheryFleshEfficiency` `statOffsets` `+0.13`）

无负面效果，无主动能力，无 C# 行为。

## 3. 作用范围与数值上限（已核对 1.7 Core StatDef 与配方）

- `ButcheryFleshSpeed`（继承 `ButcherySpeedBase`：`defaultBaseValue=1`）：生物屠宰配方的 `<workSpeedStat>`。
- `ButcheryFleshEfficiency`（继承 `ButcheryEfficiencyBase`：`defaultBaseValue=1`、`toStringStyle=PercentZero`）：生物屠宰配方的 `<efficiencyStat>`，决定产肉量（实际产量还与生物体型相关）。
- **只作用于生物屠宰**（玩家明确确认）：不含机械族拆解速度 `ButcheryMechanoidSpeed` 与机械族拆解效率 `ButcheryMechanoidEfficiency`。
- **原版 150% 硬上限**：`ButcheryEfficiencyBase` 设有 `<maxValue>1.5</maxValue>`。屠宰效率本身受烹饪技能加成（`0.75 + 0.025/级`：技能 10 级时系数为 1.0，技能 20 级时为 1.25），再叠加本特性的 `+0.13` offset 后，若最终值超过 `1.5`（150%）会被原版截断在 150%。例如烹饪 20 级小人（效率基础系数 1.25）获得 +13% 后约为 141%（1.13 × 1.25），不会被截断；若另有其他效率加成使其逼近 150%，超出部分不生效。此为原版属性上限，非本模组额外限制。

## 4. 实现方式

- **纯 XML** 原生 `statOffsets`，无 PatchOperation、无 DefModExtension、无 C# / Harmony、无需重编 DLL。
- 标签紫色通过写在 `<label>`（中）与英文 `label`（英）内的 `<color=#B388FF>` 实现（1.7 `GenText.CapitalizeFirst` 内部 `FirstLetterBetweenTags` 跳过标签找首字母，`between` 的 `b` 会正常大写为 `B` 且不破坏颜色标签；绘制走 `Widgets.Label` 富文本）。

## 5. 兼容性与约束

- 无 `conflictingTraits`、无 `MayRequire`（不依赖 DLC）。
- 与「屠宰熟手」（`Miles_D_SkilledButcher`）及「灶台熟手」（`Miles_D_StoveHand`）**均不互斥、允许叠加**（玩家确认并存可叠加，灶台熟手保持原样不动）。若三者同时拥有，屠宰速度 offset 合计 `0.13 + 0.25 + 0.65 = 1.03`（+103%）。
- 不做旧存档迁移（新 Def）。

## 6. 验证

- [x] XML 语法解析通过；`<label>` 与 `<description>` 颜色标签配对且正确转义，`label` 内无 XML 子元素；`ButcheryFleshSpeed`、`ButcheryFleshEfficiency` 为 1.7 Core 原生 StatDef。
- [ ] RimWorld 1.7 游戏内验证：
  - 角色编辑器可搜索到「游刃知节」，且标签显示为紫色（`#B388FF`）而非原样显示 `<color=…>` 字符；英文模式下显示 `Between the joints` 且为紫色；
  - 属性面板屠宰速度（butchery speed）+65%、屠宰效率（butchery efficiency）+13% 生效，且不超过原版 150% 上限；
  - 与屠宰熟手/灶台熟手同持时正常叠加。
