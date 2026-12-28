using HarmonyLib;
using RimWorld;
using Verse;

namespace MilesTraits
{
	// Resolve optional Def references lazily, only after Def loading has completed.
	internal static class MilesHarbingerAppetiteDefs
	{
		private const string TraitName = "Miles_Anomaly_HarbingerAppetite";
		private const string HediffName = "Miles_HarbingerSatiety";

		private static TraitDef trait;
		private static bool traitResolved;
		private static HediffDef hediff;
		private static bool hediffResolved;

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

		internal static HediffDef Hediff
		{
			get
			{
				if (!hediffResolved)
				{
					hediff = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName);
					hediffResolved = true;
				}
				return hediff;
			}
		}

		internal static void ApplyOrRefreshSatiety(Pawn pawn)
		{
			if (pawn == null || pawn.health == null || pawn.health.hediffSet == null)
				return;

			HediffDef def = Hediff;
			if (def == null)
				return;

			Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(def);
			if (existing == null)
			{
				existing = HediffMaker.MakeHediff(def, pawn);
				pawn.health.AddHediff(existing);
			}

			HediffComp_Disappears disappears = existing.TryGetComp<HediffComp_Disappears>();
			if (disappears != null)
			{
				// 1 day = 60000 ticks.
				disappears.ticksToDisappear = 60000;
			}
		}
	}

	[HarmonyPatch(typeof(Thing), nameof(Thing.Ingested))]
	internal static class Patch_HarbingerAppetite_Ingested
	{
		// RimWorld 1.7: the ingestion entry point lives on Thing.Ingested(Pawn ingester, float nutritionWanted).
		// Verified against 1.7.5041 Assembly-CSharp metadata and its caller RimWorld.Toils_Ingest.FinalizeIngest.
		// Postfix runs only after vanilla ingestion handling completes.
		private static void Postfix(Thing __instance, Pawn ingester)
		{
			if (__instance == null || ingester == null)
				return;

			// Only a corpse that was directly eaten triggers the effect.
			if (!(__instance is Corpse))
				return;

			TraitDef trait = MilesHarbingerAppetiteDefs.Trait;
			if (trait == null)
				return;
			if (ingester.story == null || ingester.story.traits == null)
				return;
			if (!ingester.story.traits.HasTrait(trait))
				return;

			MilesHarbingerAppetiteDefs.ApplyOrRefreshSatiety(ingester);
		}
	}
}
