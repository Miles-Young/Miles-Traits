# 特性设计：连珠（Miles_A_ChainShot）

## 1. 基本信息
- defName：`Miles_A_ChainShot`
- 档位：史诗（A）
- commonality：0.2
- 颜色：`#B388FF`（史诗紫）
- 目标版本：RimWorld 1.7

## 2. 定位与效果
- 定位：远程射手特性，强调极快的连射节奏（纯战斗/数值 + 小型被动）。
- 常驻（XML `statOffsets`，同原版冷枪手 `CarefulShooter` 的属性与写法）：
  - `ShootingAccuracyPawn +6`（射击精度 +6）

### 被动【连珠】
- 触发：**每次开火动作判定 1 次**（连发武器按一次开火动作判定，不按每发子弹判定）。
- 概率：13%（`modExtensions` → `MilesTraits.ChainShotExtension.chance`，可调）。
- 效果：无视瞄准/预热时间，**立即再次开火**（走原版 `Verb.WarmupComplete()` 正常射击结算；不是凭空额外结算一发）。
- 连锁：**可连续触发**（额外开火动作结束后再次按 13% 判定）；代码内置硬上限（MaxChain=20）防止极端递归。
- 视觉反馈：每次触发时对持枪小人弹出漂浮字「连珠！」（`Miles_ChainShot_Triggered`），颜色为史诗档紫色 `#B388FF`（与奇迹医师/丰饶之手的漂浮字模式一致）；连锁触发时每次都会弹字。
- 范围：仅持枪小人的远程武器 verb 生效（`EquipmentSource != null`、非近战、`verbProps.Ranged`）；不含炮塔/动物/非远程投射 verb。
- 安全：目标失效/不可命中/动作者死亡或未生成/verb 不可用时不触发；异常捕获后仅记录日志，不移除特性。

## 3. 实现
- XML：`1.7/Defs/TraitDefs/Miles_TraitDefs_A.xml`（`statOffsets` + `modExtensions`）。
- C#：`Source/Harmony_ChainShot.cs`
  - `ChainShotExtension : DefModExtension`（`chance`）。
  - `MilesDefCache`（`Source/MilesUtility.cs`）：延迟解析 `TraitDef`（DefDatabase，非静态构造期），并缓存所有带 `ChainShotExtension` 的 `TraitDef` 列表。
  - `Patch_ChainShot`：Postfix `Verse.Verb.TryCastNextBurstShot()`；当 `state == VerbState.Idle`（一次开火动作结束）时判定；`[ThreadStatic] chainDepth` 防重入溢出。
- 语言：`Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_A.xml`、Keyed `Languages/ChineseSimplified/Keyed/Miles_ChainShot.xml` 与 `Languages/English/Keyed/Miles_ChainShot.xml`。

## 4. 兼容/风险
- Harmony 补丁目标基于本机 RimWorld 1.7 `Assembly-CSharp.dll` 符号确认（`TryCastNextBurstShot` / `WarmupComplete` / `state` / `VerbState.Idle` 存在）；未做游戏内实测。
- 可连锁是玩家确认的强度选择；概率递减（13%、1.69%…）。
- 与连发/弹药/特殊武器模组的交互取决于其 verb 是否走原版 `TryCastNextBurstShot -> Idle` 路径；不满足则不触发（保守失败）。
