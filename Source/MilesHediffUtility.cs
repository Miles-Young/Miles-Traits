using Verse;

namespace MilesTraits
{
	// Shared helper for the abilities that hand out hediffs: give the pawn the hediff, or reset an
	// existing one back to full severity so the debuff lasts its full duration again.
	internal static class MilesHediffUtility
	{
		internal static void ApplyOrRefresh(Pawn pawn, HediffDef def)
		{
			if (pawn == null || def == null || pawn.Dead || pawn.health == null || pawn.health.hediffSet == null)
				return;

			Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(def, false);
			if (existing != null)
			{
				existing.Severity = def.initialSeverity;
				return;
			}

			pawn.health.AddHediff(def);
		}

		// Same, for hediffs that expire through a timer instead of a severity decay: the remaining
		// time is refreshed to a full duration so the effect lasts its whole duration again.
		internal static void ApplyOrRefreshTimed(Pawn pawn, HediffDef def, int durationTicks)
		{
			if (pawn == null || def == null || durationTicks <= 0 || pawn.Dead || pawn.health == null || pawn.health.hediffSet == null)
				return;

			Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(def, false);
			if (existing == null)
			{
				existing = HediffMaker.MakeHediff(def, pawn);
				pawn.health.AddHediff(existing);
			}

			HediffComp_Disappears disappears = existing.TryGetComp<HediffComp_Disappears>();
			if (disappears != null)
				disappears.ticksToDisappear = durationTicks;
		}
	}
}
