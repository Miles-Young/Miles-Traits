# 特性设计文档：Miles_S_OrchidHeart（兰心蕙性）

## 0. 目标版本与定位

- **目标版本**：RimWorld 1.7。
- **档位**：传奇（S），基准权重 `commonality = 0.05`（沿用 S 档基准权重，参与随机抽取）。
- **意象**：「兰心蕙性」——兰花般纯洁高雅的心、蕙草般温柔灵秀的品性，形容人心地纯净、性情温雅聪慧，待人得体、做事灵巧。
- **英文名**：由玩家选定为 `orchid heart`（`defName` 后缀 `OrchidHeart`）。
- **档位颜色**：传奇（S）专属标签色 **橙色 `#FFA030`**（写在 `label` 的 `<color>` 标签中）。

## 1. Def 信息

- `defName`：`Miles_S_OrchidHeart`
- `label`：`<color=#FFA030>兰心蕙性</color>`（EN：`<color=#FFA030>orchid heart</color>`，XML 中以 `&lt;` / `&gt;` 转义）
- `commonality`：`0.05`
- 文件：`1.7/Defs/TraitDefs/Miles_TraitDefs_S.xml`（追加进 S 档合并文件）
- 英文翻译：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_S.xml`
- 被动「解语」相关 Def/代码/翻译文件：
  - `1.7/Defs/HediffDefs/Miles_HediffDefs_Jieyu.xml`（`Miles_Jieyu`）
  - `1.7/Defs/ThoughtDefs/Miles_Thoughts_Jieyu.xml`（`Miles_JieyuMood`）
  - `Languages/English/DefInjected/HediffDefs/Miles_Jieyu.xml`
  - `Languages/English/DefInjected/ThoughtDefs/Miles_Jieyu.xml`
  - `Source/Harmony_OrchidHeartJieyu.cs`（编译进 `1.7/Assemblies/MilesTraits.dll`）

## 2. 玩家可见效果

- 烹饪速度 `+68%`（`CookSpeed` `statOffsets` `+0.68`）
- 全局工作速度 `+35%`（`WorkSpeedGlobal` `statOffsets` `+0.35`）
- 社交效果 `+35%`（`SocialImpact` `statOffsets` `+0.35`）

### 被动效果：解语（新增，玩家已批准）

- **触发条件**：拥有「兰心蕙性」的小人作为发起者（`Pawn_InteractionsTracker.pawn`）完成**闲聊（`Chitchat`）或深谈（`DeepTalk`）**——即 `Pawn_InteractionsTracker.TryInteractWith(recipient, intDef)` 返回 `true`（互动实际完成，非被冷却/目标检查拦截），且 `intDef` 为 `InteractionDefOf.Chitchat` 或 `InteractionDefOf.DeepTalk`。不含侮辱、挖苦、求爱、招募、动物互动等其他互动类型。
- **概率**：每次符合条件的互动完成时有 **13%**（`chance = 0.13`）概率触发一次判定。
- **效果对象**：互动的对方（`recipient`），而非特性持有者本人。
- **效果内容**：对方获得「解语」`HediffDef`（`defName`：`Miles_Jieyu`），持续 **1 天**（`60000` ticks，通过 `HediffCompProperties_Disappears` 自动消失，`showRemainingTime=true` 显示剩余时间）：
  - **心情 +10**：由关联 `ThoughtDef` `Miles_JieyuMood` 提供（`workerClass = ThoughtWorker_Hediff`，`hediff = Miles_Jieyu`，`baseMoodEffect = 10`；因 1.7 `HediffStage` 无 `moodOffset` 字段）。Hediff 到期消失后该心情随之消失。
  - **精神崩溃阈值 −5%**：`Miles_Jieyu` 的 `stages.statOffsets` 中 `<MentalBreakThreshold>-0.05</MentalBreakThreshold>`。
- **重复触发**：对方已有「解语」时不叠加数值（`initialSeverity/maxSeverity = 1` 且复用已有 Hediff 实例），仅将 `HediffComp_Disappears.ticksToDisappear` 重置回 `durationTicks`（60000，刷新回满 1 天），与项目「厄兆饱足」刷新方式一致。
- **不可治疗/治愈、不计价格、非负面**：`isBad=false`、`tendable=false`、`everCurableByItem=false`、`priceImpact=false`、`scenarioCanAdd=false`。
- **英文名称**：`Understanding`（Hediff/Thought 英文 label 均为 `understanding`）。

无主动能力，无其他未列出的负面效果或隐藏惩罚。

### 描述文案约定

- `<description>`（中）与英文 `description`（英）不写 `statOffsets` 对应的属性绿字数值行（属性加成由 `statOffsets` 原生生效，特性提示中原生属性修正列表照常显示），但保留背景文案并追加特殊效果块（沿用「奇迹治愈」的 `\n\n` + 颜色标签特殊效果块格式）：
  - 中文背景句：`{PAWN_nameDef}有兰花般纯洁高雅的心、蕙草般温柔灵秀的品性，待人处事温润得体，做起活来亦是心思灵巧、从容利落。`
  - 中文追加块：`\n\n<color=#FFD700>【解语】\n每次完成闲聊或深谈，有 13% 概率使对方获得「解语」（持续 1 天）：心情 +10、精神崩溃阈值 -5%</color>`
  - 英文背景句：`{PAWN_nameDef} has a heart as pure and noble as an orchid and a gentle, perceptive nature. {PAWN_pronoun} treats others with warmth and grace, and works with quick wit and effortless poise.`
  - 英文追加块：`\n\n<color=#FFD700>Passive - Understanding:\nEach completed chitchat or deep talk has a 13% chance to grant the other person "Understanding" for 1 day: +10 mood and -5% mental break threshold.</color>`（XML 中 `<`/`>` 转义为 `&lt;`/`&gt;`）
- 此约定仅限 S 档（玩家确认）；S 档特性新增特殊效果时，特效描述文案保留不删。

## 3. 属性口径与联动说明（已核对 1.7 Core StatDef / 原版 TraitDef）

- `CookSpeed`：`statOffsets` 加 `0.68`（与本模组灶台熟手 +0.25、烹饪熟手 +0.25 同一口径；`CookSpeed` 的 `postProcessStatFactors` 包含 `WorkSpeedGlobal`）。
- `WorkSpeedGlobal`：基础值 `1`、`PercentZero`、`minValue 0.3`。原版「工作狂」`Industriousness` 第 2 档（industrious）即为 `statOffsets` `WorkSpeedGlobal 0.35`，本特性完全沿用同一原生写法。
- `SocialImpact`：基础值 `1`、`PercentTwo`（描述文本为影响他人社交互动的倍率），`statOffsets` 加 `0.35` 即基础值变为 1.35（面板显示 135%，与本模组领袖气质 `SocialImpact` +0.10 一致）。
- **烹饪联动**：原版烹饪速度的最终计算会把全局工作速度作为 `postProcessStatFactors` 乘进去，因此拥有本特性的小人做饭时同时吃到 `CookSpeed` 加值与 `WorkSpeedGlobal` 加成，实际做饭速度提升高于单看「烹饪速度 +68%」（两者乘算协同）；其余所有工作则享受 +35% 全局工作速度。

## 4. 实现方式

- **属性加成**：原生 XML `statOffsets`（`CookSpeed`、`WorkSpeedGlobal`、`SocialImpact` 均为 1.7 Core 原生 StatDef），无 PatchOperation。
- **被动「解语」**：原生 XML 无法实现「互动完成后概率给对方挂限时 Hediff」，按项目决策顺序采用 **`DefModExtension` + 窄范围 Harmony Postfix**（第 4/5 档）：
  - `TraitDef.modExtensions`（`Miles_S_OrchidHeart` 根节点下）声明 `MilesTraits.OrchidHeartJieyuExtension`（`hediff = Miles_Jieyu`、`chance = 0.13`、`durationTicks = 60000`），参数数据驱动、不硬编码数值于触发逻辑。
  - `Source/Harmony_OrchidHeartJieyu.cs` 对 `Pawn_InteractionsTracker.TryInteractWith(Pawn recipient, InteractionDef intDef)` 挂 **Postfix**（`recipient`/`intDef` 参数名已核对 1.7 元数据；发起者通过 Harmony `___pawn` 私有字段注入获取 `Pawn_InteractionsTracker.pawn`，直接编入 IL、不使用反射），仅 `__result == true` 时执行；通过 `GetNamedSilentFail` 懒加载特性引用（不在静态构造/字段初始化器查 `DefDatabase`），`HasTrait` 检查发起者持有「兰心蕙性」，限定 `intDef` 为 `InteractionDefOf.Chitchat` / `DeepTalk`，`Rand.Chance(ext.chance)` 判定后复用/创建 `Hediff` 并重置 `HediffComp_Disappears.ticksToDisappear`。
  - 补丁由项目现有 `MilesTraitsMod` 的 `PatchAll` 自动注册，不新增 Mod 入口类。
  - 新建 `1.7/Defs/HediffDefs/Miles_HediffDefs_Jieyu.xml`、`1.7/Defs/ThoughtDefs/Miles_Thoughts_Jieyu.xml`；英文翻译位于 `Languages/English/DefInjected/HediffDefs/Miles_Jieyu.xml`、`.../ThoughtDefs/Miles_Jieyu.xml` 与 `.../TraitDefs/Miles_TraitDefs_S.xml`。
  - 需重编 `MilesTraits.dll` 输出至 `1.7/Assemblies/`（`Assembly-CSharp` 与 `0Harmony` 引用均为 `Private=False`）。
- 标签橙色写在 `<label>`（中）与英文 `label`（英）的 `<color=#FFA030>` 中（沿用 S 档已验证的纯 XML 上色方式；`orchid` 首字母 `o` 由 `FirstLetterBetweenTags` 正常处理为 `O`，不破坏标签）。

## 5. 兼容性与约束

- 无 `conflictingTraits`、无 `MayRequire`（不依赖 DLC）。
- 与本模组其他特性均允许叠加：与烹饪熟手（+25% 烹饪）/灶台熟手（+25% 烹饪）叠加 `CookSpeed` offset，与领袖气质（+10% 社交效果）叠加 `SocialImpact` offset，与无影灯下（医疗向）互不干扰。
- 不做旧存档迁移（新 Def）。

## 6. 验证

- [x] XML 语法解析通过；`<label>` 与 `<description>` 颜色标签配对且正确转义；三个 StatDef（`CookSpeed`、`WorkSpeedGlobal`、`SocialImpact`）均为 1.7 Core 原生 StatDef。
- [ ] RimWorld 1.7 游戏内验证：
  - 角色编辑器可搜索到「兰心蕙性」，标签显示为橙色 `#FFA030`（英文模式显示 `Orchid heart` 且为橙色）；
  - 属性面板烹饪速度、全局工作速度（135% 基础倍率口径）、社交效果（135%）加成生效；
  - 实际烹饪速度提升与全局工作速度乘算联动正常。
