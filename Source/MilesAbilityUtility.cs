using Verse;

namespace MilesTraits
{
	// Shared helpers for the active abilities of this mod.
	internal static class MilesAbilityUtility
	{
		// The ability cost pattern used by the medical abilities: the caster gets a cost hediff and
		// the target gets a consequence hediff. Both are applied or refreshed, so casting twice in a
		// row restarts their full duration instead of stacking them.
		internal static void ApplyCasterAndTargetHediffs(Pawn caster, Pawn target, HediffDef casterHediff, HediffDef targetHediff)
		{
			MilesHediffUtility.ApplyOrRefresh(target, targetHediff);
			MilesHediffUtility.ApplyOrRefresh(caster, casterHediff);
		}

		// A humanlike pawn. The alive/dead check is left to the caller, because a corpse's inner
		// pawn is dead but is still a valid target.
		internal static bool IsValidHumanlikeTarget(Pawn pawn)
		{
			if (pawn == null)
				return false;
			if (pawn.RaceProps == null || !pawn.RaceProps.Humanlike)
				return false;
			return true;
		}
	}
}
