# 特性设计文档：Miles_S_BountifulHand（丰饶之手）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7（`Assembly-CSharp.dll` 文件版本 `1.7.9846.31964` 已核实）。
- **档位**：传奇（S），基准权重 `commonality = 0.05`（参与随机抽取）。
- **意象与玩法定位**：「丰饶之手」——受大地赐福的农耕巧手，种田与农活利落高效、作物收成丰厚，收获时偶有额外惊喜（S 档种植/收获专精特性）。
- **英文名**：`bountiful hand`（沿用 S 档小写 label 惯例，如 `blood fight`、`orchid heart`）。
- **档位颜色**：传奇（S）专属橙色 `#FFA030`，写在 `label` 的 `<color>` 标签中（XML 转义为 `&lt;color=#FFA030&gt;`）。

## 1. Def 信息与玩家拍板记录

- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`（追加进 S 档合并文件末尾）。
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`（`.degreeDatas.0.label` / `.degreeDatas.0.description`）。
- `defName`：`Miles_S_BountifulHand`；`commonality`：`0.05`；单阶（degree 0，与现有 S 档一致省略 `<degree>` 节点，默认 0）。
- 常驻 3 项为**纯 XML `statOffsets`**；被动**「丰饶」**采用 **`DefModExtension`（`BountifulHandExtension`）+ Harmony Postfix（`QuestManager.Notify_PlantHarvested`）**，需重编 `1.7/Assemblies/MilesTraits.dll`。
- 无 `conflictingTraits`、无 `skillGains`、无 `requiredWorkTags`、无心情副作用、无 DLC / 外部 Mod 依赖。
- **玩家对设计方案 6 项拍板（全部选择推荐项）**：
  1. **三项属性原生联动**：接受纯 XML `statOffsets`（`PlantHarvestYield 0.35`、`PlantWorkSpeed 0.27`、`WorkSpeedGlobal 0.1`）带来的 1.7 原生语义：① `WorkSpeedGlobal` 是 `PlantWorkSpeed` 的原生 `statFactors` 乘数，叠加后种植速度约为 `1.27 × 1.10 = 1.397`，且「种植速度」原生同时加速播种、收获工作与砍伐/割草工时；② `PlantHarvestYield` 是 `DrugHarvestYield` 的原生 `statFactors` 乘数并参与木材产量结算，因此 `+35%` 自动覆盖药物作物与砍树木材，均受 150% 上限约束。
  2. **「能力-丰饶」形态**：收获时自动触发的**被动【丰饶】**（描述金色 `#FFD700` 块），不做主动 `Ability`、无冷却。
  3. **「1 份同款作物」数量**：**固定 1 个物品单位**（`stackCount = 1`），而非 `harvestYield` 一株基础收获量。
  4. **触发范围**：**仅收获工作全部产出**（`JobDefOf.Harvest` / `JobDefOf.HarvestDesignated`），含种植作物与野生植物收获、草药/烟叶/啤酒花等所有作物收获物；排除 `CutPlant` 伐木/割草。收获失败、产量为 0（`num <= 0`）、无 `harvestedThingDef` 时均不触发。
  5. **触发提示**：**显示轻量金色文字飘字**（中文 `丰饶 +1`、英文 `Bounty +1`），新增中英 Keyed 各 1 条（键 `Miles_BountifulHand_ExtraYield`）。
  6. **执行边界**：**批准仅离线落地**——实现 XML/C#/翻译、重编 DLL、离线验证与文档更新；**不同步游戏 `Mods\Miles' Traits` 副本、不做游戏内实测、不 git 提交**。

## 2. 玩家可见效果（XML 原样）

```xml
<TraitDef>
  <defName>Miles_S_BountifulHand</defName>
  <commonality>0.05</commonality>
  <degreeDatas>
    <li>
      <label>&lt;color=#FFA030&gt;丰饶之手&lt;/color&gt;</label>
      <description>（纯背景文案 + 金色【丰饶】块，见下）</description>
      <statOffsets>
        <PlantHarvestYield>0.35</PlantHarvestYield>
        <PlantWorkSpeed>0.27</PlantWorkSpeed>
        <WorkSpeedGlobal>0.1</WorkSpeedGlobal>
      </statOffsets>
    </li>
  </degreeDatas>
  <modExtensions>
    <li Class="MilesTraits.BountifulHandExtension">
      <chance>0.13</chance>
      <extraCount>1</extraCount>
    </li>
  </modExtensions>
</TraitDef>
```

- 中文描述（XML 内换行写作字面 `\n`，`<color>` 转义为 `&lt;color=...&gt;`）：
  `{PAWN_nameDef}的双手仿佛蒙受大地的赐福，指尖拂过之处禾苗茁壮，做起农活来干净利落、事半功倍。田垄之间总是硕果累累，收获时节更是常常能捧出意想不到的额外惊喜。\n\n<color=#FFD700>【丰饶】\n每次收获作物或砍伐树木成功产出时，有 13% 概率额外产出 1 份同款产物。</color>`
- 英文 label：`&lt;color=#FFA030&gt;bountiful hand&lt;/color&gt;`
- 英文描述（`Miles_S_BountifulHand.degreeDatas.0.description`）：
  `{PAWN_nameDef}'s hands seem blessed by the land itself: seedlings thrive wherever {PAWN_possessive} fingers brush past, and farm work flows swift and sure. {PAWN_possessive} fields always seem heavy with bounty, and come harvest time {PAWN_pronoun} often unearths an unexpected extra share.\n\n<color=#FFD700>Bounty:\nEach successful harvest or tree felling has a 13% chance to yield 1 extra unit of the same product.</color>`
- **描述约定**：遵循 S 档惯例（`docs/TraitTiers.md`），3 项 `statOffsets` 只写背景文案、不手写绿字（由特性提示原生属性列表自动列出）；「丰饶」作为金色 `#FFD700` 被动说明块保留（中文标题 `【丰饶】`，英文块标题 `Bounty:`）。
- **飘字 Keyed**：键 `Miles_BountifulHand_ExtraYield`（中文 `丰饶 +{0}`、英文 `Bounty +{0}`），文件位于 `Languages/ChineseSimplified/Keyed/Miles_BountifulHand.xml` 与 `Languages/English/Keyed/Miles_BountifulHand.xml`。

## 3. 1.7 机制核查结论（均已按 IL / Core XML 实证）

### 3.1 植物收获效率 +35%（`PlantHarvestYield` `statOffsets` `0.35`）

- Core `Stats_Pawns_WorkGeneral.xml`：`PlantHarvestYield`（官方简中 label「植物收获效率」）`defaultBaseValue=1`、`minValue=0`、**`maxValue=1.5`**、`toStringStyle=PercentZero`、`neverDisabled=true`。
- `skillNeedFactors`：`SkillNeed_Direct`（`Plants` 技能，`valuesPerLevel` 从 0 级 `0.6`、8 级 `1.0` 到 20 级 `1.13`）；`capacityFactors`：`Manipulation`（weight 0.3）、`Sight`（weight 0.2，max 1）。无 `WorkSpeedGlobal` 乘数。
- `StatWorker.GetValueUnfinalized` 结算顺序（IL 实证）：先加 `statOffsets`，再乘 `statFactors`、`skillNeedFactors`、`capacityFactors`，最后 `FinalizeValue` 钳 `minValue`/`maxValue`。因此 `+0.35` 是**在技能系数之前加算**：种植 8 级满操作/视觉且无其他修正时为 `1.35`（135%）；种植 20 级时为 `1.35 × 1.13 = 1.5255` → **封顶 150%**。绿字显示 **`+35%`**。
- 收获消费逻辑（`JobDriver_PlantWork.MakeNewToils` 内工作完成委托 IL 实证）：
  - 若 `plant.def.plant.harvestedThingDef == null`，直接跳过产出结算进入收尾（无物品产出）。
  - 选择属性：`harvestedThingDef.IsDrug || plant.def.plant.drugForHarvestPurposes` 为真时取 `DrugHarvestYield`，否则取 `PlantHarvestYield`（记为 `loc3 = pawn.GetStatValue(yieldStatDef)`）。
  - 失败判定：仅当 `pawn.RaceProps.Humanlike` 且 `plant.def.plant.harvestFailable` 且 `!plant.Blighted` 时进行 `Rand.Value > loc3` 判定；失败则弹出「收获失败」文字飘字并直接跳到 `IL_0294` 收尾（**不调用 `YieldNow`、不生成物品、不调 `Notify_PlantHarvested`**，随后仍调用 `PlantCollected`）。`loc3 >= 1` 时因 `Rand.Value < 1` 不会再失败。
  - 成功产量：`num = plant.YieldNow()`；若 `loc3 > 1` 则 `num = GenMath.RoundRandom(num * loc3)`（`loc3 <= 1` 不再乘算扣减）。`num > 0` 时才执行 `ThingMaker.MakeThing(harvestedThingDef, null)` → `stackCount = num` → 非玩家派系 `ForbidUtility.SetForbidden` → `Find.QuestManager.Notify_PlantHarvested(pawn, t)` → `GenPlace.TryPlaceThing(...)` → `pawn.records.Increment(RecordDefOf.PlantsHarvested)`。
- **原生连带效果（玩家已确认接受）**：
  - `DrugHarvestYield`（`defaultBaseValue=1`、`maxValue=1.5`）的 XML `<statFactors><li>PlantHarvestYield</li></statFactors>` 原生引用 `PlantHarvestYield`，自身无 `skillNeedFactors`（技能系数经由 `PlantHarvestYield` 继承）。因此只加 `PlantHarvestYield +0.35` 会使 `DrugHarvestYield` 同步从 `1.0` 变为 `1.35`（上限同为 1.5）。若再给 `DrugHarvestYield` 加 offset 会双重叠乘至 `1.35 × 1.35 = 1.8225`（顶满 150%），故本设计刻意只写 `PlantHarvestYield`。
  - `TreeBase` 定义了 `<harvestedThingDef>WoodLog</harvestedThingDef>`（`harvestFailable=false`），树木砍伐与收获共用产量乘算分支且非药物产出用 `PlantHarvestYield`，因此砍树木材产量同样受 `PlantHarvestYield` 加成（原版「植物收获效率」固有行为）。

### 3.2 种植速度 +27%（`PlantWorkSpeed` `statOffsets` `0.27`）

- Core XML：`PlantWorkSpeed`（官方简中 label「种植速度」）英文描述原文为 *"The speed at which this person sows and harvests plants."*，`defaultBaseValue=1`、`minValue=0.1`（无 max）、`PercentZero`。
- `<statFactors><li>WorkSpeedGlobal</li></statFactors>`；`skillNeedFactors` 为 `SkillNeed_BaseBonus`（`Plants` 技能，`baseValue=0.08`、`bonusPerLevel=0.115`）；`capacityFactors` 为 `Manipulation`（weight 1）与 `Sight`（weight 0.3，max 1）。
- 实际加速范围（IL 全程序集引用扫描实证）：
  - `JobDriver_PlantSow`（播种）、`JobDriver_PlantSeed`（补种）的工时累加闭包直接引用 `StatDefOf.PlantWorkSpeed`；
  - `JobDriver_PlantWork.WorkDonePerTick` 调用 `GetStatValue(PlantWorkSpeed)`（乘生长曲线因子 `Mathf.Lerp(3.3f, 1f, plant.Growth)`），而 `JobDriver_PlantHarvest`、`JobDriver_PlantHarvest_Designated`（继承 `JobDriver_PlantHarvest`）与 `JobDriver_PlantCut`、`JobDriver_PlantCut_Designated` 均继承 `JobDriver_PlantWork` 且不覆写 `WorkDonePerTick`——因此收获工作和砍伐/割草工作本身的工时进度也会被加速。
- 叠加 `WorkSpeedGlobal +0.1` 后：由于 `WorkSpeedGlobal` 是 `PlantWorkSpeed` 的原生乘数，`PlantWorkSpeed` 最终值 = `(1 + 0.27) × GetStatValue(WorkSpeedGlobal) × 技能系数 × 能力系数`；光照与身体正常、技能 8 级时 `WorkSpeedGlobal = 1.10`，`PlantWorkSpeed = 1.27 × 1.10 = 1.397`（面板约 `139.7%`）。绿字本身按 `PercentZero` 显示 `+27%`。

### 3.3 全局工作速度 +10%（`WorkSpeedGlobal` `statOffsets` `0.1`）

- Core XML：`WorkSpeedGlobal`（官方简中 label「全局工作速度」）`defaultBaseValue=1`、`minValue=0.3`（无 max）、`PercentZero`。`parts` 含 `StatPart_Glow`（光照影响，全亮 1.0、暗处最低约 0.8）、`StatPart_Slave`（Ideology）、`StatPart_OverseerStatOffset`（Biotech）、`StatPart_Age`（Biotech）。
- `statOffsets 0.1` 使基础值 `1 → 1.1`（绿字 `+10%`），再与光照等 `parts` 因子正常乘算。原生通过各工作速度 StatDef 的 `statFactors` 引用 `WorkSpeedGlobal` 生效（采矿、深钻、打磨、采集动物产物、种植速度、建造、破解、医疗包扎、手术、冶炼、通用劳作、制药、烹饪速度等），另有少量 C# 直接读取（如刷漆工作）；不改动全局 StatDef 定义。

### 3.4 被动「丰饶」实现与挂载点选择

- **实现文件**：
  - C#：`Source/Harmony_BountifulHand.cs`，含：
    - `MilesTraits.BountifulHandExtension : Verse.DefModExtension`（字段 `public float chance = 0.13f;`、`public int extraCount = 1;`）；
    - 内部懒加载持有类 `MilesBountifulHandDefs`（首次访问时才 `DefDatabase<TraitDef>.GetNamedSilentFail("Miles_S_BountifulHand")` 并缓存，不在构造函数/静态初始化器查 `DefDatabase`）；
    - `[HarmonyPatch(typeof(QuestManager), nameof(QuestManager.Notify_PlantHarvested))]` 类 `Patch_BountifulHand`（`Postfix(Pawn __0, Thing __1)`，位置注入不依赖参数名）。
  - Harmony 启动：由项目既有 `Source/Harmony_LeaderDeathMourning.cs` 中 `[StaticConstructorOnStartup]` 的 `new Harmony("Miles.Traits").PatchAll(Assembly.GetExecutingAssembly())` 自动扫描注册，无需修改启动文件。
- **为什么不用其他挂载点（1.7 IL 对比结论）**：
  - `Plant.PlantCollected(Pawn, PlantDestructionMode)`：收获失败、产量为 0、`harvestedThingDef == null` 时也会在工作收尾处调用（`IL_0294` 后无条件执行），无法直接区分成功与失败；排除。
  - `Plant.YieldNow()`（无参）：虽只在成功分支（`IL_0152`）被调用，但拿不到收获者 `pawn`（且 `MinifiedTree.Destroy` 也调用它）；排除。
  - `<MakeNewToils>b__1` / `<MakeNewToils>d__11`：编译器生成的闭包/迭代器状态机名称，跨版本/编译器变动脆弱；排除。
  - **`QuestManager.Notify_PlantHarvested(Pawn, Thing)`（选用）**：`RimWorld.QuestManager` 的非静态实例 `void` 方法，参数为 `(Verse.Pawn, Verse.Thing)`；全 `Assembly-CSharp.dll` 扫描确认唯一外部调用点就是上述收获成功且 `num > 0` 分支（原版方法内部遍历任务调 `Quest.Notify_PlantHarvested` → `QuestPart_PlantsHarvested`）。Postfix 在 `TryPlaceThing` 前后均不干涉原物品 `__1`（原物品 `__1` 的生成与放置完全由原版完成）。
- **为什么挂载点同时覆盖砍树（2026-12-30 玩家要求新增）**：1.7 的 `JobDriver_PlantWork`（`JobDriver_PlantHarvest` / `JobDriver_PlantCut` 共同继承）把**产出结算放在同一个工作完成委托**里（`<>c__DisplayClass11_0`）：`plant.def.plant.harvestedThingDef == null` → 直接跳过产出；否则按 `PlantHarvestYield`（药物作物走 `DrugHarvestYield`）结算 → `YieldNow()` → `num > 0` → `MakeThing` → `Find.QuestManager.Notify_PlantHarvested(pawn, stack)`。树木（Core `TreeBase`：`harvestedThingDef = WoodLog`、`harvestFailable = false`、`harvestYield` 25~60、`harvestMinGrowth = 0.40`）**走的是同一条分支**，所以砍倒一棵树时原版同样会调用 `Notify_PlantHarvested` —— 只需把 Postfix 的 job 过滤从"仅 Harvest/HarvestDesignated"放宽到"Harvest/HarvestDesignated/CutPlant/CutPlantDesignated"即可，无需新补丁点。
  - 边界：割草等 `harvestedThingDef` 为 null 的植物不产出 → 原版不会调用 notify → 【丰饶】天然不触发；烧毁的树（`BurnedTree`，WoodLog×4）会触发；**压缩树（MinifiedTree）拆解走 `MinifiedTree.Destroy` 自己掉木头、不经过 notify → 不触发**（要支持需另加补丁点，未做）；砍树时额外掉落的是 1 份 `WoodLog`（与"额外 1 份同款物品"规则一致）。

- **触发过滤顺序（Postfix 内部）**：
  1. `pawn` / `harvestThing` 非空，`!pawn.Dead`，`pawn.story?.traits` 非空；
  2. 当前工作 `pawn.CurJob` 非空，且 `job.def` 属于 **收获或砍伐**：`JobDefOf.Harvest` / `JobDefOf.HarvestDesignated`（收获作物与野生植物）/ `JobDefOf.CutPlant` / `JobDefOf.CutPlantDesignated`（砍伐树木、割草）；
  3. `pawn.story.traits.HasTrait(traitDef)`：1.7 `TraitSet.HasTrait(TraitDef)` IL 已核实内部检查 `Trait.get_Suppressed`（被压制特性返回 `false`），故特性被压制时【丰饶】与三项 `statOffsets` 同步失效；
  4. 读取 `ext = traitDef.GetModExtension<BountifulHandExtension>()`，要求 `ext != null && ext.chance > 0f && ext.extraCount > 0`；`pawn.Map` 非空；
  5. `Rand.Chance(ext.chance)`（13%）判定通过；
  6. 生成额外物品：`ThingMaker.MakeThing(harvestThing.def, null)`，`stackCount = ext.extraCount`（1）；非玩家派系（`pawn.Faction != Faction.OfPlayer`）执行 `ForbidUtility.SetForbidden(extra, true, true)`（与原版收获一致）；`GenPlace.TryPlaceThing(extra, pawn.Position, map, ThingPlaceMode.Near)`（1.7 `ThingPlaceMode` 枚举为 `Direct=0, Near=1, Radius=2`，可选参数默认 `squareRadius = 1`，与原版收获调用的放置模式一致）。
  7. 飘字提示：`MoteMaker.ThrowText(pawn.DrawPos, map, "Miles_BountifulHand_ExtraYield".Translate(ext.extraCount).Resolve(), new Color(1f, 0.84f, 0f), 3.65f)`（颜色对应金色 `#FFD700`，位置用已生成在地图上的 `pawn.DrawPos` 而非尚未 spawn 的原版 `harvestThing.DrawPos`）。
- **不会污染任务计数与统计**：与原版 `ThingComp.GetAdditionalHarvestYield` 循环里的额外产出物一致，只 `MakeThing` + `TryPlaceThing`（含原版联动的 `Notify_PlantHarvested` 内部任务通知只针对原版那一份 `t` 调用一次，我们的 Postfix 不再调用 `Notify_PlantHarvested`，也不手动 `Increment(PlantsHarvested)`），因此不会重复推进「收获 N 份作物」类任务目标或收获记录，也不会递归触发本补丁。

## 4. 兼容性与风险

- **DLC / 跨模组**：4 个相关 StatDef（`PlantHarvestYield`、`PlantWorkSpeed`、`WorkSpeedGlobal`，以及原生关联的 `DrugHarvestYield`）、`JobDefOf.Harvest`/`HarvestDesignated`、`QuestManager.Notify_PlantHarvested` 均为 Core 内容，无 DLC 硬依赖、无外部 Mod 引用、不 patch 其他 Mod 文件。
- **存档兼容**：仅新增一个可随机抽取的 `TraitDef` 和它的运行时判定代码，不修改既有 Def 的 `defName`，无需存档迁移。
- **叠加与其他 Mod**：
  - 三项 `statOffsets` 与其他来源的偏移原生加算，受 `PlantHarvestYield` 150% 上限约束（高种植技能或其他产量特性叠加时 +35% 的实际边际收益会被上限部分压缩，玩家已知悉）。
  - 其他 Mod 若在 `Notify_PlantHarvested` 上做 Prefix 跳过原版调用，则可能连带跳过本 Postfix；若其他 Mod 修改 `Harvest` 工作的自定义 driver 但不走 `JobDefOf.Harvest`/`HarvestDesignated`（例如自定义新 `JobDef`），则不会触发【丰饶】。这些都属于标准被动实现的常规边界。
  - 收获速度与产量提升会增加地面物品与搬运需求（原版机制自然结果）。
- **文件保护**：未触碰 `Miles_TraitDefs_A.xml`、兰心蕙性本地 `WorkSpeedGlobal 0.13` / `SocialImpact 0.26` 与解语配置、英文文件原有重复 `ShadowlessLamp` 键、`LoadFolders.xml`、`1.7/Mugirl/`、`About/preview.png` 等本地未提交改动。重编的 `1.7/Assemblies/MilesTraits.dll` 同时包含解语、浴血（`StatPart_BathInBlood`）与本次丰饶之手代码。

## 5. 验证计划与结果

### 已完成的离线验证（2026-12-30）

- [x] 1.7 `Assembly-CSharp.dll` IL 与元数据核查：`StatWorker.GetValueUnfinalized` 偏移/乘算顺序；`JobDriver_PlantWork` 收获分支（失败跳转到收尾、成功 `YieldNow` 与 `loc3 > 1` 乘算、`num > 0` 后 `MakeThing` → `SetForbidden` → `Notify_PlantHarvested` → `TryPlaceThing` → `records.Increment` → `GetAdditionalHarvestYield` → `PlantCollected`）；`Notify_PlantHarvested` 唯一调用点与签名 `(Pawn, Thing)`；`JobDefOf.Harvest`/`HarvestDesignated` 字段存在；`PlantHarvestYield`/`DrugHarvestYield`/`PlantWorkSpeed`/`WorkSpeedGlobal` 的 Core XML `maxValue`、`statFactors`、`skillNeedFactors`；`TraitSet.HasTrait` 检查 `get_Suppressed`；`ThingMaker.MakeThing(ThingDef, ThingDef)`、`Thing.stackCount`（public 字段）、`GenPlace.TryPlaceThing` 签名与 `ThingPlaceMode.Near=1`、`ForbidUtility.SetForbidden(Thing, bool, bool)`、`MoteMaker.ThrowText(Vector3, Map, string, Color, float)`、`TaggedString.Resolve()` 均已核对存在。
- [x] C# 离线编译通过：NuGet `Microsoft.NETCore.App.Ref 10.0.0` 的 `ref\net10.0`（167 个引用程序集）+ RimWorld 根目录 `Assembly-CSharp.dll`/`UnityStubs.dll`/`Waylith.dll`/`Waylith.UnityCompat.dll` + workshop `2009463077/1.7/Assemblies/0Harmony.dll`，使用 SDK `6.0.424` `csc.dll`（`/nostdlib+ /target:library /optimize+ /langversion:10.0 /nullable:disable`，`.rsp` 响应文件编译全部 16 个 `Source/*.cs`），退出码 `0`，仅 `CS1701`（`0Harmony` 的 `System.Runtime` 8.0→10.0）警告；输出部署到 `1.7/Assemblies/MilesTraits.dll`（29184 字节）。
- [x] 新 DLL 元数据核验：包含 `MilesTraits.BountifulHandExtension`（基类 `DefModExtension`）、`MilesTraits.Patch_BountifulHand`（带 `HarmonyPatch(typeof(QuestManager), "Notify_PlantHarvested")` 特性）、`MilesTraits.StatPart_BathInBlood`、`MilesTraits.Patch_OrchidHeartJieyu` 等既有类型，类型完整未丢失。
- [x] XML 语法与 Def 引用核对：全工作区 XML 解析 0 错误；`Miles_S_BountifulHand` 唯一，`commonality=0.05`，`degreeDatas/li/statOffsets` 三个 StatDef 均存在于 Core XML 且元素名匹配，`modExtensions` 类名与程序集类型一致；英文 DefInjected 两个新键存在且原有 `ShadowlessLamp` 键原样保留；中英 Keyed 键名一致、`{0}` 占位匹配；兰心蕙性本地 `0.13`/`0.26` 未变。
- [x] 文档同步：`docs/TraitTiers.md`、`docs/TraitStatistics.md`（总数更新为 25）与本文档已同步更新「丰饶之手」；临时编译与调研目录已清理。

### 待游戏内实测（按玩家要求本次未运行游戏，保持未勾选）

- [ ] 将工作区同步到游戏 Mod 目录并在 RimWorld 1.7 中启用，检查开发者控制台与 `Player.log` 无报错/警告（尤其无 Harmony patch 失败、XML Def 反序列化错误、DefInjected 报错）：
  - 角色编辑器可搜索到橙色「丰饶之手」（英文 `bountiful hand`），描述下方有金色「【丰饶】」说明块，原生属性修正列表显示「植物收获效率 +35%」「种植速度 +27%」「全局工作速度 +10%」；
  - 种植 8 级、满操作视觉、全亮处角色（无其他修正时）：植物收获效率 `135%`、种植速度约 `139.7%`（`1.27 × 1.1`）、全局工作速度 `110%`；种植 20 级时收获效率封顶 `150%`；
  - 种植水稻/玉米/土豆，观察收获速度、产量约为原来的 1.35 倍（随机取整）；烟叶/精神叶等药物作物产量同步提升，砍树木材产量亦受 `PlantHarvestYield` 提升；
  - 开发者模式触发「收获」工作（含标记野生植物收获 `HarvestDesignated`）：多次收获可观察到偶发额外掉落 `1` 个同款作物（`stackCount=1`）并跳出金色 `丰饶 +1` 飘字；英文语言下显示 `Bounty +1`；
  - 收获失败（低种植技能或开发者强制）、枯病/零产量植株时确认【丰饶】不触发；
  - `CutPlant` 砍倒树木时确认【丰饶】**会**触发（13% 概率额外掉 1 份 `WoodLog` 并显示「丰饶 +1」）；割草等无产出作业确认【丰饶】不触发；
  - 用特性压制手段（如相关 DLC/工具）压制「丰饶之手」后，确认三项属性修正与【丰饶】额外产出同时失效；
  - 确认「收获作物」任务计数与角色收获统计不会因额外 1 个物品而重复增加。
