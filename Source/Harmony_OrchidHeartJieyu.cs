using HarmonyLib;
using RimWorld;
using Verse;

namespace MilesTraits
{
	// Data-driven config for Orchid Heart's passive "Jieyu" effect, declared on Miles_S_OrchidHeart.modExtensions.
	public class OrchidHeartJieyuExtension : DefModExtension
	{
		public HediffDef hediff;
		public float chance = 0.13f;
		public int durationTicks = 60000;
	}

	// Resolve Def references lazily, only after Def loading has completed.
	internal static class MilesOrchidHeartJieyuDefs
	{
		private const string TraitName = "Miles_S_OrchidHeart";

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

	[HarmonyPatch(typeof(Pawn_InteractionsTracker), nameof(Pawn_InteractionsTracker.TryInteractWith))]
	internal static class Patch_OrchidHeartJieyu
	{
		// RimWorld 1.7 signature: TryInteractWith(Pawn recipient, InteractionDef intDef) -> bool.
		// Harmony binds parameters by name; "___pawn" injects Pawn_InteractionsTracker's private pawn field
		// directly into the patch IL (no reflection). Postfix leaves vanilla flow untouched and only runs on __result == true.
		private static void Postfix(Pawn ___pawn, Pawn recipient, InteractionDef intDef, bool __result)
		{
			if (!__result || recipient == null || intDef == null)
				return;

			// Only chitchat (Chitchat) and deep talk (DeepTalk) can trigger Understanding.
			if (intDef != InteractionDefOf.Chitchat && intDef != InteractionDefOf.DeepTalk)
				return;

			Pawn initiator = ___pawn;
			if (initiator == null || initiator.Dead || initiator.story == null || initiator.story.traits == null)
				return;

			TraitDef traitDef = MilesOrchidHeartJieyuDefs.Trait;
			if (traitDef == null || !initiator.story.traits.HasTrait(traitDef))
				return;

			OrchidHeartJieyuExtension ext = traitDef.GetModExtension<OrchidHeartJieyuExtension>();
			if (ext == null || ext.hediff == null || ext.chance <= 0f || ext.durationTicks <= 0)
				return;

			if (recipient.Dead || recipient.health == null || recipient.health.hediffSet == null)
				return;

			if (!Rand.Chance(ext.chance))
				return;

			ApplyOrRefresh(recipient, ext);
		}

		private static void ApplyOrRefresh(Pawn pawn, OrchidHeartJieyuExtension ext)
		{
			Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(ext.hediff);
			if (existing == null)
			{
				existing = HediffMaker.MakeHediff(ext.hediff, pawn);
				pawn.health.AddHediff(existing);
			}

			HediffComp_Disappears disappears = existing.TryGetComp<HediffComp_Disappears>();
			if (disappears != null)
			{
				// Refresh remaining time to a full duration (1 day = 60000 ticks) without stacking stats.
				disappears.ticksToDisappear = ext.durationTicks;
			}
		}
	}
}
