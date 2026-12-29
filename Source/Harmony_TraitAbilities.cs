using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MilesTraits
{
	// RimWorld 1.7 grants TraitDegreeData.abilities only inside TraitSet.GainTrait.
	// A pawn that receives the trait through any other route keeps the trait but never the
	// ability, so no gizmo is shown:
	//   - third party editors that write TraitSet.allTraits directly (that list is public);
	//   - pawns restored from a save that already had the trait but not the ability
	//     (TraitSet.ExposeData only restores the trait list, it does not re-grant abilities).
	// These postfixes re-apply the grant whenever the trait set changes or a save is read.
	// Pawn_AbilityTracker.GainAbility ignores abilities the pawn already has, so this is idempotent.
	internal static class MilesTraitAbilityUtility
	{
		internal static void GrantAbilitiesForTrait(Trait trait)
		{
			if (trait == null)
				return;

			GrantAbilities(trait.pawn, trait.CurrentData);
		}

		internal static void GrantAbilitiesForAllTraits(Pawn pawn)
		{
			if (pawn == null)
				return;
			if (pawn.story == null || pawn.story.traits == null)
				return;

			List<Trait> traits = pawn.story.traits.allTraits;
			if (traits == null)
				return;

			for (int i = 0; i < traits.Count; i++)
			{
				Trait trait = traits[i];
				if (trait == null)
					continue;

				GrantAbilities(pawn, trait.CurrentData);
			}
		}

		// Revoke the abilities a trait provided. Abilities that another trait still provides
		// are kept, so a shared ability is not taken away from the pawn.
		internal static void RevokeAbilitiesForTrait(Pawn pawn, Trait trait)
		{
			if (pawn == null || trait == null)
				return;

			Pawn_AbilityTracker tracker = pawn.abilities;
			if (tracker == null)
				return;

			List<AbilityDef> abilities = trait.CurrentData?.abilities;
			if (abilities == null)
				return;

			for (int i = 0; i < abilities.Count; i++)
			{
				AbilityDef abilityDef = abilities[i];
				if (abilityDef == null)
					continue;
				if (IsProvidedByOtherTrait(pawn, trait, abilityDef))
					continue;

				tracker.RemoveAbility(abilityDef);
			}
		}

		private static bool IsProvidedByOtherTrait(Pawn pawn, Trait excludedTrait, AbilityDef abilityDef)
		{
			if (pawn.story == null || pawn.story.traits == null)
				return false;

			List<Trait> traits = pawn.story.traits.allTraits;
			if (traits == null)
				return false;

			for (int i = 0; i < traits.Count; i++)
			{
				Trait trait = traits[i];
				if (trait == null || trait == excludedTrait)
					continue;

				List<AbilityDef> abilities = trait.CurrentData?.abilities;
				if (abilities == null)
					continue;

				for (int j = 0; j < abilities.Count; j++)
			 {
					if (abilities[j] == abilityDef)
						return true;
				}
			}

			return false;
		}

		private static void GrantAbilities(Pawn pawn, TraitDegreeData data)
		{
			if (pawn == null || data == null || data.abilities == null || data.abilities.Count == 0)
				return;

			Pawn_AbilityTracker tracker = pawn.abilities;
			if (tracker == null)
				return;

			for (int i = 0; i < data.abilities.Count; i++)
			{
				AbilityDef abilityDef = data.abilities[i];
				if (abilityDef == null)
					continue;

				tracker.GainAbility(abilityDef);
			}
		}
	}

	// Vanilla already grants the abilities here; this is a safety net in case the trait is
	// granted while the pawn has no ability tracker or another mod interferes.
	[HarmonyPatch(typeof(TraitSet), nameof(TraitSet.GainTrait))]
	internal static class Patch_TraitSetGainTrait
	{
		private static void Postfix(Trait trait)
		{
			MilesTraitAbilityUtility.GrantAbilitiesForTrait(trait);
		}
	}

	// The trait list changed (gained, removed, restored from a save, or edited by another mod).
	// TraitSet.RecacheTraits is private in 1.7, so it has to be named as a string.
	[HarmonyPatch(typeof(TraitSet), "RecacheTraits")]
	internal static class Patch_TraitSetRecacheTraits
	{
		private static readonly FieldInfo TraitSetPawnField = AccessTools.Field(typeof(TraitSet), "pawn");

		private static void Postfix(TraitSet __instance)
		{
			if (__instance == null)
				return;

			// TraitSet.pawn is protected, but every trait knows its pawn. Only when allTraits
			// is empty (e.g. the last trait was just removed) fall back to the field so passive
			// hediffs can still be cleaned up.
			Pawn pawn = null;
			List<Trait> traits = __instance.allTraits;
			if (traits != null)
			{
				for (int i = 0; i < traits.Count; i++)
				{
					Trait trait = traits[i];
					if (trait == null || trait.pawn == null)
						continue;

					pawn = trait.pawn;
					break;
				}
			}

			if (pawn == null && TraitSetPawnField != null)
				pawn = TraitSetPawnField.GetValue(__instance) as Pawn;
			if (pawn == null)
				return;

			MilesTraitAbilityUtility.GrantAbilitiesForAllTraits(pawn);
			// While story.ExposeData is loading traits, health.ExposeData has not restored hediffs
			// yet. Defer passive hediff sync to Patch_PawnExposeData, which runs after both.
			if (Scribe.mode != LoadSaveMode.LoadingVars)
				MilesPassiveTraitHediffUtility.SyncAllTraits(pawn);
		}
	}

	// After a pawn has been read from a save: Pawn.ExposeData is public virtual (not final),
	// while Pawn_AbilityTracker.ExposeData is final and therefore unpatchable. At this point the
	// story tracker (traits) and the ability tracker (saved abilities) are both loaded, so traits
	// that were saved without their ability get it back here.
	[HarmonyPatch(typeof(Pawn), nameof(Pawn.ExposeData))]
	internal static class Patch_PawnExposeData
	{
		private static void Postfix(Pawn __instance)
		{
			if (__instance == null)
				return;

			MilesTraitAbilityUtility.GrantAbilitiesForAllTraits(__instance);
			// Runs after health.ExposeData has finished loading hediffs, so adding/removing
			// passive trait hediffs here cannot be overwritten by save deserialization.
			if (Scribe.mode != LoadSaveMode.Saving)
				MilesPassiveTraitHediffUtility.SyncAllTraits(__instance);
		}
	}

	// Optional integration: the Character Editor (CharacterEditor.TraitTool) adds and removes
	// traits by writing TraitSet.allTraits directly, so it never goes through TraitSet.GainTrait
	// and the vanilla ability grant never happens. Patching its single add/remove funnel keeps
	// trait abilities in sync. If the mod is not installed, nothing is patched.
	// The arguments are read through __args so the patch does not depend on the parameter names
	// of the Character Editor version that happens to be installed.
	[StaticConstructorOnStartup]
	internal static class MilesCharacterEditorCompat
	{
		static MilesCharacterEditorCompat()
		{
			Type traitTool = AccessTools.TypeByName("CharacterEditor.TraitTool");
			if (traitTool == null)
				return;

			Harmony harmony = new Harmony("Miles.Traits");

			MethodInfo addTrait = AccessTools.Method(traitTool, "AddTrait");
			if (addTrait != null)
				harmony.Patch(addTrait, postfix: new HarmonyMethod(typeof(MilesCharacterEditorCompat).GetMethod(nameof(AfterAddTrait), BindingFlags.Static | BindingFlags.NonPublic)));

			MethodInfo removeTrait = AccessTools.Method(traitTool, "RemoveTrait");
			if (removeTrait != null)
				harmony.Patch(removeTrait, postfix: new HarmonyMethod(typeof(MilesCharacterEditorCompat).GetMethod(nameof(AfterRemoveTrait), BindingFlags.Static | BindingFlags.NonPublic)));
		}

		// CharacterEditor.TraitTool.AddTrait(Pawn pawn, TraitDef traitDef, TraitDegreeData degreeData, ...)
		private static void AfterAddTrait(object[] __args)
		{
			if (__args == null || __args.Length == 0)
				return;

			Pawn pawn = __args[0] as Pawn;
			MilesTraitAbilityUtility.GrantAbilitiesForAllTraits(pawn);
			MilesPassiveTraitHediffUtility.SyncAllTraits(pawn);
		}

		// CharacterEditor.TraitTool.RemoveTrait(Pawn pawn, Trait t)
		private static void AfterRemoveTrait(object[] __args)
		{
			if (__args == null || __args.Length < 2)
				return;

			Pawn pawn = __args[0] as Pawn;
			MilesTraitAbilityUtility.RevokeAbilitiesForTrait(pawn, __args[1] as Trait);
			MilesPassiveTraitHediffUtility.SyncAllTraits(pawn);
		}
	}
}
