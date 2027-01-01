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

		internal static TraitDef Trait => MilesDefCache.Get<TraitDef>(TraitName);

		internal static HediffDef Hediff => MilesDefCache.Get<HediffDef>(HediffName);

		internal static void ApplyOrRefreshSatiety(Pawn pawn)
		{
			// 1 day = 60000 ticks.
			MilesHediffUtility.ApplyOrRefreshTimed(pawn, Hediff, 60000);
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
			if (!MilesTraitUtil.HasTrait(ingester, trait))
				return;

			MilesHarbingerAppetiteDefs.ApplyOrRefreshSatiety(ingester);
		}
	}
}
