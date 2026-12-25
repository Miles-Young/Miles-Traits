# 特性设计文档：裹身主义（Covering Doctrine）

> 状态：**设计稿 v2（未实现，待玩家批准）**  
> 已核对：本机 RimWorld **1.7.5041 rev1065** Core Defs 与 `Assembly-CSharp.dll`；参考模组 `D:\SteamLibrary\steamapps\workshop\content\294100\3660313939`（青的更多特性2）  
> Def 前缀：`Miles_`

## 1. 概述

- **特性名称（中文）**：裹身主义
- **特性名称（英文）**：covering doctrine（按原版特性 label 小写风格，对应 `nudist`）
- **定位**：原版特性 **裸体主义（Nudist）** 的对位/反向特性（情绪向）。
- **核心体验**：该小人重视衣着遮蔽，穿戴得体时更安心，裸露时会比普通小人更不适。
- **范围**：仅影响心情（Thought/Mood），不改变穿衣规则、装备槽位、强制穿戴逻辑，不添加隐藏效果。

## 2. 玩家可见行为（已确认）

| 情境 | 条件（与原版 Nudist 完全相同的裸体判定） | 心情效果 | 说明 |
|---|---|---:|---|
| 衣着得体 | 判定为**非裸露** | **+5** | 与裸体主义“穿衣 -3”形成反向对位 |
| 暴露不安 | 判定为**裸露** | **-8** | **叠加**原版 `Naked`（-6）心情，裸露时合计 -14 |

- **commonality**：**0.7**（已确认，与原版 `Nudist` 相同）。
- **互斥**：与 `Nudist` 严格双向互斥（见第 4 节）。
- 不包含：战斗/工作/社交属性加成、强制着装 AI、与意识形态戒律的联动（除非后续另行批准）。

## 3. 命名与模组骨架（参考 `3660313939` 的约定）

| 项目 | 参考模组写法 | 本项目拟定 |
|---|---|---|
| `packageId` | `Qing.More.Traits2`（PascalCase、点分） | `Miles.Traits` |
| 模组名 | `青的更多特性2【Qing's.More.Traits 2】` | `Miles' Traits` |
| Def 前缀 | `QING_` | `Miles_` |
| `LoadFolders.xml` | `<v1.7><li>/</li><li>1.7</li></v1.7>` | 同结构，仅声明 `v1.7` |
| `About.xml` | `supportedVersions` 含 1.7；带 Harmony 依赖 | 仅 `1.7`；**不需要 Harmony**（无 C#） |
| 版本目录 | `1.7/Defs/...`、`1.7/Patches/...`、`1.7/Assemblies/` | `1.7/Defs/...`、`1.7/Patches/...`（无需 Assemblies） |
| 文本约定 | 中文写在 Def XML 内；英文走 `Languages/English/DefInjected/` | 相同（中文 Def 内，英文 DefInjected） |

> 注：以上元数据（尤其 `packageId` 与模组名）发布后不应随意变更，需你确认。

## 4. 实现方案（v2 精化：**纯 XML，零 C#**）

### 4.1 关键发现：可直接复用原版 `ThoughtWorker_NudistNude`
反编译核对本机 1.7 `Assembly-CSharp.dll` 中 `RimWorld.ThoughtWorker_NudistNude.CurrentStateInternal`：
- 遍历 `pawn.apparel.WornApparel`；
- 若存在 `def.apparel.countsAsClothingForNudity == true`，或覆盖了 `Torso`/`Legs` 的衣物 → 返回 inactive；
- 否则返回 active（即“按裸体主义口径判定为裸露”）。

原版正是用同一个 worker 配合 `<invert>true</invert>` 实现 `HappyNude`（+20，裸体）与 `ClothedNudist`（-3，穿衣）。因此本特性**完全可以用 XML 复用该 worker**，无需任何自定义 C#：
- `Miles_CoveringDoctrine_Naked`：`workerClass=ThoughtWorker_NudistNude`，`requiredTraits=Miles_CoveringDoctrine`，`baseMoodEffect=-8`（裸露时激活）。
- `Miles_CoveringDoctrine_Clothed`：同上 + `<invert>true</invert>`，`baseMoodEffect=+5`（非裸露时激活）。

这比 v1 提案的“自写 2 个 C# ThoughtWorker”更符合 AGENTS.md 最小侵入顺序（第 3.1/3.2 条：原生字段与已有 Def/worker 语义匹配时优先），且保证判定与原版 Nudist **逐字节一致**，无编译依赖、无 DLL 维护负担。

### 4.2 互斥：需要一条原版 Def 的 XML Patch
核对 1.7 `PawnGenerator.<GenerateTraitsFor>b__1`：生成特性时只检查**候选特性自身**的 `conflictingTraits` 是否包含已有个体的特性；`Nudist` 自身没有 `conflictingTraits`。若只在本特性上写 `<conflictingTraits><li>Nudist</li></conflictingTraits>`，当 `Nudist` 后于本特性被抽中时仍可能同时存在。

因此建议：
1. 本特性 XML 内写 `<conflictingTraits><li>Nudist</li></conflictingTraits>`；
2. `1.7/Patches/` 中用 `PatchOperationConditional` + `PatchOperationAdd` 把 `Miles_CoveringDoctrine` 追加到原版 `Nudist` 的 `conflictingTraits`（若节点不存在则创建）——双向互斥，且不修改原版源文件。

> 这是相对 v1 提案的**实质性方案变更**（取消 C# 程序集、新增 1 条针对原版 Def 的补丁），按 AGENTS.md 需你明确批准。

### 4.3 与其他系统的关系
- 原版 `Naked`（`ThoughtWorker_PsychologicallyNude`，-6）不会被本特性屏蔽，故裸露时合计 -14；这符合“额外 -8（叠加原版）”的已确认设计。
- Ideology 启用时，原版 `Naked` 会受意识形态戒律影响；本特性沿用 `ThoughtWorker_NudistNude`（物理遮蔽判定，与原版 Nudist 特性一致），不与戒律联动。
- 无 Harmony、无 C#、无新程序集、无 `Source/`、`Assemblies/`。

## 5. 文案终稿（供审定，中/英）

**TraitDef `Miles_CoveringDoctrine`**
- 中文 label：`裹身主义`
- 中文 description：
  > `{PAWN_nameDef}认为衣物与遮蔽是体面和秩序的象征，赤身露体会让{PAWN_pronoun}坐立难安。{PAWN_pronoun}并不排斥穿衣，反而会在衣衫妥帖时感到踏实自在。`
  > `\n\n<color=#00FF00> - 穿戴遮蔽衣物时心情 +5`
  > ` - 裸露时额外心情 -8（与原版裸露心情叠加）</color>`
- 英文 label：`covering doctrine`
- 英文 description（DefInjected）：
  > `{PAWN_nameDef} regards cloth and covering as marks of decency and order; going uncovered leaves {PAWN_pronoun} deeply ill at ease. {PAWN_pronoun} takes comfort in a proper outfit rather than freedom from it.`
  > `\n\n&lt;color=#00FF00&gt; - +5 mood when clothed\n - -8 additional mood when naked (stacks with the vanilla naked thought)&lt;/color&gt;`

**ThoughtDef `Miles_CoveringDoctrine_Clothed`**（+5）
- 中文：`衣着得体` / `我穿戴整齐，感到安心而体面。`
- 英文：`decently covered` / `I'm properly covered. It feels decent and reassuring.`

**ThoughtDef `Miles_CoveringDoctrine_Naked`**（-8）
- 中文：`暴露不安` / `就这样露着身体让我浑身不自在，简直无地自容。`
- 英文：`exposed and uneasy` / `Being uncovered like this makes me unbearably self-conscious.`

> 绿色机制说明行参考了 `3660313939` 的写法；如希望完全按原版纯叙述风格（不带绿色条目），请指出，我会去掉。

## 6. 计划文件清单（批准后新建）

```
About/About.xml
LoadFolders.xml
1.7/Defs/TraitDefs/Miles_TraitDefs_CoveringDoctrine.xml
1.7/Defs/ThoughtDefs/Miles_Thoughts_CoveringDoctrine.xml
1.7/Patches/Miles_Patch_NudistConflict.xml
Languages/English/DefInjected/TraitDefs/Miles_CoveringDoctrine.xml
Languages/English/DefInjected/ThoughtDefs/Miles_CoveringDoctrine.xml
```
（中文文本按参考模组惯例直接写在 Def XML 中。）

## 7. 兼容性 / 风险

- **兼容性**：零 C#、无 Harmony、无编译依赖；仅新增 2 个 Def + 1 个条件补丁，冲突面很小。
- **补丁风险**：若其他模组也修改 `Nudist/conflictingTraits`，`PatchOperationConditional` 会走“已存在则追加”分支；加载顺序靠后较稳妥（可在 `About.xml` 加 `loadAfter` 声明核心 DLC，但无需强制依赖）。
- **版本风险**：已对照本机 1.7.5041 核对 API/Def 结构；`supportedVersions` 仅写 `1.7`。
- **平衡**：+5 / 额外 -8（合计裸露 -14）由玩家指定；commonality 0.7 与原版 Nudist 一致。

## 8. 验证计划（批准后执行，如实汇报）

1. XML 语法、Def 引用与 Patch 条件检查。
2. 游戏内以 1.7 启用模组启动，检查加载无红错与 `Player.log` 无相关报错。
3. 开发模式/实际生成验证：
   - 穿戴覆盖躯干或腿部的衣物 → 出现 `衣着得体` +5；仅戴头饰等不计入裸体判定的物品 → 仍按原版判定（裸露/非裸露）触发对应心情。
   - 裸露 → 出现 `暴露不安` -8，并叠加原版 `Naked` -6（合计 -14）。
   - 与 `Nudist` 互斥（随机生成及手动添加均不共存）。
4. 检查 `Player.log`（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`）。

## 9. 待批准项（实现前需明确）

1. **方案 v2 变更**：纯 XML（复用 `ThoughtWorker_NudistNude`）+ 1 条 `Nudist/conflictingTraits` 条件补丁，取代 v1 的 C# ThoughtWorker 方案 → 是否批准？
2. **元数据**：`packageId=Miles.Traits`、模组名 `Miles' Traits`、仅 `supportedVersions=1.7` → 是否确认？
3. **文案**：第 5 节中英文终稿（含绿色机制行）→ 是否确认或需调整？
4. 确认后回复 **“批准，按 v2 设计实现”**；在此之前不会创建任何模组文件。
