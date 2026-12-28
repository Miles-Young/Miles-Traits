using System.Collections.Generic;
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

			List<Pawn> leaders = MilesNaturalLeaderUtility.ActiveLeadersOnMap(pawn.Map, leaderTrait, pawn.Faction);
			for (int i = 0; i < leaders.Count; i++)
			{
				if (leaders[i] == otherPawn)
					return ThoughtState.ActiveAtStage(0);
			}
			return ThoughtState.Inactive;
		}
	}
}
