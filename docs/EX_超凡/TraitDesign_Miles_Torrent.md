# 特性设计：倾泻（Miles_EX_Torrent）

## 1. 基本信息
- defName：`Miles_EX_Torrent`
- 档位：超凡（EX）
- commonality：0.01
- 颜色：`#FFD700`（超凡金）
- 目标版本：RimWorld 1.7

## 2. 定位与效果
- 定位：超凡远程射手特性，参考「连珠」的连射机制，以射击精度为代价换取极高的连射爆发（纯战斗/数值 + 被动）。
- 常驻（XML `statOffsets`）：
  - `ShootingAccuracyPawn -6`（射击精度 -6）

### 被动【倾泻】
- 触发：**每次开火动作判定 1 次**（连发武器按一次开火动作判定，不按每发子弹判定）。
- 概率：36%（`modExtensions` → `MilesTraits.ChainShotExtension.chance`，可调）。
- 效果：无视瞄准/预热时间，**立即再次开火**（走原版 `Verb.WarmupComplete()` 正常射击结算；不是凭空额外结算一发）。
- 连锁：**可连续触发**（额外开火动作结束后再次按 36% 判定）；代码内置硬上限（MaxChain=20）防止极端递归。
- 视觉反馈：每次触发时对持枪小人弹出漂浮字「倾泻！」（`Miles_Torrent_Triggered`），颜色为超凡档金色 `#FFD700`；连锁触发时每次都会弹字。
- 范围：仅持枪小人的远程武器 verb 生效（`EquipmentSource != null`、非近战、`verbProps.Ranged`）；不含炮塔/动物/非远程投射 verb。
- 安全：目标失效/不可命中/动作者死亡或未生成/verb 不可用时不触发；异常捕获后仅记录日志，不移除特性。

## 3. 实现
- XML：`1.7/Defs/TraitDefs/Miles_TraitDefs_EX.xml`（`statOffsets` + `modExtensions`）。
- C#：`Source/Harmony_ChainShot.cs`
  - 复用 `ChainShotExtension : DefModExtension`（`chance` + 可选 `messageKey`/`moteR`/`moteG`/`moteB`，默认值保持连珠原行为）。
  - `MilesDefCache`（`Source/MilesUtility.cs`）：延迟解析 `TraitDef`，并缓存所有带 `ChainShotExtension` 的 `TraitDef` 列表（DefDatabase，首次使用时构建）。
  - `Patch_ChainShot`：Postfix `Verse.Verb.TryCastNextBurstShot()`；当 `state == VerbState.Idle`（一次开火动作结束）时，对持有带扩展特性的 pawn 判定；`[ThreadStatic] chainDepth` 防重入溢出。
- 语言：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_EX.xml`、Keyed `Languages/ChineseSimplified/Keyed/Miles_ChainShot.xml` 与 `Languages/English/Keyed/Miles_ChainShot.xml`。

## 4. 兼容/风险
- Harmony 补丁目标沿用连珠已确认的 RimWorld 1.7 `TryCastNextBurstShot` / `WarmupComplete` / `state` / `VerbState.Idle`；本次新增为数据驱动扩展，未做游戏内实测。
- 可连锁是玩家确认的强度选择；36% 概率下连锁期望高于连珠（13%），且射击精度为负值，属玩家指定的高风险高爆发取向。
- 与连发/弹药/特殊武器模组的交互取决于其 verb 是否走原版 `TryCastNextBurstShot -> Idle` 路径；不满足则不触发（保守失败）。
