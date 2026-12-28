using System.Collections.Generic;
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
		// The mood thought worker asks for the leaders of a map once per colonist and the
		// opinion worker once per pawn pair, so the answer is cached per map, faction and tick.
		// The cache matters because MapPawns.FreeColonists rebuilds its list on every access,
		// which makes an uncached lookup cost O(pawns on the map) per caller.
		// The returned list is shared and must not be modified by callers.
		private static readonly List<Pawn> leaderCache = new List<Pawn>();
		private static readonly List<Pawn> emptyLeaders = new List<Pawn>(0);
		private static Map cachedMap;
		private static Faction cachedFaction;
		private static int cachedTick = -1;

		// All pawns on the map that currently qualify as a leader for the given faction.
		internal static List<Pawn> ActiveLeadersOnMap(Map map, TraitDef leaderTrait, Faction faction)
		{
			if (map == null || map.mapPawns == null || leaderTrait == null)
				return emptyLeaders;

			TickManager tickManager = Find.TickManager;
			if (tickManager == null)
				return FindLeaders(map, leaderTrait, faction);

			int tick = tickManager.TicksGame;
			if (cachedMap == map && cachedFaction == faction && cachedTick == tick)
				return leaderCache;

			cachedMap = map;
			cachedFaction = faction;
			cachedTick = tick;

			leaderCache.Clear();
			List<Pawn> colonists = map.mapPawns.FreeColonists;
			for (int i = 0; i < colonists.Count; i++)
			{
				Pawn candidate = colonists[i];
				if (candidate == null)
					continue;
				if (IsActiveLeader(candidate, leaderTrait, faction))
					leaderCache.Add(candidate);
			}
			return leaderCache;
		}

		private static List<Pawn> FindLeaders(Map map, TraitDef leaderTrait, Faction faction)
		{
			List<Pawn> result = new List<Pawn>();
			List<Pawn> colonists = map.mapPawns.FreeColonists;
			for (int i = 0; i < colonists.Count; i++)
			{
				Pawn candidate = colonists[i];
				if (candidate == null)
					continue;
				if (IsActiveLeader(candidate, leaderTrait, faction))
					result.Add(candidate);
			}
			return result;
		}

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
