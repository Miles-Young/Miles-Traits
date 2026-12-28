using RimWorld;
using Verse;

namespace MilesTraits
{
	// Resolve optional Def references lazily, only after Def loading has completed.
	internal static class MilesLeaderDefs
	{
		private const string LeaderTraitName = "Miles_B_NaturalLeader";
		private const string DeathMourningName = "Miles_NaturalLeader_DeathMourning";

		private static TraitDef leaderTrait;
		private static bool leaderTraitResolved;
		private static ThoughtDef deathMourning;
		private static bool deathMourningResolved;

		internal static TraitDef LeaderTrait
		{
			get
			{
				if (!leaderTraitResolved)
				{
					leaderTrait = DefDatabase<TraitDef>.GetNamedSilentFail(LeaderTraitName);
					leaderTraitResolved = true;
				}
				return leaderTrait;
			}
		}

		internal static ThoughtDef DeathMourning
		{
			get
			{
				if (!deathMourningResolved)
				{
					deathMourning = DefDatabase<ThoughtDef>.GetNamedSilentFail(DeathMourningName);
					deathMourningResolved = true;
				}
				return deathMourning;
			}
		}
	}

	internal static class MilesNaturalLeaderUtility
	{
		internal static bool IsActiveLeader(Pawn pawn, TraitDef leaderTrait, Faction faction)
		{
			if (pawn == null || leaderTrait == null)
				return false;
			if (pawn.Dead || pawn.Downed || pawn.InMentalState)
				return false;
			if (!pawn.IsColonist)
				return false;
			if (faction != null && pawn.Faction != faction)
				return false;
			if (pawn.story == null || pawn.story.traits == null)
				return false;
			return pawn.story.traits.HasTrait(leaderTrait);
		}
	}
}
