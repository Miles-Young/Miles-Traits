using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MilesTraits
{
	public class ThoughtWorker_MilesNaturalLeaderMood : ThoughtWorker
	{
		protected override ThoughtState CurrentStateInternal(Pawn p)
		{
			if (p == null || p.Dead || !p.IsColonist)
				return ThoughtState.Inactive;

			Map map = p.Map;
			TraitDef leaderTrait = MilesLeaderDefs.LeaderTrait;
			if (map == null || map.mapPawns == null || leaderTrait == null)
				return ThoughtState.Inactive;

			List<Pawn> colonists = map.mapPawns.FreeColonists;
			for (int i = 0; i < colonists.Count; i++)
			{
				Pawn candidate = colonists[i];
				if (candidate == null || candidate == p)
					continue;
				if (MilesNaturalLeaderUtility.IsActiveLeader(candidate, leaderTrait, p.Faction))
					return ThoughtState.ActiveAtStage(0);
			}
			return ThoughtState.Inactive;
		}
	}
}
