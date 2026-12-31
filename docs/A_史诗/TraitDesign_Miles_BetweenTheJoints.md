# 特性设计文档：Miles_A_BetweenTheJoints（游刃知节）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7。
- **档位**：史诗（A），基准权重 `commonality = 0.2`（本模组首个史诗 A 档特性）。
- **意象与英文名**：「游刃知节」表示**刀刃游走于间隙、熟知每一处骨节**，形容屠宰者对生物结构烂熟于心、下刀从容（取庖丁解牛之意）；重新设计后追加**近战刃锋**意象——同一份对筋骨分寸的把握也适用于贴身相搏。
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

- 屠宰速度 `+60%`（`ButcheryFleshSpeed` `statOffsets` `+0.6`）
- 屠宰效率 `+10%`（`ButcheryFleshEfficiency` `statOffsets` `+0.1`）
- 近战伤害系数 `+21%`（`MeleeDamageFactor` `statOffsets` `+0.21`）

无负面效果，无主动能力，无 C# 行为。

## 3. 作用范围与数值上限（已核对 1.7 Core StatDef 与配方）

- `ButcheryFleshSpeed`（继承 `ButcherySpeedBase`：`defaultBaseValue=1`）：生物屠宰配方的 `<workSpeedStat>`。
- `ButcheryFleshEfficiency`（继承 `ButcheryEfficiencyBase`：`defaultBaseValue=1`、`toStringStyle=PercentZero`）：生物屠宰配方的 `<efficiencyStat>`，决定产肉量（实际产量还与生物体型相关）。
- **只作用于生物屠宰**（玩家明确确认）：不含机械族拆解速度 `ButcheryMechanoidSpeed` 与机械族拆解效率 `ButcheryMechanoidEfficiency`。
- **原版 150% 硬上限**：`ButcheryEfficiencyBase` 设有 `<maxValue>1.5</maxValue>`。屠宰效率本身受烹饪技能加成（`0.75 + 0.025/级`：技能 10 级时系数为 1.0，技能 20 级时为 1.25），再叠加本特性的 `+0.1` offset 后，若最终值超过 `1.5`（150%）会被原版截断在 150%。例如烹饪 20 级小人（效率基础系数 1.25）获得 +10% 后约为 137.5%（1.1 × 1.25），不会被截断；若另有其他效率加成使其逼近 150%，超出部分不生效。此为原版属性上限，非本模组额外限制。
- `MeleeDamageFactor`（Core `Stats_Pawns_Combat.xml`：`defaultBaseValue=1`、`toStringStyle=PercentZero`、`hideAtValue=1`、`minValue=0.0001`）：近战伤害乘算系数，消费点为 `Verse.VerbProperties.GetDamageFactorFor` 的 `IsMeleeAttack` 分支（`attacker.GetStatValue(StatDefOf.MeleeDamageFactor)`），与身体部位效率、生命阶段 `meleeDamageFactor` 叠乘。
  - **作用于全部近战攻击**（不限兵器），与本模组「血战」（`Miles_S_BloodFight`，`MeleeDamageFactor +0.71`）同一写法。
  - `hideAtValue=1`：小人体内的系数为 `1 + 0.21 = 1.21 ≠ 1`，故属性面板「近战伤害系数」行照常显示。
  - 特性提示绿字：`Trait.TipString` 对 `statOffsets` 走 `StatWorker.ValueToString(..., numberSense: Offset)`，`MeleeDamageFactor` 回退使用 `toStringStyle = PercentZero`，故显示为 **「近战伤害系数 +21%」**。

## 4. 实现方式

- **纯 XML** 原生 `statOffsets`，无 PatchOperation、无 DefModExtension、无 C# / Harmony、无需重编 DLL。
- 标签紫色通过写在 `<label>`（中）与英文 `label`（英）内的 `<color=#B388FF>` 实现（1.7 `GenText.CapitalizeFirst` 内部 `FirstLetterBetweenTags` 跳过标签找首字母，`between` 的 `b` 会正常大写为 `B` 且不破坏颜色标签；绘制走 `Widgets.Label` 富文本）。
- 中文描述为纯叙事（属性由原生 trait tip 自动列出绿字），英文描述沿用 D/S 档「叙事 + `#00FF00` 绿字三行」格式：
  - EN：`{PAWN_nameDef} knows every bone and seam of a creature by heart. {PAWN_possessive} blade glides effortlessly between the joints, calm and exact, never wasting a cut; that same read on every tendon and bone carries straight into the blade work of close combat.`
  - 绿字：` - +60% butchery speed` / ` - +10% butchery efficiency` / ` - +21% melee damage factor`

## 5. 兼容性与约束

- 无 `conflictingTraits`、无 `MayRequire`（不依赖 DLC）。
- 与「屠宰熟手」（`Miles_D_SkilledButcher`）及「灶台熟手」（`Miles_D_StoveHand`）**均不互斥、允许叠加**（玩家确认并存可叠加，灶台熟手保持原样不动）。若三者同时拥有，屠宰速度 offset 合计 `0.13 + 0.25 + 0.6 = 0.98`（+98%）。
- 与「血战」（`Miles_S_BloodFight`）**不互斥、允许叠加**（玩家确认）：近战伤害系数合计 `1 + 0.21 + 0.71 = 1.92`（+92%），且「血战·浴血」的 `StatPart` 加算仍作用在该总值末尾。
- 不做旧存档迁移（新 Def）。

## 6. 验证

- [x] XML 语法解析通过；`<label>` 与 `<description>` 颜色标签配对且正确转义，`label` 内无 XML 子元素；`ButcheryFleshSpeed`、`ButcheryFleshEfficiency`、`MeleeDamageFactor` 均为 1.7 Core 原生 StatDef（`Data/Core/Defs/Stats/Stats_Pawns_WorkRecipes.xml`、`Data/Core/Defs/Stats/Stats_Pawns_Combat.xml`）。
- [ ] RimWorld 1.7 游戏内验证：
  - 角色编辑器可搜索到「游刃知节」，且标签显示为紫色（`#B388FF`）而非原样显示 `<color=…>` 字符；英文模式下显示 `Between the joints` 且为紫色；
  - 属性面板屠宰速度（butchery speed）+60%、屠宰效率（butchery efficiency）+10%、近战伤害系数（melee damage factor）+21% 生效，且屠宰效率不超过原版 150% 上限；
  - 实际近战攻击伤害约为无特性时的 1.21 倍（同武器、同部位效率下）；
  - 与屠宰熟手/灶台熟手同持时正常叠加；与「血战」同持时近战伤害系数为 192%。
