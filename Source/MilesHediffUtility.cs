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
	}
}
