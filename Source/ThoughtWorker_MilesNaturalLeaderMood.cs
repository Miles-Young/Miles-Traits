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

			List<Pawn> leaders = MilesNaturalLeaderUtility.ActiveLeadersOnMap(map, leaderTrait, p.Faction);
			for (int i = 0; i < leaders.Count; i++)
			{
				// The leader does not give itself the buff.
				if (leaders[i] != p)
					return ThoughtState.ActiveAtStage(0);
			}
			return ThoughtState.Inactive;
		}
	}
}
