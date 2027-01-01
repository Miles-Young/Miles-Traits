# 特性设计文档：Miles_S_BountifulHand（丰饶之手）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（`Assembly-CSharp.dll` 文件版本 `1.7.9846.31964` 已核实）。
- **档位**：传奇（S），基准权重 `commonality = 0.05`（参与随机抽取）。
- **意象与玩法定位**：「丰饶之手」——受大地赐福的农耕巧手，播种与收获都得心应手、作物收成丰厚、步履轻快，收获时偶有额外惊喜（S 档种植/收获效率与机动性特性）。
- **英文名**：`bountiful hand`（沿用 S 档小写 label 惯例，如 `blood fight`、`orchid heart`）。
- **档位颜色**：传奇（S）专属橙色 `#FFA030`，写在 `label` 的 `<color>` 标签中（XML 转义为 `&lt;color=#FFA030&gt;`）。

## 1. Def 信息与玩家拍板记录

- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`（追加进 S 档合并文件末尾）。
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`（`.degreeDatas.0.label` / `.degreeDatas.0.description`）。
- `defName`：`Miles_S_BountifulHand`；`commonality`：`0.05`；单阶（degree 0，与现有 S 档一致省略 `<degree>` 节点，默认 0）。
- 常驻 3 项为**纯 XML `statOffsets`**；被动**「丰饶」**采用 **`DefModExtension`（`BountifulHandExtension`）+ Harmony Postfix（`QuestManager.Notify_PlantHarvested`）**，需重编 `1.7/Assemblies/MilesTraits.dll`。
- 无 `conflictingTraits`、无 `skillGains`、无 `requiredWorkTags`、无心情副作用、无 DLC / 外部 Mod 依赖。
- **现行玩家拍板（含 2026-12-31、2027-01-01 修订）**：
  1. **属性行**（含 2027-01-01 修订）：保留 `PlantHarvestYield +0.28`（原生联动药物作物与木材产量，150% 封顶）、`MoveSpeed +0.3`；恢复 `PlantWorkSpeed +0.21`（置于收获效率与移动速度之间），仍不提供 `WorkSpeedGlobal`。
  2. **「能力-丰饶」形态**：收获时自动触发的**被动【丰饶】**（中文 `#FFA030` 块、英文 `#FFD700` 块），不做主动 `Ability`、无冷却。
  3. **触发概率与数量**：保留 **13% 概率**（`chance = 0.13`）；触发时额外产出**当前原版最终收获数量的 50%**（`bonusFraction = 0.5`），小数四舍五入（`Mathf.FloorToInt(stackCount * 0.5f + 0.5f)`，故 1 份→1 份、2 份→1 份、3 份→2 份）。
  4. **触发范围**：收获工作（`Harvest` / `HarvestDesignated`）**与**砍伐工作（`CutPlant` / `CutPlantDesignated`）成功产出时触发；收获失败、产量为 0、无 `harvestedThingDef` 时不触发；割草等无产出作业天然不触发；压缩树拆解不经过 notify、不触发。
  5. **触发提示**：**显示轻量金色文字飘字**（中文 `丰饶 +{额外数量}`、英文 `Bounty +{额外数量}`），键 `Miles_BountifulHand_ExtraYield`。
  6. **执行边界**：工作区实现 + 重编 DLL + 同步游戏 Mods 目录 + 离线验证与文档更新；游戏内实测由玩家自行确认。

## 2. 玩家可见效果（XML 原样）

```xml
<TraitDef>
  <defName>Miles_S_BountifulHand</defName>
  <commonality>0.05</commonality>
  <degreeDatas>
    <li>
      <label>&lt;color=#FFA030&gt;丰饶之手&lt;/color&gt;</label>
      <description>（纯背景文案 + 【丰饶】块，见下）</description>
      <statOffsets>
        <PlantHarvestYield>0.28</PlantHarvestYield>
        <PlantWorkSpeed>0.21</PlantWorkSpeed>
        <MoveSpeed>0.3</MoveSpeed>
      </statOffsets>
    </li>
  </degreeDatas>
  <modExtensions>
    <li Class="MilesTraits.BountifulHandExtension">
      <chance>0.13</chance>
      <bonusFraction>0.5</bonusFraction>
    </li>
  </modExtensions>
</TraitDef>
```

- 中文描述（XML 内换行写作字面 `\n`，`<color>` 转义为 `&lt;color=...&gt;`）：
  `{PAWN_nameDef}的双手仿佛蒙受大地的赐福，指尖拂过之处禾苗茁壮；步履轻快，穿行田垄之间格外利落。田垄之间总是硕果累累，收获时节更是常常能捧出意想不到的额外惊喜。\n\n<color=#FFA030>【丰饶】\n每次收获作物或砍伐树木成功产出时，有 13% 概率额外产出当前收获数量 50% 的同款产物（小数四舍五入）。</color>`
- 英文 label：`&lt;color=#FFA030&gt;bountiful hand&lt;/color&gt;`
- 英文描述（`Miles_S_BountifulHand.degreeDatas.0.description`）：
  `{PAWN_nameDef}'s hands seem blessed by the land itself: seedlings thrive wherever {PAWN_possessive} fingers brush past, and {PAWN_pronoun} moves lightly and swiftly among the rows. {PAWN_possessive} fields always seem heavy with bounty, and come harvest time {PAWN_pronoun} often unearths an unexpected extra share.\n\n<color=#FFD700>Bounty:\nEach successful harvest or tree felling has a 13% chance to yield extra product equal to 50% of the current harvest quantity (rounded half up).</color>`
- **描述约定**：遵循 S 档惯例（`docs/TraitTiers.md`），`statOffsets` 只写背景文案、不手写绿字（由特性提示原生属性列表自动列出）；「丰饶」作为被动说明块保留（中文 `【丰饶】` `#FFA030`，英文块标题 `Bounty:` `#FFD700`）。
- **飘字 Keyed**：键 `Miles_BountifulHand_ExtraYield`（中文 `丰饶 +{0}`、英文 `Bounty +{0}`），文件位于 `Languages/ChineseSimplified/Keyed/Miles_BountifulHand.xml` 与 `Languages/English/Keyed/Miles_BountifulHand.xml`。

## 3. 1.7 机制核查结论（均已按 IL / Core XML 实证）

### 3.1 植物收获效率 +28%（`PlantHarvestYield` `statOffsets` `0.28`）

- Core `Stats_Pawns_WorkGeneral.xml`：`PlantHarvestYield`（官方简中 label「植物收获效率」）`defaultBaseValue=1`、`minValue=0`、**`maxValue=1.5`**、`toStringStyle=PercentZero`、`neverDisabled=true`。
- `skillNeedFactors`：`SkillNeed_Direct`（`Plants` 技能，`valuesPerLevel` 从 0 级 `0.6`、8 级 `1.0` 到 20 级 `1.13`）；`capacityFactors`：`Manipulation`（weight 0.3）、`Sight`（weight 0.2，max 1）。无 `WorkSpeedGlobal` 乘数。
- `StatWorker.GetValueUnfinalized` 结算顺序（IL 实证）：先加 `statOffsets`，再乘 `statFactors`、`skillNeedFactors`、`capacityFactors`，最后 `FinalizeValue` 钳 `minValue`/`maxValue`。因此 `+0.28` 是**在技能系数之前加算**：种植 8 级满操作/视觉且无其他修正时为 `1.28`（128%）；种植 20 级时为 `1.28 × 1.13 = 1.4464`（144.64%，未达 150% 封顶）。绿字显示 **`+28%`**。
- 收获消费逻辑（`JobDriver_PlantWork.MakeNewToils` 内工作完成委托 IL 实证）：
  - 若 `plant.def.plant.harvestedThingDef == null`，直接跳过产出结算进入收尾（无物品产出）。
  - 选择属性：`harvestedThingDef.IsDrug || plant.def.plant.drugForHarvestPurposes` 为真时取 `DrugHarvestYield`，否则取 `PlantHarvestYield`（记为 `loc3 = pawn.GetStatValue(yieldStatDef)`）。
  - 失败判定：仅当 `pawn.RaceProps.Humanlike` 且 `plant.def.plant.harvestFailable` 且 `!plant.Blighted` 时进行 `Rand.Value > loc3` 判定；失败则弹出「收获失败」文字飘字并直接跳到 `IL_0294` 收尾（**不调用 `YieldNow`、不生成物品、不调 `Notify_PlantHarvested`**，随后仍调用 `PlantCollected`）。`loc3 >= 1` 时因 `Rand.Value < 1` 不会再失败。
  - 成功产量：`num = plant.YieldNow()`；若 `loc3 > 1` 则 `num = GenMath.RoundRandom(num * loc3)`（`loc3 <= 1` 不再乘算扣减）。`num > 0` 时才执行 `ThingMaker.MakeThing(harvestedThingDef, null)` → `stackCount = num` → 非玩家派系 `ForbidUtility.SetForbidden` → `Find.QuestManager.Notify_PlantHarvested(pawn, t)` → `GenPlace.TryPlaceThing(...)` → `pawn.records.Increment(RecordDefOf.PlantsHarvested)`。
- **原生连带效果（玩家已确认接受）**：
  - `DrugHarvestYield`（`defaultBaseValue=1`、`maxValue=1.5`）的 XML `<statFactors><li>PlantHarvestYield</li></statFactors>` 原生引用 `PlantHarvestYield`，自身无 `skillNeedFactors`（技能系数经由 `PlantHarvestYield` 继承）。因此只加 `PlantHarvestYield +0.28` 会使 `DrugHarvestYield` 同步从 `1.0` 变为 `1.28`（上限同为 1.5）。若再给 `DrugHarvestYield` 加 offset 会双重叠乘，故本设计刻意只写 `PlantHarvestYield`。
  - `TreeBase` 定义了 `<harvestedThingDef>WoodLog</harvestedThingDef>`（`harvestFailable=false`），树木砍伐与收获共用产量乘算分支且非药物产出用 `PlantHarvestYield`，因此砍树木材产量同样受 `PlantHarvestYield` 加成（原版「植物收获效率」固有行为）。

### 3.2 种植工作速度 +21%（`PlantWorkSpeed` `statOffsets` `0.21`）

- Core `Stats_Pawns_WorkGeneral.xml`：`PlantWorkSpeed`（官方简中 label「种植工作速度」）`defaultBaseValue=1`、`minValue=0.1`、`toStringStyle=PercentZero`、`neverDisabled=true`，`statFactors` 含 `WorkSpeedGlobal`，`skillNeedFactors` 为 `SkillNeed_BaseBonus`（`Plants` 技能），并有 `capacityFactors`。
- 按 `StatWorker.GetValueUnfinalized` 结算顺序，`statOffsets 0.21` 在基础值 1 上加算，再乘 `WorkSpeedGlobal`、种植技能与身体能力系数；绿字显示 `+21%`，作用于播种与收获工作速度。
- 2027-01-01 修订：按玩家要求恢复 `PlantWorkSpeed +0.21`（原 2026-12-31 修订曾移除 `PlantWorkSpeed` 与 `WorkSpeedGlobal`）；`WorkSpeedGlobal` 仍不提供。

### 3.3 移动速度 +0.3（`MoveSpeed` `statOffsets` `0.3`）

- Core `Stats_Pawns_General.xml`：`MoveSpeed`（官方简中 label「移动速度」）`defaultBaseValue=3.0`、`minValue=0.15`、`toStringStyle=FloatTwo`、`formatString={0} c/s`，`capacityFactors` 含 `Moving` 等原生容量系数。
- `statOffsets 0.3` 直接加在基础值上（基础 `3.0 → 3.3 c/s`，绿字显示 `+0.30`），再按原版规则与其他来源的 `statOffsets`/`statFactors`/`parts` 结算。
- 2026-12-31 修订：原 `PlantWorkSpeed +0.21`、`WorkSpeedGlobal +0.1` 曾移除；2027-01-01 已恢复 `PlantWorkSpeed +0.21`，`WorkSpeedGlobal` 仍不提供。

### 3.4 被动「丰饶」实现与挂载点选择

- **实现文件**：
  - C#：`Source/Harmony_BountifulHand.cs`，含：
    - `MilesTraits.BountifulHandExtension : Verse.DefModExtension`（字段 `public float chance = 0.13f;`、`public float bonusFraction = 0.5f;`）；
    - Def 解析统一走 `MilesDefCache`（`Source/MilesUtility.cs`）：首次访问时才 `DefDatabase<TraitDef>.GetNamedSilentFail("Miles_S_BountifulHand")` 并缓存，不在构造函数/静态初始化器查 `DefDatabase`）；
    - `[HarmonyPatch(typeof(QuestManager), nameof(QuestManager.Notify_PlantHarvested))]` 类 `Patch_BountifulHand`（`Postfix(Pawn __0, Thing __1)`，位置注入不依赖参数名）。
  - Harmony 启动：由项目既有 `Source/Harmony_LeaderDeathMourning.cs` 中 `[StaticConstructorOnStartup]` 的 `new Harmony("Miles.Traits").PatchAll(Assembly.GetExecutingAssembly())` 自动扫描注册，无需修改启动文件。
- **为什么不用其他挂载点（1.7 IL 对比结论）**：
  - `Plant.PlantCollected(Pawn, PlantDestructionMode)`：收获失败、产量为 0、`harvestedThingDef == null` 时也会在工作收尾处调用（`IL_0294` 后无条件执行），无法直接区分成功与失败；排除。
  - `Plant.YieldNow()`（无参）：虽只在成功分支（`IL_0152`）被调用，但拿不到收获者 `pawn`（且 `MinifiedTree.Destroy` 也调用它）；排除。
  - `<MakeNewToils>b__1` / `<MakeNewToils>d__11`：编译器生成的闭包/迭代器状态机名称，跨版本/编译器变动脆弱；排除。
  - **`QuestManager.Notify_PlantHarvested(Pawn, Thing)`（选用）**：`RimWorld.QuestManager` 的非静态实例 `void` 方法，参数为 `(Verse.Pawn, Verse.Thing)`；全 `Assembly-CSharp.dll` 扫描确认唯一外部调用点就是上述收获成功且 `num > 0` 分支（原版方法内部遍历任务调 `Quest.Notify_PlantHarvested` → `QuestPart_PlantsHarvested`）。Postfix 在 `TryPlaceThing` 前后均不干涉原物品 `__1`（原物品 `__1` 的生成与放置完全由原版完成）。
- **为什么挂载点同时覆盖砍树（2026-12-30 玩家要求新增）**：1.7 的 `JobDriver_PlantWork`（`JobDriver_PlantHarvest` / `JobDriver_PlantCut` 共同继承）把**产出结算放在同一个工作完成委托**里（`<>c__DisplayClass11_0`）：`plant.def.plant.harvestedThingDef == null` → 直接跳过产出；否则按 `PlantHarvestYield`（药物作物走 `DrugHarvestYield`）结算 → `YieldNow()` → `num > 0` → `MakeThing` → `Find.QuestManager.Notify_PlantHarvested(pawn, stack)`。树木（Core `TreeBase`：`harvestedThingDef = WoodLog`、`harvestFailable = false`、`harvestYield` 25~60、`harvestMinGrowth = 0.40`）**走的是同一条分支**，所以砍倒一棵树时原版同样会调用 `Notify_PlantHarvested` —— 只需把 Postfix 的 job 过滤从"仅 Harvest/HarvestDesignated"放宽到"Harvest/HarvestDesignated/CutPlant/CutPlantDesignated"即可，无需新补丁点。
  - 边界：割草等 `harvestedThingDef` 为 null 的植物不产出 → 原版不会调用 notify → 【丰饶】天然不触发；烧毁的树（`BurnedTree`，WoodLog×4）会触发；**压缩树（MinifiedTree）拆解走 `MinifiedTree.Destroy` 自己掉木头、不经过 notify → 不触发**（要支持需另加补丁点，未做）；砍树时额外掉落的是当前木材收获数量 50% 的 `WoodLog`（小数四舍五入）。

- **触发过滤顺序（Postfix 内部）**：
  1. `pawn` / `harvestThing` 非空，`!pawn.Dead`，`pawn.story?.traits` 非空；
  2. 当前工作 `pawn.CurJob` 非空，且 `job.def` 属于 **收获或砍伐**：`JobDefOf.Harvest` / `JobDefOf.HarvestDesignated`（收获作物与野生植物）/ `JobDefOf.CutPlant` / `JobDefOf.CutPlantDesignated`（砍伐树木、割草）；
  3. `pawn.story.traits.HasTrait(traitDef)`：1.7 `TraitSet.HasTrait(TraitDef)` IL 已核实内部检查 `Trait.get_Suppressed`（被压制特性返回 `false`），故特性被压制时【丰饶】与两项 `statOffsets` 同步失效；
  4. 读取 `ext = traitDef.GetModExtension<BountifulHandExtension>()`，要求 `ext != null && ext.chance > 0f && ext.bonusFraction > 0f`；`pawn.Map` 非空；
  5. 计算额外数量：`extraCount = Mathf.FloorToInt(harvestThing.stackCount * ext.bonusFraction + 0.5f)`（`harvestThing.stackCount` 即原版最终本次收获数量，已含 `YieldNow()` 与 `PlantHarvestYield`/`DrugHarvestYield` 乘算；0.5 四舍五入，故 1→1、2→1、3→2）；`extraCount <= 0` 时早退；
  6. `Rand.Chance(ext.chance)`（13%）判定通过；
  7. 生成额外物品：`ThingMaker.MakeThing(harvestThing.def, null)`，`stackCount = extraCount`；非玩家派系（`pawn.Faction != Faction.OfPlayer`）执行 `ForbidUtility.SetForbidden(extra, true, true)`（与原版收获一致）；`GenPlace.TryPlaceThing(extra, pawn.Position, map, ThingPlaceMode.Near)`（1.7 `ThingPlaceMode` 枚举为 `Direct=0, Near=1, Radius=2`，可选参数默认 `squareRadius = 1`，与原版收获调用的放置模式一致）。
  8. 飘字提示：`MoteMaker.ThrowText(pawn.DrawPos, map, "Miles_BountifulHand_ExtraYield".Translate(extraCount).Resolve(), new Color(1f, 0.84f, 0f), 3.65f)`（颜色对应金色 `#FFD700`，位置用已生成在地图上的 `pawn.DrawPos` 而非尚未 spawn 的原版 `harvestThing.DrawPos`）。
- **不会污染任务计数与统计**：与原版 `ThingComp.GetAdditionalHarvestYield` 循环里的额外产出物一致，只 `MakeThing` + `TryPlaceThing`（含原版联动的 `Notify_PlantHarvested` 内部任务通知只针对原版那一份 `t` 调用一次，我们的 Postfix 不再调用 `Notify_PlantHarvested`，也不手动 `Increment(PlantsHarvested)`），因此不会重复推进「收获 N 份作物」类任务目标或收获记录，也不会递归触发本补丁。

## 4. 兼容性与风险

- **DLC / 跨模组**：相关 StatDef（`PlantHarvestYield`、`PlantWorkSpeed`、`MoveSpeed`，以及原生关联的 `DrugHarvestYield`）、`JobDefOf.Harvest`/`HarvestDesignated`/`CutPlant`/`CutPlantDesignated`、`QuestManager.Notify_PlantHarvested` 均为 Core 内容，无 DLC 硬依赖、无外部 Mod 引用、不 patch 其他 Mod 文件。
- **存档兼容**：仅新增一个可随机抽取的 `TraitDef` 和它的运行时判定代码，不修改既有 Def 的 `defName`，无需存档迁移。
- **叠加与其他 Mod**：
  - 三项 `statOffsets` 与其他来源的偏移原生加算，`PlantHarvestYield` 受 150% 上限约束（高种植技能或其他产量特性叠加时 +28% 的实际边际收益会被上限部分压缩）；`PlantWorkSpeed +0.21` 与播种熟手等同属性偏移原生累加，并受 `WorkSpeedGlobal` 乘算。
  - 其他 Mod 若在 `Notify_PlantHarvested` 上做 Prefix 跳过原版调用，则可能连带跳过本 Postfix；若其他 Mod 修改 `Harvest`/`CutPlant` 工作的自定义 driver 但不走对应 `JobDefOf`（例如自定义新 `JobDef`），则不会触发【丰饶】。这些都属于标准被动实现的常规边界。
  - 高产量收获会增加地面物品与搬运需求（原版机制自然结果）。
- **文件保护**：未触碰 `Miles_TraitDefs_A.xml`、兰心蕙性本地 `WorkSpeedGlobal 0.13` / `SocialImpact 0.26` 与解语配置、英文文件原有重复 `ShadowlessLamp` 键、`LoadFolders.xml`、`1.7/Mugirl/`、`About/preview.png` 等本地未提交改动。重编的 `1.7/Assemblies/MilesTraits.dll` 同时包含解语、浴血（`StatPart_BathInBlood`）与本次丰饶之手代码。

## 5. 验证计划与结果

### 已完成的离线验证（2026-12-30 初始版，数值见当时记录；现行版见下方 2026-12-31 复核）

- [x] 1.7 `Assembly-CSharp.dll` IL 与元数据核查：`StatWorker.GetValueUnfinalized` 偏移/乘算顺序；`JobDriver_PlantWork` 收获分支（失败跳转到收尾、成功 `YieldNow` 与 `loc3 > 1` 乘算、`num > 0` 后 `MakeThing` → `SetForbidden` → `Notify_PlantHarvested` → `TryPlaceThing` → `records.Increment` → `GetAdditionalHarvestYield` → `PlantCollected`）；`Notify_PlantHarvested` 唯一调用点与签名 `(Pawn, Thing)`；`JobDefOf.Harvest`/`HarvestDesignated` 字段存在；`PlantHarvestYield`/`DrugHarvestYield`/`PlantWorkSpeed`/`WorkSpeedGlobal` 的 Core XML `maxValue`、`statFactors`、`skillNeedFactors`；`TraitSet.HasTrait` 检查 `get_Suppressed`；`ThingMaker.MakeThing(ThingDef, ThingDef)`、`Thing.stackCount`（public 字段）、`GenPlace.TryPlaceThing` 签名与 `ThingPlaceMode.Near=1`、`ForbidUtility.SetForbidden(Thing, bool, bool)`、`MoteMaker.ThrowText(Vector3, Map, string, Color, float)`、`TaggedString.Resolve()` 均已核对存在。
- [x] C# 离线编译通过：NuGet `Microsoft.NETCore.App.Ref 10.0.0` 的 `ref\net10.0`（167 个引用程序集）+ RimWorld 根目录 `Assembly-CSharp.dll`/`UnityStubs.dll`/`Waylith.dll`/`Waylith.UnityCompat.dll` + workshop `2009463077/1.7/Assemblies/0Harmony.dll`，使用 SDK `6.0.424` `csc.dll`（`/nostdlib+ /target:library /optimize+ /langversion:10.0 /nullable:disable`，`.rsp` 响应文件编译全部 16 个 `Source/*.cs`），退出码 `0`，仅 `CS1701`（`0Harmony` 的 `System.Runtime` 8.0→10.0）警告；输出部署到 `1.7/Assemblies/MilesTraits.dll`（29184 字节）。
- [x] 新 DLL 元数据核验：包含 `MilesTraits.BountifulHandExtension`（基类 `DefModExtension`）、`MilesTraits.Patch_BountifulHand`（带 `HarmonyPatch(typeof(QuestManager), "Notify_PlantHarvested")` 特性）、`MilesTraits.StatPart_BathInBlood`、`MilesTraits.Patch_OrchidHeartJieyu` 等既有类型，类型完整未丢失。
- [x] XML 语法与 Def 引用核对：全工作区 XML 解析 0 错误；`Miles_S_BountifulHand` 唯一，`commonality=0.05`，`degreeDatas/li/statOffsets` 三个 StatDef 均存在于 Core XML 且元素名匹配，`modExtensions` 类名与程序集类型一致；英文 DefInjected 两个新键存在且原有 `ShadowlessLamp` 键原样保留；中英 Keyed 键名一致、`{0}` 占位匹配；兰心蕙性本地 `0.13`/`0.26` 未变。
- [x] 文档同步：`docs/TraitTiers.md`、`docs/TraitStatistics.md`（总数更新为 25）与本文档已同步更新「丰饶之手」；临时编译与调研目录已清理。

### 已完成的离线验证（2026-12-31 修订版）

- [x] 1.7 `Assembly-CSharp.dll` IL 复核：`QuestManager.Notify_PlantHarvested(Pawn, Thing)` 唯一调用点在 `JobDriver_PlantWork` 工作完成委托的 `num > 0` 分支，传入 `Thing` 的 `stackCount` 即原版最终本次收获数量（`Plant.YieldNow()` 经 `PlantHarvestYield`/`DrugHarvestYield` 乘算并 `GenMath.RoundRandom` 取整）；Core `Stats_Pawns_General.xml` 核实 `MoveSpeed` 存在且为浮点可偏移属性（`defaultBaseValue=3.0`）。
- [x] C# 编译通过（SDK `6.0.424` `csc.dll` + `Microsoft.NETCore.App.Ref 10.0.16` 167 个引用 + 1.7 程序集，退出码 `0`，仅既有 `CS1701` 0Harmony 警告）；输出写入 `1.7/Assemblies/MilesTraits.dll`。
- [x] 新 DLL 元数据核验：`BountifulHandExtension` 字段为 `chance=0.13f`、`bonusFraction=0.5f`；`Patch_BountifulHand` 保留 `[HarmonyPatch(typeof(QuestManager), "Notify_PlantHarvested")]`，额外数量计算为 `Mathf.FloorToInt(__1.stackCount * bonusFraction + 0.5f)`。
- [x] XML 解析 `79 / 79` 通过；`Miles_S_BountifulHand` 唯一，`statOffsets` 为 `PlantHarvestYield 0.28` 与 `MoveSpeed 0.3`（已移除 `PlantWorkSpeed`/`WorkSpeedGlobal`），`modExtensions` 字段与 C# 一致；中英 Keyed `{0}` 占位匹配。

### 已完成的离线验证（2027-01-01 恢复 `PlantWorkSpeed +0.21`）

- [x] 1.7 Core XML 核实：`PlantWorkSpeed` 存在于 `Stats_Pawns_WorkGeneral.xml`（`defaultBaseValue=1`、`minValue=0.1`、`toStringStyle=PercentZero`、`statFactors` 含 `WorkSpeedGlobal`、`skillNeedFactors` 为 `SkillNeed_BaseBonus`、`capacityFactors` 含 `Manipulation`/`Sight`）；`PlantHarvestYield`、`MoveSpeed` 同样存在。
- [x] XML 解析 `79 / 79` 通过；`Miles_S_BountifulHand` 的 `statOffsets` 顺序与数值为 `PlantHarvestYield 0.28` → `PlantWorkSpeed 0.21` → `MoveSpeed 0.3`；仅改 XML 与文档，C# 与 `1.7/Assemblies/MilesTraits.dll` 未改动，无需重编。

### 待游戏内实测（本环境未运行 RimWorld，保持未勾选）

- [ ] 将工作区同步到游戏 Mod 目录并在 RimWorld 1.7 中启用，检查开发者控制台与 `Player.log` 无报错/警告（尤其无 Harmony patch 失败、XML Def 反序列化错误、DefInjected 报错）：
  - 角色编辑器可搜索到橙色「丰饶之手」（英文 `bountiful hand`），描述下方有「【丰饶】」说明块，原生属性修正列表显示「植物收获效率 +28%」「种植工作速度 +21%」「移动速度 +0.30」且不显示全局工作速度加成；
  - 收获作物或砍树成功产出时 13% 概率额外掉落当前收获数量 50%（四舍五入，如原版收 1 份→+1、收 2 份→+1、收 3 份→+2）的同款物品，并弹出「丰饶 +{额外数量}」飘字；英文语言下显示 `Bounty +{额外数量}`；
  - 收获失败、枯病/零产量植株、割草等无产出作业确认【丰饶】不触发；压缩树拆解仍不触发；
  - 特性被压制时三项属性修正与【丰饶】额外产出同时失效；
  - 确认「收获作物」任务计数与角色收获统计不会因额外物品而重复增加。
