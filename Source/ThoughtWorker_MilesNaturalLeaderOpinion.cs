using RimWorld;
using Verse;

namespace MilesTraits
{
	public class ThoughtWorker_MilesNaturalLeaderOpinion : ThoughtWorker
	{
		protected override ThoughtState CurrentSocialStateInternal(Pawn pawn, Pawn otherPawn)
		{
			if (pawn == null || otherPawn == null || pawn == otherPawn)
				return ThoughtState.Inactive;
			if (pawn.Dead || !pawn.IsColonist || pawn.Map == null)
				return ThoughtState.Inactive;

			TraitDef leaderTrait = MilesLeaderDefs.LeaderTrait;
			if (leaderTrait == null)
				return ThoughtState.Inactive;
			if (otherPawn.Map != pawn.Map || otherPawn.Faction != pawn.Faction)
				return ThoughtState.Inactive;

			return MilesNaturalLeaderUtility.IsActiveLeader(otherPawn, leaderTrait, pawn.Faction)
				? ThoughtState.ActiveAtStage(0)
				: ThoughtState.Inactive;
		}
	}
}
