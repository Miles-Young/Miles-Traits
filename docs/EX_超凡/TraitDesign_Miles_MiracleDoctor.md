# 特性设计文档：奇迹医师（Miracle Doctor）

> 状态：**v1（已获玩家批准，已实现；100% 测试通过，正式数值 21%）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 目标与玩家可见行为

增加一个稀有医疗特性「奇迹医师」，让拥有者成为极具天赋的治疗者，并在每次治疗结束时有一次“奇迹般痊愈”的机会：

| 效果 | 实现方式 | 当前拟定数值 | 说明 |
|---|---|---:|---|
| 治疗速度 | 原生 `statOffsets`（加算） | `MedicalTendSpeed` +0.3（面板 +30%） | 仅影响本人执行治疗工作的速度 |
| 治疗质量 | 原生 `statOffsets`（加算） | `MedicalTendQuality` +0.3（面板 +30%） | 仅影响本人治疗的基础质量；实际质量仍受药品/设施/房间等原版因素影响 |
| 奇迹治愈 | 窄 Harmony 补丁 | **每个被治疗伤口独立 21%** | 治疗好一个伤口即独立掷一次骰；成功则**仅治愈刚刚处理的那个伤口**，不影响病人身上其他伤口；不消耗额外药品 |

- **commonality**：**0.01**（玩家指定，极稀有）。
- **名称**：中文 `奇迹医师`；英文 `miracle doctor`（拟定，沿用原版小写特性风格）。
- **病人范围**：只要施治者拥有该特性，给任意病人治疗均适用（含自己、其他殖民者、囚犯、动物）。
- **可治愈范围**：**仅非永久性外伤**（`Hediff_Injury` 且 `!IsPermanent`）；不含疾病、感染、缺失肢体、永久伤疤。
- **触发反馈**：成功治愈时在病人位置弹出本地化浮字（如“奇迹治愈！”），文本放 `Languages/*/Keyed/`，不在 C# 中硬编码。
- **不包含**：手术速度、手术成功率、自然愈合率、免疫力、心情/社交效果、能力或冷却机制；不修改任何已有 Def 或原版特性互斥关系。

## 2. 已确认的设计选择

1. **21% 判定粒度**：玩家明确为“一个伤口一个伤口治疗，治疗好一个伤口就独立投掷一次，只能概率治愈最后治疗的那个伤口”。实现上对每个**本次被处理的伤口**独立掷一次 `Rand.Chance(0.21f)`；若原版 `tendAllAtOnce` 单次处理了多个同类型伤口，则各自独立判定；只治愈刚处理的伤口，不波及病人其他伤口。
2. **可治愈对象**：仅非永久性外伤（`Hediff_Injury` 且 `!IsPermanent`），排除疾病、感染、缺失肢体、永久伤疤。
3. **速度/质量数值**：加算 +0.3 / +0.3（`statOffsets`，基础值 1.0，面板显示 +30%）。
4. **病人范围**：任意病人（含自己、殖民者、囚犯、动物）。
5. **反馈**：显示本地化浮字（Keyed 中英文）。

## 3. 实现方案

### 3.1 XML（数值部分，零 C#）
新增 `1.7/Defs/TraitDefs/Miles_TraitDefs_EX.xml`：

```xml
<TraitDef>
  <defName>Miles_EX_MiracleDoctor</defName>
  <commonality>0.01</commonality>
  <degreeDatas>
    <li>
      <label>奇迹医师</label>
      <description>……（含绿色机制说明行，文案待批准）</description>
      <statOffsets>
        <MedicalTendSpeed>0.3</MedicalTendSpeed>
        <MedicalTendQuality>0.3</MedicalTendQuality>
      </statOffsets>
    </li>
  </degreeDatas>
</TraitDef>
```

- 已核实 RimWorld 1.7 `Stats_Pawns_WorkMedical.xml` 中 `MedicalTendSpeed`、`MedicalTendQuality` 两个 `StatDef` 存在，且为百分比显示（基础值 1.0）；`statOffsets` 放在 `degreeDatas/li` 内，符合 `TraitDegreeData` 结构。
- 加算说明（1.7 `StatWorker.GetValueUnfinalized` IL 核实）：`Trait.statOffsets` 在基础值上加算，随后才应用技能/能力倍率；`Trait.statFactors` 则在倍率之后乘算。两者在本特性的基础值 1.0 下最终结果接近，但加算与其它加算加成按加法叠加，玩家明确要求使用加算。
- 英文翻译放入 `Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_EX.xml`；中文描述直接写在 Def XML，沿用现有惯例。

### 3.2 C# + 窄 Harmony（21% 奇迹治愈部分）

1.7 反汇编核实结论：
- `RimWorld.TendUtility.DoTend(Pawn doctor, Pawn patient, Medicine medicine)` 是治疗完成的统一入口（自疗、医生治疗、马车治疗都经此），原版参数名为 `doctor` / `patient` / `medicine`。
- 该方法内部先调用 `TendUtility.GetOptimalHediffsToTendWithSingleTreatment(patient, usingMedicine, outHediffsToTend, tendableHediffsInTendPriorityOrder)`，再逐个调用 `hediff.Tended(quality, maxQuality, ticks)`；治疗结束后这些 hediff 已不再处于 `TendableNow()`，因此不能事后重算“刚刚治疗了哪些”。

方案：在现有 `Source/MilesTraits.csproj` / `1.7/Assemblies/MilesTraits.dll` 中追加**一条 Harmony 补丁（Prefix + Postfix，仅针对 `TendUtility.DoTend`）**：

- **Prefix**：仅当 `doctor` 拥有 `Miles_EX_MiracleDoctor` 时，调用原版 `GetOptimalHediffsToTendWithSingleTreatment(patient, medicine != null, list, null)` 取得本次将被治疗的 hediff 快照，写入 Harmony `__state`（不使用全局状态）；若施治者没有该特性则立即返回，额外开销仅一次 `HasTrait` 检查。
- **Postfix**：读取 `__state` 中的 hediff 列表，对每个符合范围的非永久性 `Hediff_Injury` 独立调用 `Rand.Chance(0.21f)`；成功则调用 `hediff.Heal(hediff.Severity)`（1.7 中该虚方法会设置 severity、通知 comps 并触发 `Notify_HediffChanged`，与自然愈合路径一致），并弹出本地化浮字。
- Def 引用通过 `DefDatabase<TraitDef>.GetNamedSilentFail` 在安全生命周期惰性解析；所有空值与死亡/离图状态均安全处理；不修改原版返回值，不新增 Harmony 依赖（`brrainz.harmony` 已在 `About/About.xml` 中声明）。

### 3.3 预期变更文件

```text
1.7/Defs/TraitDefs/Miles_TraitDefs_EX.xml             (新)
Languages/English/DefInjected/TraitDefs/Miles_TraitDefs_EX.xml  (新)
Languages/English/Keyed/Miles_MiracleDoctor.xml                 (新，若保留浮字)
Languages/ChineseSimplified/Keyed/Miles_MiracleDoctor.xml       (新，若保留浮字)
Source/Harmony_MiracleDoctor.cs                                 (新)
1.7/Assemblies/MilesTraits.dll                                  (重编)
docs/EX_超凡/TraitDesign_Miles_MiracleDoctor.md                         (本文档)
```

不修改：`About/About.xml`、`LoadFolders.xml`、已有 Def/Patch/翻译、`packageId`、已有 `defName`、`supportedVersions`（保持仅 `1.7`）。

## 4. 兼容性、风险与冲突

- **Harmony 冲突面**：只补丁 `TendUtility.DoTend` 一个方法，Prefix 不阻断原版执行；与其他同样补丁治疗流程的模组一般可共存，但若其他模组在 Prefix 中修改药品/病人状态，快照可能与最终治疗对象略有偏差。
- **Rand 序列**：每次成功进入补丁的合格伤口都会消耗一次 `Rand.Value`，可能轻微改变后续随机数序列（不影响存档兼容性）。
- **存档兼容**：无新增持久状态、无新组件；移除模组不会留下残留数据。
- **平衡风险**：0.01 稀有度下 +30% 治疗速度/质量叠加每伤口 21% 瞬愈属于强力且触发明显（约每 4~5 个被处理伤口就有 1 个直接痊愈）；若未来上调数值或扩大可治愈范围，强度会显著提高。

## 5. 文案草案（待批准）

**TraitDef `Miles_EX_MiracleDoctor`**
- 中文 label：`奇迹医师`
- 中文 description：
  > `{PAWN_nameDef}拥有近乎奇迹般的医术，治疗起来又快又稳，偶尔甚至能让重伤瞬间痊愈。`
  > `\n\n&lt;color=#00FF00&gt; - 治疗速度 +30%\n - 治疗质量 +30%\n - 每个治疗完的伤口有 21% 独立概率直接痊愈（仅非永久外伤）&lt;/color&gt;`
- 英文 label：`miracle doctor`
- 英文 description（DefInjected）：
  > `{PAWN_nameDef} has a nearly miraculous gift for healing, tending wounds with remarkable speed and skill. Sometimes, a treated wound simply closes on its own.`
  > `\n\n&lt;color=#00FF00&gt; - +30% medical tend speed\n - +30% medical tend quality\n - 21% chance for each treated wound to heal instantly (non-permanent injuries only)&lt;/color&gt;`

**浮字（Keyed，若保留）**：中文 `奇迹治愈！` / 英文 `Miracle cure!`

## 6. 验证计划（批准后执行，如实汇报）

1. 针对 RimWorld 1.7 程序集与 1.7 版 `0Harmony.dll` 编译 `Source/*.cs`，确认 0 错误 0 警告，并核对 Postfix/Prefix 参数名与 1.7 原版一致。
2. XML 语法、Def 引用、Keyed 翻译键与补丁条件静态检查。
3. 在 RimWorld 1.7 中启用模组启动，检查玩家日志无本模组红错（1.7 日志位于 `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`）。
4. 游戏内验证（玩家实测或开发者工具）：
   - 奇迹医师治疗时，角色面板中治疗速度/质量为 +30%。
   - 多次治疗后观察到约 21% 的伤口独立直接痊愈与浮字提示，且只影响刚治疗的伤口；永久伤/疾病不被治愈。
   - 永久伤/缺失肢体/疾病不会被瞬间治愈。
   - 普通医师治疗不触发奇迹治愈。
5. 如实列出实际执行的检查项；未执行的不报为通过。

## 7. 批准与实现状态

- [x] 玩家批准本设计文档（v1）作为实现依据，含第 2 节已确认选择、第 3 节 1 条窄 Harmony 补丁（Prefix+Postfix 挂 `TendUtility.DoTend`）与第 5 节文案。
- [x] 已按批准实现。

### 静态验证（已执行，2026-12-27）
1. 用本机 Roslyn 针对 RimWorld 1.7 程序集与 1.7 版 `0Harmony.dll` 编译 `Source/*.cs`，0 错误 0 警告；产物引用 `System.Private.CoreLib 10.0.0.0`、`Assembly-CSharp 1.7.9846.31964`、`0Harmony 3.0.0.0`、`UnityStubs 1.0.0.0`（`Assembly-CSharp` 本身亦引用 UnityStubs）。
2. 元数据核对：补丁 Prefix 参数名与 1.7 `TendUtility.DoTend(doctor, patient, medicine)` 逐字一致；`GetOptimalHediffsToTendWithSingleTreatment`、`HediffUtility.IsPermanent`、`Hediff_Injury.Heal`、`Rand.Chance`、`MoteMaker.ThrowText` 均存在于 1.7 程序集。
3. 仓库全部 28 个 XML 语法解析通过；`MedicalTendSpeed`/`MedicalTendQuality` 为 1.7 Core 已存在 StatDef；Keyed 翻译键 `Miles_MiracleDoctor_CureMote` 在英文与简体中文文件中一致。
4. 按玩家要求将数值从 `statFactors` 1.3 改为 `statOffsets` 0.3（加算），中英文描述中的「+30%」仍与面板显示一致，无需改动文案；C#/Harmony 补丁未变。
4. 按玩家要求改动奇迹治愈概率：5%（`0.05f`）→ 25%（`0.25f`）→ 100%（`1f`，玩家实测确认正常生效）→ 回调至正式数值 **25%（`0.25f`）**；每次均同步更新 C# 常量、中英文描述文案与设计文档；判定粒度（每个被处理伤口独立判定、仅治愈刚处理的伤口）与可治愈范围不变。
5. **游戏内实测**：玩家在 RimWorld 1.7 中确认 100% 测试版正常生效；正式 25% 数值的日志/数值复测未单独执行。
6. 按玩家要求将奇迹治愈概率由 **25%（`0.25f`）下调为 21%（`0.21f`）**：同步更新 `Source/Harmony_MiracleDoctor.cs` 的 `MiracleChance` 常量、中文 Def 描述、英文 DefInjected 描述与本设计文档、`docs/TraitStatistics.md`；判定粒度（每个被处理伤口独立判定、仅治愈刚处理的伤口）与可治愈范围不变；重编 `1.7/Assemblies/MilesTraits.dll`（.NET 10 SDK，目标框架 `net10.0`，与 RimWorld 1.7 / Waylith 运行时一致）。21% 数值未做游戏内实测。
