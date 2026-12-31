# AGENTS.md — RimWorld Trait Expansion

## 1. Mission and authority

- Target **RimWorld 1.7 only**. Verify XML schemas, C# APIs, Harmony targets, assemblies, and dependencies against the project's actual 1.7 references before use. Never assume compatibility from another game version.
- Scope: traits, trait behavior, translations, and strictly necessary supporting code.
- Do not invent requirements or make player-visible gameplay, balance, architecture, dependency, compatibility, or scope decisions for the player.
- Never claim a build, test, or compatibility check passed unless it was actually performed.

## 2. Mandatory gated workflow

Follow these stages in order. Do not skip a gate.

**A. Inspect**
1. Read only the files relevant to the request; inspect project structure or broader files only when needed.
2. Identify existing conventions, affected Defs/files, dependencies, and relevant 1.7 APIs.
3. If essential requirements or source facts are missing, ask one concise, specific question. Do not guess.

**B. Propose**
Before changing files, present a compact design proposal containing:
- Goal and intended in-game behavior.
- Files/Defs expected to change.
- Proposed implementation and why it is the least invasive valid option.
- Compatibility assumptions, risks, unresolved questions, and validation steps.
- Any meaningful alternatives and their consequences.

Ask the player to approve the proposal. **No implementation before explicit approval.**

**C. Implement**
- Implement only the approved scope.
- Routine choices explicitly determined by this document or the approved design do not need another approval.
- If implementation reveals a new material decision, risk, dependency, or scope change, stop and ask before proceeding.
- Approval of one design does not authorize materially different later changes.

**D. Verify and report**
- Run checks relevant to the changed files; build when C# changes; test in RimWorld 1.7 when the environment permits.
- Report exact files changed, checks actually run and their results, plus any untested risks. Never imply an unavailable test was performed.

## 3. Implementation priority

Choose the least invasive solution that fully satisfies the approved behavior:

1. Native XML fields (e.g. `statOffsets`, `statFactors`).
2. Existing Def references from `TraitDef` (e.g. `ThoughtDef`, `HediffDef`, `AbilityDef`) when semantics match.
3. `PatchOperation` under `Patches/` for modifying other Defs.
4. `DefModExtension` plus a small C# reader/worker for data-driven runtime behavior.
5. Harmony only when the above cannot implement the behavior reliably.

XML-capable behavior must stay in XML. Do not subclass `TraitDef` just to add data.

## 4. XML and Def rules

- Put per-degree data inside the appropriate `degreeDatas/li`, using the actual RimWorld 1.7 `TraitDegreeData` schema.
- New trait Defs: `Defs/TraitDefs/`; XML patches: `Patches/`.
- Prefix every new `defName` with the mod's unique prefix (e.g. `MyMod_`). Never reuse another Def's identifier.
- Verify field names, types, nesting, and list merge behavior against the actual schema. Do not assume inherited lists (`comps`, `thoughts`, etc.) merge; use explicit replacement or a deliberate patch when required.
- Do not copy XML structures from unrelated Def types or guess unsupported fields.

Illustrative structure only; verify every field against 1.7:
```xml
<TraitDef>
  <defName>MyMod_TraitName</defName>
  <degreeDatas>
    <li>
      <degree>0</degree>
      <statOffsets />
      <statFactors />
    </li>
  </degreeDatas>
</TraitDef>
```

## 5. C# and Harmony rules

**C#**
- Use C# only for runtime logic that Defs/patches cannot express (e.g. map state, nearby pawns, or game-state changes).
- Prefer `DefModExtension` for configurable data; keep code small and focused.
- Avoid unnecessary subclasses, duplicated vanilla logic, reflection, and global state.
- Never query `DefDatabase` from a Def constructor, static initializer, or Def-loading path. Resolve references after Def loading at a safe lifecycle point.
- Handle missing optional Defs and null data safely.
- Build against the project's intended RimWorld/Unity assemblies. Set `Assembly-CSharp` reference `Private=False`; place built DLLs in `Assemblies/`. Never hand-edit DLLs.
- **User-provided .NET SDK:** SDK version `10.0.405`; SDK root: `C:\\Users\\86138\\.dotnet\\sdk`. On Windows, check for the version under `C:\\Users\\86138\\.dotnet\\sdk\\10.0.405` and verify availability with `dotnet --list-sdks` before building. Prefer the already installed SDK; do not download, install, or reinstall another SDK just because the `dotnet` command is not found on `PATH`. If command discovery fails, inspect the provided installation location and locate its `dotnet.exe` before considering any installation. Ask the player before installing or changing SDKs, environment variables, or global tooling. Use the project's `global.json` and target-framework requirements when selecting the SDK; do not force SDK 10.0.405 if the project specifies another compatible version.

**Harmony and integrations**
- Confirm the target method exists and is patchable in RimWorld 1.7 before patching.
- Use the narrowest patch; prefer postfix when sufficient. Preserve vanilla behavior unless the approved design explicitly requires otherwise.
- Keep patches fast, null-safe, and idempotent; avoid frequently called methods unless necessary.
- Never edit vanilla or other mods' source Defs directly; use `Patches/`.
- Guard cross-mod patches with `PatchOperationFindMod` or the appropriate `LoadFolders.xml` conditional mechanism. Treat external Defs and integrations as optional unless the project explicitly requires them.
- Do not change existing public `defName`s, delete existing Defs, change `packageId`, add dependencies, or add compatibility workarounds without explicit approval and a migration/compatibility plan where applicable.

## 6. Player-facing content

- Store translatable text in the appropriate `Languages/` files, never hard-code it in C#.
- Keep keys unique and follow project naming conventions.
- Labels, descriptions, degree text, and explanations must accurately describe the approved behavior.
- Do not add unapproved effects, hidden penalties, or extra interactions.

## 7. Validation checklist

Run only checks relevant to the change, and state which were actually completed:

- XML syntax, Def references, schema/nesting, patch conditions, and load-order assumptions.
- C# compilation when code changes.
- RimWorld 1.7 in-game test with the mod enabled when available.
- Relevant optional-mod combinations when integrations change.
- Developer console and `Player.log` review when an in-game test is performed. Typical Windows log:
  `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`
- Keep `About.xml` `supportedVersions` limited to versions actually tested. Do not declare 1.7 support until tested.

## 8. Token and context efficiency

- Use a **need-to-read** approach: inspect the smallest relevant set of files; expand only when evidence or dependencies require it. Do not repeatedly reread unchanged files.
- Reuse verified findings from the current task. Do not repeat searches, explanations, or analysis unless new evidence or a change makes them necessary.
- Prefer targeted searches and diffs over dumping entire files, directories, logs, or project contents.
- Do not generate speculative alternatives, unnecessary abstractions, redundant comments, or unrelated refactors.
- Ask only questions that block a correct decision; combine closely related blockers into one concise question.
- Keep proposals and reports concise but complete. Use tables or lists only when they improve clarity.
- Optimize for **correctness per token**, not minimum token count. Never omit a required approval gate, version check, safety check, or validation merely to save tokens.

## 9. Hard stop conditions

Stop and obtain explicit player approval before:
- Any material gameplay, balance, player-facing behavior, architecture, or scope decision not already approved.
- Adding dependencies, optional integrations, a new C# subsystem, broad Harmony patches, or compatibility workarounds.
- Changing public Def identifiers, deleting existing Defs, changing package metadata, or changing supported-version claims.
- Proceeding when requirements, relevant API behavior, or compatibility assumptions cannot be verified.

When blocked, state the specific missing decision or evidence and ask only for what is needed. Do not silently guess or continue.
