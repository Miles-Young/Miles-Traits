# 被异象触碰的怪奇盟友（Miles_MistTouchedScholar / Miles_HarbingTouchedStranger）设计说明

## 目标与玩家可见行为
- 让异象 DLC 的**怪奇盟友（Creepjoiner）**在「怪奇盟友加入」事件中出现时，**各自携带本模组的一个异象档特性**（两个变体，互斥，不叠加）：
  - **异象学者** `Miles_MistTouchedScholar` → 携带「迷雾之主」`Miles_Anomaly_MistLord`（移动 +0.5、社交影响力 -25%、免疫灰帷与死灵尘、带「唤起迷雾」主动技能）。
  - **饥渴的陌生人** `Miles_HarbingTouchedStranger` → 携带「厄兆胃口」`Miles_Anomaly_HarbingerAppetite`（进食速度 -50%、免疫食尸/人肉类负面心情、吃尸体获得「厄兆饱足」）。
- 表现：来信分别是「一个被异象触碰的学者正接近你的殖民地」/「一个饥渴的陌生人正接近你的殖民地」；两个变体外观不同（学者沿用原版「黑暗学者」的头部与长袍，陌生人沿用原版「粗糙的陌生人」的皮革体型与随身物品）。
- 出现概率：形态池共 10 个（8 个原版 + 本模组新增 2 个），权重相同 → 各约 **1/10**。
- 需异象 DLC（`MayRequire="Ludeon.RimWorld.Anomaly"`），无异象时两个形态都不出现。

## 实现方式（纯 XML，无 C#）
新增 `1.7/Defs/CreepJoinerDefs/Miles_CreepJoinerDefs.xml`，两个 `CreepJoinerFormKindDef`：

1. 继承 `ParentName="BaseCreepJoinerKind"`
   - **Verse 的 XML 继承只接受「抽象父节点」**（带 `Name=` 且 `Abstract="True"` 的 def）；原版 8 个具体形态全部继承自这个抽象根。继承具体 def（如 `LeatheryStranger`）会报 `Could not find parent node named ...` 并让整个 def 加载失败（已踩过一次，见下方「踩坑记录」）。
   - 想要原版形态的外观/物品，只能把那些字段直接抄进我们的 def。
2. 用 `<forcedTraits>` 直接指定特性
   - `PawnKindDef.forcedTraits` 在生成小人时由 `PawnGenerator` 直接授予（**原版「黑暗学者」形态就用它给 `Psychopath`**），元素名即特性 defName。
   - 相比「收益 + 白名单」方案（`CreepJoinerBenefitDef.traits` + 形态 `requires`），`forcedTraits` 是**确定性的**：不依赖怪奇盟友生成时的白名单/黑名单抽取语义，也就不受「代价池被抽空 → 回退」那条路径影响。
3. 两者都带 `MayRequire="Ludeon.RimWorld.Anomaly"`：迷雾之主本身是异象限定的，形态必须同步限定，否则会出现「引用不存在的 TraitDef」红错（`DirectXmlCrossRefLoader` 的 `Faulty MayRequire`）。

## 机制依据（RimWorld 1.7.5041 实测）
- 怪奇盟友的小人由 `CreepJoinerUtility.GenerateAndSpawn(form, benefit, downside, aggressive, rejection, map)` 生成，形态来自 `CreepJoinerFormKindDef`（继承 `PawnKindDef`）。
- 形态抽取：`GenerateAndSpawn(map, combatPoints)` 先按 `combatPoints` 从形态池里抽一个，再把该形态的 `Requires` 汇入白名单、`Excludes` 汇入黑名单，随后用同一对白/黑名单依次抽取收益 → 代价 → 攻击方式 → 拒绝理由。**我们的形态不设 `requires`/`excludes`**，因此不会影响其它池的抽取。
- `PawnGenerator` 生成小人时应用 `PawnKindDef.forcedTraits`；特性进入 `TraitSet`，于是 `TraitDegreeData.abilities` 照常授予 → 迷雾之主会带上「唤起迷雾」技能。
- 原版 8 个形态、10 个收益、9 个代价；形态权重均为 1。

## 兼容性与风险
- **硬依赖异象 DLC**：两个形态都带 `MayRequire="Ludeon.RimWorld.Anomaly"`；「迷雾之主」本身也是异象限定的，「厄兆胃口」则始终可用。
- 我们的形态不写 `requires`/`excludes`，因此**不会**挤占原版收益/代价的抽取结果，也不会让任何池被抽空。
- 外观字段是从原版形态复制的资源路径引用（贴图/头型/衣物），原版若改名这些资源需要同步；这是与原版耦合的唯一一点。
- 无 C# 改动，DLL 无需重编。

## 踩坑记录（供后续参考）
- **第一次尝试失败**：形态写成 `ParentName="LeatheryStranger"`（继承具体 def）→ 游戏日志报 `ERROR XML error: Could not find parent node named "LeatheryStranger" for node "CreepJoinerFormKindDef"`，该形态整个没加载（连带 `Some PawnKindDef(s) have an unresolved race reference and were skipped`）。表现是「事件触发了很多次，但我们的变体一次都没出现」——不是概率问题，而是 def 根本没加载。
- **第二次尝试改为收益机制**（`CreepJoinerBenefitDef` + 形态 `requires`）：虽然原版有 5/8 个形态是同样的「白名单只含收益」写法（走游戏自带的 `blacklist removed all possible whitelist` 回退），但语义依赖较隐晦的抽取逻辑，改为 `forcedTraits` 更稳。

## 验证计划（需实际执行）
- XML 解析通过；Def 名不与原版冲突（`Miles_` 前缀）。
- RimWorld 1.7（启用异象 DLC）启动后 `Logs\Player.log` 无红错，尤其确认**没有** `Could not find parent node`、没有 `unresolved race reference and were skipped: Miles_...`、没有 `Faulty MayRequire`。
- 游戏内：触发「怪奇盟友加入」→ 观察是否出现「异象学者」或「饥渴的陌生人」的来信；同意加入后检查该殖民者是否**只**拥有对应的那一个特性（学者 = 迷雾之主 + 唤起迷雾技能；陌生人 = 厄兆胃口）。
- 多次触发事件，确认约 1/10 概率出现这两个变体，且其他形态的怪奇盟友**没有**我们的特性。
- 关闭异象 DLC 的存档：模组正常加载，两个形态都不出现，日志无错。
