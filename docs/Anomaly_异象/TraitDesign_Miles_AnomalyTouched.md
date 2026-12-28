# 被异象触碰的同伴（Miles_AnomalyTouched / Miles_AnomalyTouchedStranger）设计说明

## 目标与玩家可见行为
- 让异象 DLC 的**怪奇盟友（Creepjoiner）**在「怪奇盟友加入」事件中出现时，有概率带来本模组的**异象档特性**：迷雾之主 `Miles_Anomaly_MistLord` + 厄兆胃口 `Miles_Anomaly_HarbingerAppetite`。
- 表现：信件里会出现「一个被异象触碰的陌生人正接近你的殖民地」；该同伴加入后同时拥有「迷雾之主」与「厄兆胃口」两个特性（迷雾之主自带「唤起迷雾」主动技能）。
- 出现概率：形态池共 9 个（8 个原版 + 本模组新增 1 个），权重相同 → 约 **1/9** 的怪奇盟友是「被异象触碰的陌生人」；该形态下必定带我们的两个异象特性。
- 整个特性需异象 DLC（`MayRequire="Ludeon.RimWorld.Anomaly"`），无异象时既不出现该形态，也不出现该收益。

## 实现方式（纯 XML，无 C#）
新增 `1.7/Defs/CreepJoinerDefs/Miles_CreepJoinerDefs.xml`，两个 Def：

1. **收益** `CreepJoinerBenefitDef` `Miles_AnomalyTouched`
   - `<traits>` 里直接写特性 defName（`BackstoryTrait.LoadDataFromXmlCustom` 以**元素名**作为交叉引用目标，可选子文本为 degree）。
   - `<canOccurRandomly>false</canOccurRandomly>`：该收益**只在本模组形态明确要求它时**才会被抽中，不会混进其他形态。
2. **形态** `CreepJoinerFormKindDef` `Miles_AnomalyTouchedStranger`
   - `ParentName="LeatheryStranger"` 继承原版「粗糙的陌生人」的外观与随身物品（选它是因为它的 `requires` 为空，避免 XML 继承时列表合并/覆盖的歧义）。
   - `<requires><li>Miles_AnomalyTouched</li></requires>`：形态的 requires 是**硬过滤**，因此该形态的收益必定是我们的收益。
   - 自带 `letterLabel` / `letterPrompt` 文案。

## 机制依据（RimWorld 1.7.5041 实测）
- 怪奇盟友的小人由 `CreepJoinerUtility.GenerateAndSpawn(form, benefit, downside, aggressive, rejection, map)` 生成；其特性来自**被抽中的收益/代价的 `traits` 列表**（`ApplyExtraTraits` → `TraitSet.GainTrait`）。
- `CreepJoinerUtility.GenerateAndSpawn(map, combatPoints)` 的顺序（IL 实测）：先按 `combatPoints` 抽**形态**，再把形态的 `Requires` 汇入白名单、`Excludes` 汇入黑名单，随后用同一对白/黑名单依次抽取**收益 → 代价 → 攻击方式 → 拒绝理由**。
- `CreepJoinerUtility.GetRandom(defs, combatPoints, whitelist, blacklist)`：
  - 白名单非空 → 走 LINQ 过滤，候选只从白名单里取（硬过滤），此路径**不检查** `canOccurRandomly`；
  - 白名单为空 → 走普通循环，要求 `canOccurRandomly=true` 且不在黑名单里；
  - 选中的 def 的 `Requires` 会追加进白名单、`Excludes` 追加进黑名单；
  - 若某池被黑名单清空，函数会 `Log.Error` 并回退到原始池（原版的 `DarkScholar`/`Blindhealer`/`DealMaker` 等 5 个形态的 `requires` 同样只含收益，走的也是这条路径）。
- 原版 8 个形态、10 个收益、9 个代价；形态权重均为 1。

**为什么这样配**：把 `<canOccurRandomly>false</canOccurRandomly>` 加在收益上、`<requires>` 只写我们的收益，两种语义下都成立 —— 白名单非空时它被硬过滤命中；白名单为空时它因 `canOccurRandomly=false` 而不会被随机抽到。因此**只有本模组的形态会带我们的特性**，其他形态的怪奇盟友不受影响。

## 兼容性与风险
- **硬依赖异象 DLC**：两个 Def 都带 `MayRequire="Ludeon.RimWorld.Anomaly"`。因为 `Miles_Anomaly_MistLord` 本身也是异象限定的，收益与形态必须同步限定，否则会出现「引用不存在的 TraitDef」红错（`DirectXmlCrossRefLoader` 的 "Faulty MayRequire at def"）。
- 继承原版形态意味着外观与原版「粗糙的陌生人」相同；若原版改动该形态的字段，本模组会自动跟随（继承），但若原版删除该形态则我们的形态会失效。
- 我们的收益没有 `excludes`，因此与任何代价组合都合法（原版 `Joybringer` 排除 `Disturbing` 那种互斥不影响我们）。
- 加入的怪奇盟友是 `CreepJoiner` 种族，特性与能力照常生效（`TraitSet.GainTrait` 会授予 `Miles_SummonMist` 主动技能）。
- 无 C# 改动，DLL 无需重编。

## 验证计划（需实际执行）
- XML 解析通过；Def 名不与原版冲突（`Miles_` 前缀）。
- RimWorld 1.7（启用异象 DLC）启动后 `Logs\Player.log` 无红错，尤其确认没有 `Could not load reference to ... Miles_AnomalyTouched` 或 `Faulty MayRequire`。
- 游戏内：触发「怪奇盟友加入」事件 → 观察是否出现「一个被异象触碰的陌生人正接近你的殖民地」的来信；同意加入后检查该殖民者是否同时拥有「迷雾之主」与「厄兆胃口」（并能使用「唤起迷雾」）。
- 多次触发事件，确认约有 1/9 的概率出现该形态，且其他形态的怪奇盟友**没有**我们的特性。
- 关闭异象 DLC 的存档：模组正常加载，既不出现该形态，也不出现该收益，日志无错。
