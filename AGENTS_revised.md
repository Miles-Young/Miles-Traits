# AGENTS.md — RimWorld Trait Expansion Mod

## 1. Project scope and target version

This project primarily adds and extends RimWorld traits. Keep changes focused on trait content, trait behavior, translations, and the minimum supporting code required.

- **Target game version: RimWorld 1.7.** Treat 1.7 as the authoritative version for XML Def schemas, C# APIs, Harmony targets, assemblies, and testing.
- Before using a field, class, method, or patch target, verify that it exists and behaves as expected in the project's RimWorld 1.7 references/source. Do not assume APIs or XML structures from 1.6, 1.5, or later versions are compatible.
- Build and validate against the RimWorld 1.7 assemblies and the project's actual dependency versions. Do not silently add compatibility code for other game versions.
- Keep `About.xml` version declarations truthful: declare 1.7 as supported only after it has actually been tested; do not claim other versions without testing them.

## 2. Player approval workflow — mandatory

Do not make product, gameplay, balance, architecture, compatibility, or scope decisions on the player's behalf.

For every decision that has more than one reasonable option or changes player-visible behavior:
1. Explain the options and their practical consequences.
2. Recommend one option with a brief reason, if appropriate.
3. Ask the player to choose or approve it.
4. Do not proceed with that decision until approval is explicit.

Before implementation, write a concise design proposal and ask the player to approve it. The proposal must state:
- Goal and intended player-facing behavior.
- Traits/Defs/files expected to change.
- Proposed XML, PatchOperation, C#, or Harmony approach, and why.
- Compatibility assumptions and possible conflicts.
- Risks, unresolved questions, and a validation plan.

**No implementation before design approval.** Approval of a design is not approval for later, materially different decisions. If implementation reveals a new consequential decision, stop, explain it, and ask again. Do not silently expand scope.

Routine mechanical choices that are fully determined by this document or an already approved design may be made without interruption. Never invent missing gameplay requirements; ask concise, specific questions instead.

## 3. Implementation decision order

Try the least invasive supported solution first:

1. Native XML fields such as `statOffsets` and `statFactors`.
2. References to existing Defs from `TraitDef` (for example `ThoughtDef`, `HediffDef`, or `AbilityDef`), when their semantics match the approved design.
3. `PatchOperation` under `Patches/` to modify existing Defs.
4. `DefModExtension` with a small C# reader/worker for data-driven behavior.
5. Harmony, only when the required behavior cannot be implemented reliably by the options above.

XML-capable behavior must not be reimplemented in C#. Do not subclass `TraitDef` merely to add data; prefer `DefModExtension`.

## 4. TraitDef and XML rules

- Put per-degree properties inside the relevant `degreeDatas/li`, not directly on the `TraitDef` root.
- Keep each trait degree's data in the correct `TraitDegreeData` structure for the target RimWorld version.
- Prefix every new `defName` with the mod's unique prefix (for example `MyMod_`); never reuse another Def's name.
- Put new trait definitions under `Defs/TraitDefs/` and XML patches under `Patches/`.
- Do not assume inherited list fields merge. For fields such as `comps` or `thoughts`, verify the game's merge behavior; use an explicit replacement or a deliberate patch operation.
- Match XML element names, types, and nesting to the actual Def schema. Do not guess field names or copy structures from unrelated Def types.

Example shape (illustrative; fill fields supported by the target version):

```xml
<TraitDef>
  <defName>MyMod_TraitName</defName>
  <degreeDatas>
    <li>
      <degree>0</degree>
      <statOffsets>
        <!-- supported StatModifier entries -->
      </statOffsets>
      <statFactors>
        <!-- supported StatModifier entries -->
      </statFactors>
    </li>
  </degreeDatas>
</TraitDef>
```

## 5. C# boundaries

Use C# only for behavior that genuinely requires runtime logic, such as checks involving map state, nearby pawns, or changing game state, or where vanilla hard-coded behavior cannot be expressed through Defs and patches.

- Prefer a `DefModExtension` for configurable data; keep code focused on reading and applying that data.
- Avoid unnecessary subclasses, duplicated vanilla logic, reflection, and global state.
- Do not query `DefDatabase` from a `Def` constructor, static initializer, or other Def-loading path. Resolve Def references at a safe lifecycle point after Def loading.
- Handle absent optional Defs and null data safely.
- Compile against the project's intended RimWorld/Unity assemblies. Set `Assembly-CSharp` reference `Private=False`; output the built DLL to `Assemblies/`. Never hand-edit compiled DLLs.

## 6. Harmony and compatibility

- Use Harmony only after confirming the target method exists and is patchable in the target game version.
- Prefer the narrowest patch; use a postfix where sufficient. Use a prefix only when necessary and preserve vanilla execution unless the approved design explicitly requires otherwise.
- Avoid patching frequently called methods unless necessary; keep patch logic fast and null-safe.
- Make patches idempotent and avoid changing shared state unexpectedly.
- Never edit vanilla or another mod's source Def files directly. Modify them through `Patches/`.
- Guard cross-mod patches with `PatchOperationFindMod` or the appropriate `LoadFolders.xml` conditional mechanism.
- Do not assume another mod is installed. Guard optional integrations and external Def references; missing optional content must not prevent the mod from loading.
- Do not change existing public `defName` values, delete existing Defs, or change `packageId` without explicit player approval and a compatibility/migration plan.

## 7. Translations and player-facing content

- Put player-facing text in the appropriate `Languages/` files; do not hard-code translatable text in C#.
- Keep keys unique and consistent with the project's naming convention.
- Ensure trait labels, descriptions, degree labels, and explanations accurately match the approved gameplay behavior.
- Do not add balance effects, hidden penalties, or extra interactions that were not included in the approved design.

## 8. Validation and completion

After approved changes, perform the checks available in the project. The required target is RimWorld 1.7:
- Validate XML syntax and Def references; check patch conditions and load order assumptions.
- Build the C# project when code changes.
- Test in RimWorld 1.7 with the mod enabled; test relevant optional-mod combinations when integrations were changed.
- Check the in-game developer console and `Player.log` for errors and warnings. Typical log location on Windows:
  `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`
- List the exact checks performed. Never claim a test passed if it was not run.
- Keep `About.xml` `supportedVersions` limited to versions actually tested.

## 9. Agent permissions and stop conditions

Allowed only within the approved design: add or edit trait XML, XML patches, `DefModExtension` classes, narrowly scoped Harmony patches, translations, and related tests/build configuration.

Stop and ask the player before:
- Choosing between materially different gameplay or balance outcomes.
- Adding dependencies or optional integrations.
- Introducing a new C# subsystem, broad Harmony patch, or compatibility workaround.
- Changing public Def identifiers, package metadata, supported-version claims, or existing behavior.
- Expanding the task beyond the approved design.

Never edit files under `Assemblies/` directly. When requirements are ambiguous, ask before coding.
