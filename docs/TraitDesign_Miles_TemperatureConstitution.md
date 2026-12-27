# 特性设计文档：耐热体质 / 耐寒体质（Heat Tolerant / Cold Tolerant）

> 状态：**v1（已获玩家批准，已实现；待游戏内实测）**  
> 目标版本：RimWorld **1.7**  
> Def 前缀：`Miles_`

## 1. 目标与玩家可见行为

两个独立的体质特性，分别让玩家的小人更能忍受高温或低温：

| 特性 | 中文 / 英文 label | defName | commonality | 效果 |
|---|---|---|---:|---|
| 耐热体质 | `耐热体质` / `heat tolerant` | `Miles_HeatTolerant` | 2.0 | `ComfyTemperatureMax` +10°C（默认 40°C → 50°C） |
| 耐寒体质 | `耐寒体质` / `cold tolerant` | `Miles_ColdTolerant` | 2.0 | `ComfyTemperatureMin` -10°C（默认 0°C → -10°C） |

- **可共存**：两者不设互斥，同一小人可同时拥有，从而同时扩宽上下限。
- **与原版温度系统的关系（已核实 1.7 代码）**：
  - `GenTemperature.ComfortableTemperatureRange(pawn)` 直接取 `ComfyTemperatureMin` / `ComfyTemperatureMax` 的 `GetStatValue`，所以 `statOffsets` 直接生效，影响冷热心情阈值。
  - `GenTemperature.SafeTemperatureRange(pawn)` 是在舒适区间基础上 `min - 10°C` / `max + 10°C`，因此这两个特性也会**同步把中暑/失温的安全阈值推移 10°C**（例如耐热体质安全上限由 50°C 变为 60°C，耐寒体质安全下限由 -10°C 变为 -20°C）。这是原版联动，不是额外隐藏机制。
- **不包含**：衣物隔热、体温恢复速度、免疫/疾病、心情特质、属性倍率、C# 或 Harmony。

## 2. 实现方案（纯 XML，零 C#）

按 AGENTS.md 决策顺序首选原生 `statOffsets`：

```xml
<TraitDef>
  <defName>Miles_HeatTolerant</defName>
  <commonality>2.0</commonality>
  <degreeDatas>
    <li>
      <label>耐热体质</label>
      <description>……</description>
      <statOffsets>
        <ComfyTemperatureMax>10</ComfyTemperatureMax>
      </statOffsets>
    </li>
  </degreeDatas>
</TraitDef>
```

`Miles_ColdTolerant` 结构相同，`statOffsets` 为 `<ComfyTemperatureMin>-10</ComfyTemperatureMin>`。

- 已核实 1.7 Core `Stats_Pawns_General.xml` 中 `ComfyTemperatureMin`（`defaultBaseValue=0`）与 `ComfyTemperatureMax`（`defaultBaseValue=40`）存在，`toStringStyle=Temperature`，偏移单位为摄氏度（华氏显示由原版 `GenTemperature.CelsiusTo` 自动换算）。
- `statOffsets` 放在 `degreeDatas/li` 内，符合 1.7 `TraitDegreeData` 结构；无 PatchOperation、无 Def 冲突、无 C# 与程序集改动。

### 预期变更文件

```text
1.7/Defs/TraitDefs/Miles_TraitDefs_HeatTolerant.xml             (新)
1.7/Defs/TraitDefs/Miles_TraitDefs_ColdTolerant.xml             (新)
Languages/English/DefInjected/TraitDefs/Miles_HeatTolerant.xml  (新)
Languages/English/DefInjected/TraitDefs/Miles_ColdTolerant.xml  (新)
docs/TraitDesign_Miles_TemperatureConstitution.md               (本文档)
```

不修改：`About/About.xml`、`LoadFolders.xml`、已有 Def/Patch/翻译、`packageId`、`supportedVersions`（保持仅 `1.7`）。

## 3. 兼容性 / 风险

- **兼容性**：纯 XML 新增 Def，零依赖、零 Harmony；与其他修改温度舒适区间的模组通过 statOffsets 自然叠加。
- **平衡**：commonality 2.0 高于原版 `NightOwl`（1.3），属于较常见的正向体质；±10°C 相当于一层轻/中档保温或散热衣物的效果，且安全阈值同步 +10°C，可能降低炎热/寒冷地图的难度。
- **文案**：中文描述直接写在 Def XML，英文在 `Languages/English/DefInjected/`，沿用本模组现有惯例。

## 4. 文案草案（待批准）

**`Miles_HeatTolerant`**
- 中文：`耐热体质` / `{PAWN_nameDef}对高温格外耐受，在炎热环境里依然保持舒适。\n\n<color=#00FF00> - 舒适温度上限 +10°C</color>`
- 英文：`heat tolerant` / `{PAWN_nameDef} handles heat unusually well and stays comfortable in hot weather.\n\n<color=#00FF00> - +10°C to max comfortable temperature</color>`

**`Miles_ColdTolerant`**
- 中文：`耐寒体质` / `{PAWN_nameDef}对低温格外耐受，在寒冷环境里依然保持舒适。\n\n<color=#00FF00> - 舒适温度下限 -10°C</color>`
- 英文：`cold tolerant` / `{PAWN_nameDef} handles cold unusually well and stays comfortable in freezing weather.\n\n<color=#00FF00> - -10°C to min comfortable temperature</color>`

## 5. 验证计划（批准后执行，如实汇报）

1. XML 语法、Def 引用（`ComfyTemperatureMax` / `ComfyTemperatureMin`）与英文 DefInjected 键静态检查。
2. 在 RimWorld 1.7 中启用模组启动，检查 Player.log 无本模组红错（`%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`）。
3. 游戏内验证（玩家实测或开发者模式）：
   - 角色面板中舒适温度上限为 50°C / 下限为 -10°C（同时拥有两者时为 -10°C~50°C）。
   - 在 45°C 环境下耐热体质不产生「太热」心情；在 -5°C 环境下耐寒体质不产生「太冷」心情。
   - 无该特性的殖民者在同样环境下仍按原版产生冷热心情。
4. 如实列出实际执行的检查项；未执行的不报为通过。

## 6. 批准与实现状态

- [x] 玩家批准本设计文档（v1）作为实现依据（含第 4 节文案）。
- [x] 已按批准实现（纯 XML）。

### 静态验证（已执行，2026-12-27）
1. 仓库全部 28 个 XML 语法解析通过；新增 `Miles_HeatTolerant`、`Miles_ColdTolerant` 与已有 Def 无 defName 重复。
2. 核对 `ComfyTemperatureMin` / `ComfyTemperatureMax` 为 1.7 Core `Stats_Pawns_General.xml` 已有 StatDef；`statOffsets` 位于 `degreeDatas/li` 内。
3. 英文 DefInjected 键（`*.degreeDatas.0.label` / `*.degreeDatas.0.description`）与 TraitDef 结构一致。
4. **未执行**：RimWorld 1.7 游戏内实测与 `Player.log` 复查（需玩家实测）。
