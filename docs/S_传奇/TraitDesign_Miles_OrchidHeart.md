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

## 2. 玩家可见效果

- 烹饪速度 `+68%`（`CookSpeed` `statOffsets` `+0.68`）
- 全局工作速度 `+35%`（`WorkSpeedGlobal` `statOffsets` `+0.35`）
- 社交效果 `+35%`（`SocialImpact` `statOffsets` `+0.35`）

无负面效果，无主动能力，无 C# 行为。

### 描述文案约定

- `<description>`（中）与英文 `description`（英）统一为**纯背景文案**，不写 `statOffsets` 对应的属性绿字数值行（属性加成由 `statOffsets` 原生生效，特性提示中原生属性修正列表照常显示）：
  - 中文：`{PAWN_nameDef}有兰花般纯洁高雅的心、蕙草般温柔灵秀的品性，待人处事温润得体，做起活来亦是心思灵巧、从容利落。`
  - 英文：`{PAWN_nameDef} has a heart as pure and noble as an orchid and a gentle, perceptive nature. {PAWN_pronoun} treats others with warmth and grace, and works with quick wit and effortless poise.`
- 此约定仅限 S 档（玩家确认）；S 档特性若以后新增主动技能或特殊效果，技能/特效描述文案保留不删。

## 3. 属性口径与联动说明（已核对 1.7 Core StatDef / 原版 TraitDef）

- `CookSpeed`：`statOffsets` 加 `0.68`（与本模组灶台熟手 +0.25、烹饪熟手 +0.25 同一口径；`CookSpeed` 的 `postProcessStatFactors` 包含 `WorkSpeedGlobal`）。
- `WorkSpeedGlobal`：基础值 `1`、`PercentZero`、`minValue 0.3`。原版「工作狂」`Industriousness` 第 2 档（industrious）即为 `statOffsets` `WorkSpeedGlobal 0.35`，本特性完全沿用同一原生写法。
- `SocialImpact`：基础值 `1`、`PercentTwo`（描述文本为影响他人社交互动的倍率），`statOffsets` 加 `0.35` 即基础值变为 1.35（面板显示 135%，与本模组领袖气质 `SocialImpact` +0.10 一致）。
- **烹饪联动**：原版烹饪速度的最终计算会把全局工作速度作为 `postProcessStatFactors` 乘进去，因此拥有本特性的小人做饭时同时吃到 `CookSpeed` 加值与 `WorkSpeedGlobal` 加成，实际做饭速度提升高于单看「烹饪速度 +68%」（两者乘算协同）；其余所有工作则享受 +35% 全局工作速度。

## 4. 实现方式

- **纯 XML** 原生 `statOffsets`（全部三项均为 1.7 Core 原生 StatDef），无 PatchOperation、无 DefModExtension、无 C# / Harmony、无需重编 DLL。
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
