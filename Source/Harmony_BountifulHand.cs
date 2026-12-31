using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace MilesTraits
{
	// Data-driven config for Bountiful Hand's passive "Bounty" effect, declared on Miles_S_BountifulHand.modExtensions.
	public class BountifulHandExtension : DefModExtension
	{
		public float chance = 0.13f;
		public float bonusFraction = 0.5f;
	}

	// Resolve Def references lazily, only after Def loading has completed.
	internal static class MilesBountifulHandDefs
	{
		private const string TraitName = "Miles_S_BountifulHand";

		private static TraitDef trait;
		private static bool traitResolved;

		internal static TraitDef Trait
		{
			get
			{
				if (!traitResolved)
				{
					trait = DefDatabase<TraitDef>.GetNamedSilentFail(TraitName);
					traitResolved = true;
				}
				return trait;
			}
		}
	}

	// RimWorld 1.7: QuestManager.Notify_PlantHarvested(Pawn, Thing) has a single call site in plant work completion,
	// reached only when harvestedThingDef != null, the harvest did not fail, and the vanilla stack count is > 0.
	// __1.stackCount is the final vanilla harvest quantity (YieldNow * PlantHarvestYield/DrugHarvestYield, rounded).
	// Postfix leaves vanilla flow untouched and spawns the bonus stack separately (just like ThingComp.GetAdditionalHarvestYield),
	// so quest progress (QuestPart_PlantsHarvested) and PlantsHarvested records are never double-counted and this patch cannot recurse.
	[HarmonyPatch(typeof(QuestManager), nameof(QuestManager.Notify_PlantHarvested))]
	internal static class Patch_BountifulHand
	{
		private static readonly Color MoteColor = new Color(1f, 0.84f, 0f);

		// Job defs that can produce items through the shared plant-work yield branch:
		//   - Harvest / HarvestDesignated    : harvesting crops and wild plants
		//   - CutPlant / CutPlantDesignated  : felling trees (cutting grass yields nothing, so it never triggers)
		private static bool IsHarvestOrCutJob(JobDef def)
		{
			return def == JobDefOf.Harvest
				|| def == JobDefOf.HarvestDesignated
				|| def == JobDefOf.CutPlant
				|| def == JobDefOf.CutPlantDesignated;
		}

		// Positional binding (__0 = pawn, __1 = harvested thing) avoids coupling to parameter names.
		private static void Postfix(Pawn __0, Thing __1)
		{
			Pawn pawn = __0;
			Thing harvestThing = __1;
			if (pawn == null || harvestThing == null || pawn.Dead || pawn.story == null || pawn.story.traits == null)
				return;

			// Harvest and cut jobs both run through the shared plant-work yield branch, so a felled
			// tree reaches Notify_PlantHarvested exactly like a harvested crop does.
			Job job = pawn.CurJob;
			if (job == null || !IsHarvestOrCutJob(job.def))
				return;

			TraitDef traitDef = MilesBountifulHandDefs.Trait;
			// TraitSet.HasTrait in RimWorld 1.7 already returns false for suppressed traits.
			if (traitDef == null || !pawn.story.traits.HasTrait(traitDef))
				return;

			BountifulHandExtension ext = traitDef.GetModExtension<BountifulHandExtension>();
			if (ext == null || ext.chance <= 0f || ext.bonusFraction <= 0f)
				return;

			Map map = pawn.Map;
			if (map == null)
				return;

			ThingDef harvestedDef = harvestThing.def;
			if (harvestedDef == null)
				return;

			// Round half up: 1 harvested item * 0.5 -> 1 bonus item; 3 * 0.5 -> 2.
			int extraCount = Mathf.FloorToInt(harvestThing.stackCount * ext.bonusFraction + 0.5f);
			if (extraCount <= 0)
				return;

			if (!Rand.Chance(ext.chance))
				return;

			Thing extra = ThingMaker.MakeThing(harvestedDef, null);
			extra.stackCount = extraCount;

			// Match vanilla harvest item placement rules (same placement mode defaults as vanilla).
			if (pawn.Faction != Faction.OfPlayer)
				ForbidUtility.SetForbidden(extra, true, true);

			GenPlace.TryPlaceThing(extra, pawn.Position, map, ThingPlaceMode.Near);

			string text = "Miles_BountifulHand_ExtraYield".Translate(extraCount).Resolve();
			MoteMaker.ThrowText(pawn.DrawPos, map, text, MoteColor, 3.65f);
		}
	}
}
