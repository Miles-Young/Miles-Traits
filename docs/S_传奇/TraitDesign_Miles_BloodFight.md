# 特性设计文档：Miles_S_BloodFight（血战）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（`Assembly-CSharp.dll` 版本 `1.7.9846.31964` 已核实）。
- **档位**：传奇（S），基准权重 `commonality = 0.05`（参与随机抽取）。
- **意象与玩法定位**：「血战」——嗜血好战、贴身搏命，攻势凶狠凌厉、耐痛抗打；代价是完全抛弃章法与身法，移动迟缓、周身破绽大开（典型高伤害高命中、低闪避低移速的狂战型特性）。
- **英文名**：`blood fight`（沿用 S 档小写 label 惯例，如 `heroic mettle`）。
- **档位颜色**：传奇（S）专属橙色 `#FFA030`，写在 `label` 的 `<color>` 标签中（XML 转义为 `&lt;color=#FFA030&gt;`）。

## 1. Def 信息与玩家拍板记录

- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`（追加进 S 档合并文件）。
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`（`.degreeDatas.0.label` / `.degreeDatas.0.description`）。
- `defName`：`Miles_S_BloodFight`；`commonality`：`0.05`；单阶（degree 0，与现有 S 档一致省略 `<degree>` 节点，默认 0）。
- 常驻 5 项为**纯 XML `statOffsets`**（无 `modExtensions`、无 DLC 依赖）；后续新增被动**「浴血」**采用原生 `StatPart` 子类 + `PatchOperationAdd`（新增 `Source/StatPart_BathInBlood.cs` 并重编 `1.7/Assemblies/MilesTraits.dll`，无 Harmony 补丁、无 `MayRequire`）。
- 无 `conflictingTraits`（玩家明确确认不设互斥）、无 `skillGains`、无 `requiredWorkTags`、无热情/心情副作用。
- 玩家拍板过程中的关键选项记录：
  - 近战伤害采用 `statOffsets 0.71`（而非 `statFactors 1.71`），使特性提示绿字显示为 `+71%`。
  - 近战命中率 +30 / 近战闪避 −25 采用**纯 XML 曲线前评级点 `statOffsets`**（明确不采用 C# 曲线后精确百分点补丁）。玩家已在方案中知悉：曲线前 `30`/`-25` 不是固定加减 30/25 个百分点，且 `-25` 评级点会使格斗 25 级以下小人的闪避被曲线压至 0%。
  - 疼痛休克阈值曾讨论过 99% 上限封顶问题，玩家一度提出改成 `-27%`，经追问确认后最终决定**保留 `+27%` 并接受原生 99% 上限封顶**。
  - **浴血（后续追加，已获批）**：原始需求「血战能力：浴血——自身每有一处伤害，近战伤害+5%」。玩家对设计方案 3 个问题的明确选择：
    1. **计数口径**：「未愈合外伤，不含永久伤疤」——`Hediff_Injury` 且 `!HediffUtility.IsPermanent(hd)`（含已包扎未愈合者；不含断肢缺失、疾病、中毒、植入物）。
    2. **结算方式**：「系数直接加算 +0.05」——在 `MeleeDamageFactor` 上做 `val += 0.05 * count`（未选整体乘算 `val *= 1 + 0.05*count`）。
    3. **叠加上限**：「不设上限」。

## 2. 玩家可见效果（XML 原样）

```xml
<TraitDef>
  <defName>Miles_S_BloodFight</defName>
  <commonality>0.05</commonality>
  <degreeDatas>
    <li>
      <label>&lt;color=#FFA030&gt;血战&lt;/color&gt;</label>
      <description>（纯背景文案，见下）</description>
      <statOffsets>
        <MeleeDamageFactor>0.71</MeleeDamageFactor>
        <MeleeHitChance>30</MeleeHitChance>
        <PainShockThreshold>0.27</PainShockThreshold>
        <MeleeDodgeChance>-25</MeleeDodgeChance>
        <MoveSpeed>-0.25</MoveSpeed>
      </statOffsets>
    </li>
  </degreeDatas>
</TraitDef>
```

- 中文描述（XML 内换行写作字面 `\n`，`<color>` 转义为 `&lt;color=...&gt;`）：
  `{PAWN_nameDef}骨子里嗜血好战，一旦踏入近身搏杀的泥潭便再无半分退缩之意。刀光血影越浓，攻势便越发凶狠凌厉，宁可硬扛伤痛也要将对手置于死地；只是这般以命搏命的打法全然不顾章法与身法，步伐愈发沉重，周身破绽也随之大开。\n\n<color=#FFD700>【浴血】\n每有一处未愈合的外伤（含包扎中的伤口，不含永久伤疤），近战伤害系数 +5%</color>`
- 英文描述（`Miles_S_BloodFight.degreeDatas.0.description`）：
  `{PAWN_nameDef} has an innate lust for bloodshed and never yields an inch once locked in close-quarters slaughter. The thicker the fighting, the fiercer {PAWN_possessive} blows become, willing to take wounds head-on to bring the foe down; yet such a reckless, life-for-life style abandons all footwork and form, leaving {PAWN_possessive} steps heavy and {PAWN_possessive} guard wide open.\n\n<color=#FFD700>Bathe in blood:\nEach unhealed wound (including bandaged wounds, excluding permanent scars) grants +5% melee damage factor.</color>`
- **描述约定**：5 项 `statOffsets` 为纯背景叙事、不手写属性绿字，由 `Trait.TipString` 自动列出；「浴血」被动参照兰心蕙性「【解语】」惯例追加金色 `#FFD700` 被动说明块。占位符仅使用 `{PAWN_nameDef}`（中/英）与已在 1.7 Core `Brawler`/`Nimble` 实证存在的 `{PAWN_possessive}`（英）。被动属性详情行的 Keyed 键为 `Miles_StatsReport_BathInBlood`（中文 `浴血 ({0} 处伤): {1}`，英文 `Blood bath ({0} injuries): {1}`）。

## 3. 1.7 机制核查结论（均已按 IL / Core XML 实证）

### 3.1 近战伤害 +71%（`MeleeDamageFactor` `statOffsets` `0.71`）

- Core `Stats_Pawns_Combat.xml`：`MeleeDamageFactor` 的 `defaultBaseValue=1`、`toStringStyle=PercentZero`、`minValue=0.0001`。
- `StatWorker.GetValueUnfinalized` 先累加 `statOffsets`（`Trait.OffsetOfStat`）再乘 `statFactors`（`Trait.MultiplierOfStat`）：无其他 `MeleeDamageFactor` 修正时最终值为 `1 + 0.71 = 1.71`。
- 消费位置：`Verse.VerbProperties.GetDamageFactorFor` 在 `IsMeleeAttack` 分支中将 `attacker.GetStatValue(StatDefOf.MeleeDamageFactor)` 乘入伤害系数（与身体部位效率、生命阶段 `meleeDamageFactor` 叠乘）。
- **特性提示绿字格式**：`Trait.TipString` 对 `statOffsets` 调用 `StatModifier.get_ValueToStringAsOffset` → `StatWorker.ValueToString(val, finalized: false, numberSense: Offset)`。`MeleeDamageFactor` 未设置 `toStringStyleUnfinalized`，回退使用 `toStringStyle = PercentZero`，因此 `0.71` 显示为 **`+71%`**（label 为「近战伤害系数」/ `melee damage factor`）。

### 3.2 近战命中率 +30 与 近战闪避 −25（`MeleeHitChance` / `MeleeDodgeChance` `statOffsets`）

- 1.7 中两者均带 **`postProcessCurve` 非线性曲线**，`defaultBaseValue=0`、`minValue=0`、`maxValue` 默认 `9999999`。
- `StatWorker.GetValueUnfinalized` / `FinalizeValue` 精确顺序（IL 核实）：
  1. `baseValue(0)` + `skillNeedOffsets`（格斗技能 `Melee`：`baseValue 0 + bonusPerLevel 1 × 等级`）+ `capacityOffsets`（命中含 `Manipulation`/`Sight`；闪避含 `Moving`/`Sight`，满能力 1.0 时偏移为 0，因 `PawnCapacityOffset.GetOffset = (Min(level, max) - 1) * scale`）+ 特性/装备等 `statOffsets`；
  2. 乘算 `statFactors` / `skillNeedFactors` / `capacityFactors`（**在曲线之前**）；
  3. `FinalizeValue`：`parts`（如儿童年龄曲线 `StatPart_Age`）→ **`postProcessCurve` 曲线映射** → `postProcessStatFactors` → 情景因子 → `minValue=0` 钳制。
- 曲线点：
  - `MeleeHitChance`：`(-20, 0.05)`、`(-10, 0.10)`、`(0, 0.50)`、`(10, 0.80)`、`(20, 0.90)`、`(40, 0.96)`、`(60, 0.98)`（评级点 ≤−20 恒 5%，≥60 恒 98%；段内线性插值）。
  - `MeleeDodgeChance`：`(5, 0)`、`(20, 0.30)`、`(60, 0.50)`（**评级点 ≤5 恒为 0%**，≥60 恒为 50%，最高 50%）。
- 实战消费：`RimWorld.Verb_MeleeAttack.GetNonMissChance` 与 `GetDodgeChance` 均通过 `pawn.GetStatValue(StatDefOf.MeleeHitChance / MeleeDodgeChance)` 读取**已过曲线**的最终值（随后加光照等曲线后偏移并直接返回，无额外 Clamp）。因此面板与实战读取同一数值，曲线后光照修正照旧生效。
- **典型数值对照**（仅计格斗技能 `level` 与本特性偏移，满身体能力、忽略光照/年龄修正）：

  | 格斗等级 | 基础命中 → 血战命中（+30 评级点） | 基础闪避 → 血战闪避（−25 评级点） |
  |---:|---|---|
  | 0 | 50% → 93% | 0% → 0% |
  | 5 | 65% → 94.5% | 0% → 0% |
  | 8 | 74% → 95.4% | 6% → 0% |
  | 10 | 80% → 96% | 10% → 0% |
  | 15 | 85% → 96.5% | 20% → 0% |
  | 20 | 90% → 97% | 30% → 0% |
  | 30 | 93% → 98% | 35% → 0% |
  | 40 | 96% → 98% | 40% → 20% |

- **特性提示绿字格式**：`MeleeHitChance` 与 `MeleeDodgeChance` 的 `toStringStyleUnfinalized` 均为 `FloatOne`，`ValueToString(finalized: false)` 使用 `FloatOne` 格式化，故 `30` / `-25` 分别显示为 **`+30`** / **`-25`**（**不带 `%`**），与原版 `Brawler`（`MeleeHitChance 4` → `+4`）、`Nimble`（`MeleeDodgeChance 15` → `+15`）完全同款，不会显示为 `+3000%`。

### 3.3 疼痛休克阈值 +27%（`PainShockThreshold` `statOffsets` `0.27`）

- `defaultBaseValue=0.8`、`minValue=0.01`、`maxValue=0.99`、`PercentZero`。`+0.27` 为百分点加算，绿字显示 `+27%`（与英雄气概 `+0.15`、原版软弱 `Wimp -0.50` 同管线线性叠加）。
- 受原生 `maxValue=0.99` 封顶：单独持有本特性时 `0.80 + 0.27 = 1.07` → 面板与实战均为 **99%**（在 `FinalizeValue` 末尾 `Mathf.Clamp(minValue, maxValue)` 生效；`Pawn_HealthTracker.get_InPainShock` 消费该 Stat）。玩家已明确接受该原生封顶，不改动全局 StatDef 上限。
- 与降低疼痛阈值的来源叠加时按合计值计算（如同时持「软弱」`Wimp -0.50`：无血战为 `0.30`，有血战为 `0.30 + 0.27 = 0.57`，完整体现 +27 个百分点）。与英雄气概 `+0.15` 同持时 `0.8+0.15+0.27` 同样封顶 99%。

### 3.4 移动速度 -0.25（`MoveSpeed` `statOffsets` `-0.25`）

- `defaultBaseValue=3.0`、`minValue=0.15`。`statOffsets` `-0.25` 为固定值加算（减 0.25 格/秒），基础 3.0 → **2.75 格/秒**，不受 `PainShockThreshold` 那样的 1 上限约束（仅受 `minValue=0.15` 下限保护）。`MoveSpeed` 由 `Pawn.TicksPerMove` 等原生管线消费。

### 3.5 被动「浴血」（`StatPart_BathInBlood` + `PatchOperationAdd`）

- **实现文件**：
  - C#：`Source/StatPart_BathInBlood.cs`（`MilesTraits.StatPart_BathInBlood : RimWorld.StatPart`），参数 `factorPerInjury = 0.05f`（可由 XML `<factorPerInjury>` 覆盖）。
  - XML 补丁：`Patches/Miles_BloodFight.xml`，`PatchOperationAdd` 将 `<li Class="MilesTraits.StatPart_BathInBlood"><factorPerInjury>0.05</factorPerInjury></li>` 追加到 `/Defs/StatDef[defName="MeleeDamageFactor"]/parts`。
  - Keyed 翻译：`Languages/ChineseSimplified/Keyed/Miles_BloodFight.xml` 与 `Languages/English/Keyed/Miles_BloodFight.xml`（键 `Miles_StatsReport_BathInBlood`）。
  - 无 Harmony 补丁、无 `modExtensions`。
- **1.7 `StatPart` 管线位置（IL 实证）**：
  - `StatWorker.GetValue(req, applyPostProcess)` 先算 `GetValueUnfinalized`（依次累加所有 `statOffsets`、乘算所有 `statFactors`），再调 `FinalizeValue`；`FinalizeValue` **第一步**遍历 `stat.parts` 调用 `StatPart.TransformValue(req, ref val)`，之后才处理 `postProcessCurve`（`MeleeDamageFactor` 无曲线）、`postProcessStatFactors`、情景因子与 `Mathf.Clamp(minValue=0.0001, maxValue=9999999)`。
  - 因此对只持血战的小人：`GetValueUnfinalized` 结果 `1 + 0.71 = 1.71` → `浴血` 加算 `0.05 × N` → 如 4 处伤 `val = 1.91`（面板显示 `191%`），10 处伤 `val = 2.21`（`221%`）。该值随后被 `VerbProperties.GetDamageFactorFor`（`IsMeleeAttack` 分支，`attacker.GetStatValue(StatDefOf.MeleeDamageFactor)`）乘入近战伤害。
- **计数 API（1.7 实证）**：
  - `Verse.Hediff_Injury` 继承自 `HediffWithComps`（`InjuryBase` 的 `hediffClass`），覆盖刀伤/割伤/枪伤/咬伤/瘀伤/烧伤/裂伤等物理外伤。
  - `Verse.Hediff_MissingPart`（肢体缺失 `MissingBodyPart`）继承 `HediffWithComps`、**不是** `Hediff_Injury`，因此天然不计入；疾病、毒素积累、植入物/仿生体同样不属于 `Hediff_Injury`。
  - 永久伤疤判定：`Verse.HediffUtility.IsPermanent(Hediff hd)`（public static，检查 `HediffComp_GetsPermanent.isPermanentInt`），永久伤疤不计入。已包扎但未愈合的普通外伤不是永久伤疤，仍然计入（本被动不调 `HediffUtility.IsTended`，因此不受 `IsTended` 内部 `ProgramState == Playing` 判断影响）。
  - 特性检查：遍历 `pawn.story.traits.allTraits`，要求 `t.def == Miles_S_BloodFight && !t.Suppressed`（与原生 `StatWorker.GetValueUnfinalized` 跳过 `t.Suppressed` 特性修正的行为一致）。`TraitDef` 通过 `GetNamedSilentFail` 懒加载缓存解析（不在构造函数或静态初始化器里查 `DefDatabase`）。
- **缓存与即时刷新（IL 实证）**：`StatExtension.GetStatValue(thing, stat, applyPostProcess = true, cacheStaleAfterTicks = -1)` 默认 `cacheStaleAfterTicks = -1`，`StatWorker.GetValue(thing, ...)` 在该值为 `-1` 时直接跳到重新计算（`GetValueUnfinalized` + `FinalizeValue`），`MeleeDamageFactor` 亦非 `immutable`，因此**无跨 Tick 缓存残留**，受伤、包扎、治愈、结疤后下一次攻击或打开属性面板即生效，无需 Harmony 清缓存补丁。
- **属性详情说明（info card）**：`StatWorker.GetAdditionalOffsetsAndFactorsExplanation` 调用 `StatPart.ExplanationPart(req)`。本类仅对持有血战（未压制）的小人返回非 `null` 文本（如 `浴血 (4 处伤): +20%`，`offsetText` 由 `parentStat.ValueToString(offset, ToStringNumberSense.Offset, true)` 生成，`PercentZero + Offset` 在 `offset > 0` 时输出带正号 `+20%`，`offset == 0` 时按 IL `bgt.un.s` 分支不加 `+` 而输出 `0%`；无血战小人不显示该行，也不改变其属性值）。`MeleeDamageFactor` 有 `<hideAtValue>1</hideAtValue>`，但血战小人即使 0 处伤系数也是 `1.71 ≠ 1`，该行始终可见。
- **1.7 XML Patch 格式实证（与旧版差异，务必注意）**：
  - 1.7 补丁文件根元素必须是 **`<Patch>`（单数）**，子元素为 `<Operation Class="...">`（`ModContentPack.LoadPatches` 与 `Data/Biotech/Patches/*.xml` 实证；若误用旧版 `<Patches>` 会报 `Unexpected document element` 错误且不加载）。
  - 1.7 执行方法名为 `PatchOperation.ApplyWorker`（由 `Apply` 调用）：`PatchOperationAdd.ApplyWorker` 读取 `value`（`XmlContainer`）的 `value.node.ChildNodes`，`ImportNode` 后 `AppendChild` 到 `xpath` 命中的每个节点（默认 `order` 为空即追加到末尾）。
  - 目录发现：`ModContentPack.LoadPatches` 调用 `DirectXmlLoader.XmlAssetsInModFolder(this, "Patches/", ...)`，后者遍历 `mod.foldersToLoadDescendingOrder` 拼 `"Patches/"` 目录；本模组 `LoadFolders.xml` 含 `<li>/</li>`，因此根目录 `Patches/Miles_BloodFight.xml` 会被加载。
  - 类解析时序：`LoadedModManager.LoadAllActiveMods` 顺序为 `LoadModContent`（加载各 Mod 的 DLL）→ `CreateModClasses` → `LoadModXML` → `CombineIntoUnifiedXML` → `ErrorCheckPatches` → `ApplyPatches` → `ParseAndProcessXML`（Def 反序列化），故补丁应用到 `StatDef` XML 后才实例化 `StatPart_BathInBlood`，此时 `MilesTraits.dll` 早已加载完毕。

## 4. 兼容性与风险

- **DLC / 跨模组**：5 个 StatDef 与 XML 补丁目标 `MeleeDamageFactor` 均属于 Core，无 `MayRequire`、无外部 Mod 引用、无 DLC 类型引用；旧存档载入后只是多一个可抽取 `TraitDef` 且 Core `MeleeDamageFactor` 多一个对无血战小人恒不生效的 `StatPart`，存档无需迁移。
- **跨模组 XML 补丁共存**：`PatchOperationAdd` 只向 `parts` 追加节点，不替换列表，与 Core 自带的 `StatPart_ShamblerCrawling`（`MayRequire="Ludeon.RimWorld.Anomaly"`）及其他模组的追加共存（离线模拟已验证原 Anomaly 节点完整保留）。其他模组若也用 `StatPart` 改 `MeleeDamageFactor`，执行顺序按 `parts` 列表顺序（`StatPart.priority` 排序若由游戏执行则按 priority）结算。
- **叠加行为**：常驻 5 项与其他 `statOffsets` 同管线线性相加（包括原版 `Brawler` 命中 `+4`、`Nimble` 闪避 `+15` 等）：例如与 `Nimble` 同持时 `MeleeDodgeChance` 评级点净偏移为 `-25 + 15 = -10`（格斗 10 级评级点 `10-10=0`，闪避仍为 0%）。`MeleeDamageFactor` 的常驻 `statOffsets` 与基因/血清的 `statFactors`（如 `MeleeDamage_Strong` 的 `1.5`）在 `GetValueUnfinalized` 按「先加后乘」结算（`(1+0.71)*1.5 = 2.565`），随后「浴血」`StatPart` 在该总值末尾再加 `0.05 × N`（如 4 处伤则为 `2.565 + 0.2 = 2.765`）。
- **强度风险（玩家已知悉）**：与血战自身 `PainShockThreshold` 99% 上限叠加时，小人可带着较多未愈合外伤仍保持清醒，「浴血」不设上限会持续放大其近战伤害（10 处计入伤时系数 2.21、20 处时 2.71）；但伤口愈合/结疤即扣减，且多外伤同时降低操作/移动/意识并逼近 99% 疼痛休克，属于高风险的自伤狂战循环。
- **与原版 `Brawler` 等无互斥**：玩家确认不写 `conflictingTraits`，也不会设置 `requiredWorkTags` 或工作禁用。
- **文件保护**：修改 `Miles_TraitDefs_S.xml` 与英文文件时完整保留其中兰心蕙性的未提交改动（`WorkSpeedGlobal 0.13`、`SocialImpact 0.26`、`【解语】` 文案与 `modExtensions`）以及英文文件原有的 `ShadowlessLamp` 键；不触碰 `Miles_TraitDefs_A.xml`、`About/preview.png` 等其他本地改动。因新增「浴血」重编了 `1.7/Assemblies/MilesTraits.dll`（包含此前未提交的解语代码与本次 `StatPart_BathInBlood`）。

## 5. 验证计划与结果

### 已完成的离线验证（2026-12-30）

- [x] 1.7 `Assembly-CSharp.dll` IL/元数据核查：`StatWorker.GetValueUnfinalized` 的偏移/乘算顺序与 `FinalizeValue` 的 `parts`/`postProcessCurve`/`minValue`/`maxValue` 顺序；`StatPart.TransformValue(StatRequest, ref float)` 与 `StatPart.ExplanationPart(StatRequest): string` 签名；`GetStatValue` 默认 `cacheStaleAfterTicks=-1` 不缓存；`GetAdditionalOffsetsAndFactorsExplanation` 调用 `ExplanationPart`；`Hediff_Injury`/`Hediff_MissingPart` 继承关系与 `Verse.HediffUtility.IsPermanent`；`StatWorker` 跳过 `Suppressed` 特性；`ModContentPack.LoadPatches` / `PatchOperationAdd.ApplyWorker` / `XmlAssetsInModFolder` 的 `<Patch>` 根节点与目录遍历规则。
- [x] 5 个 StatDef 均存在于 1.7 Core `Stats_Pawns_Combat.xml` / Core Stats Defs，字段名与 `TraitDegreeData.statOffsets` schema 匹配。
- [x] C# 离线编译通过：使用 NuGet `Microsoft.NETCore.App.Ref 10.0.0` 的 `ref\net10.0` 引用 + SDK `6.0.424` `csc.dll`（`/nostdlib+ /target:library /optimize+ /langversion:10.0`）编译全部 `Source/*.cs`，退出码 `0`（仅 CS2023 响应文件 `/noconfig` 提示与 CS1701 `0Harmony` `System.Runtime` 8.0→10.0 统一警告），输出并部署到 `1.7/Assemblies/MilesTraits.dll`（28160 字节）；编译产物经元数据核验包含 `MilesTraits.StatPart_BathInBlood`（基类 `RimWorld.StatPart`，含 `factorPerInjury` 字段、`TransformValue` 与 `ExplanationPart` 方法）。临时编译目录已删除。
- [x] XML 语法解析校验：全工作区 **66 个 XML** 解析 0 错误（含新增补丁与双语 Keyed 文件）。
- [x] 补丁离线 DOM 模拟：按 1.7 `PatchOperationAdd.ApplyWorker` 逻辑对 Core `Stats_Pawns_Combat.xml` 执行 `SelectNodes('/Defs/StatDef[defName="MeleeDamageFactor"]/parts')`（命中 1 个节点）并 `ImportNode` + `AppendChild` `<value>` 子元素，验证补丁后 `parts` 同时包含原 `StatPart_ShamblerCrawling`（`MayRequire="Ludeon.RimWorld.Anomaly"` 保留）与新 `MilesTraits.StatPart_BathInBlood`（`factorPerInjury=0.05`）；根节点确认为 `<Patch>`、无非法非 `<Operation>` 子元素。
- [x] Keyed 键与格式化字符串核对（`string.Format` 模拟 `{0}/{1}` 替换得到 `浴血 (4 处伤): +20%` 与 `Blood bath (4 injuries): +20%`）；确认兰心蕙性本地 `0.13`/`0.26` 与「解语」配置完整保留。
- [x] 文档同步：`docs/TraitTiers.md`、`docs/TraitStatistics.md`（24 个）与本文档已同步更新「浴血」。

### 待游戏内实测（尚未运行游戏验证，保持未勾选）

- [ ] RimWorld 1.7 游戏内验证（需将改动同步到游戏加载目录并重启游戏后，检查开发者控制台与 `Player.log` 无报错/警告，特别注意无 `Unexpected document element in patch XML` 或 `Config error`）：
  - 角色编辑器可搜索到橙色标签「血战」（英文模式 `Blood fight`），描述背景句下方出现金色「【浴血】」被动块且不重复列出 5 项 `statOffsets` 绿字，下方原生属性列表显示：
    - 近战伤害系数 `+71%`
    - 近战命中率 `+30`（无 `%`）
    - 疼痛休克阈值 `+27%`
    - 近战闪避 `-25`（无 `%`）
    - 移动速度 `-0.25`
  - 健康小人基础面板：疼痛休克阈值由 `80%` 变为 `99%`（原生上限），移动速度由 `3.00` 变为 `2.75`；人物「近战伤害系数」属性行在血战小人身上可见（0 处伤时为 `171%`）。
  - **浴血实测**（开发者模式 `Damage`/`Injury` 工具或战斗致伤）：
    - 0 处伤时近战伤害系数 `171%`，属性详情（点属性行打开的 info card）含「浴血 (0 处伤): 0%」说明行（无血战小人不显示该行，近战伤害系数仍按原规则 `hideAtValue=1` 隐藏）；
    - 添加 4 处未愈合外伤（其中可含已包扎未愈合的伤）后，系数变为 `191%`、详情行显示 `浴血 (4 处伤): +20%`，近战攻击实际伤害同步提高；
    - 再制造永久伤疤/断肢缺失/疾病（可用开发者工具或伤疤生成）确认这几类**不计入**处数；同一部位两处不同外伤分别计数；
    - 治愈其中几处外伤后，加成即时回落（无需等待或重开面板）；
    - 无「血战」特性的小人受到同样伤害时，近战伤害系数完全不受「浴血」影响。
  - 不同格斗等级小人的近战实际命中率/闪避率符合曲线换算（例如格斗 10 级：命中率约 80%→96%，闪避约 10%→0%；与「软弱」同持时疼痛休克阈值为 `57%`）；
  - 0 处伤近战武器攻击伤害约为无特性时的 `1.71` 倍（同武器、同部位效率下）；
  - 随机生成特性时可正常 roll 出（权重 `0.05`），无 `conflictingTraits` 报错。
