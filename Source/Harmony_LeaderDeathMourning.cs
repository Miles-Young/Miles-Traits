using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MilesTraits
{
	[StaticConstructorOnStartup]
	internal static class MilesTraitsMod
	{
		static MilesTraitsMod()
		{
			new Harmony("Miles.Traits").PatchAll(Assembly.GetExecutingAssembly());
		}
	}

	[HarmonyPatch(typeof(PawnDiedOrDownedThoughtsUtility), nameof(PawnDiedOrDownedThoughtsUtility.TryGiveThoughts),
		new[] { typeof(Pawn), typeof(DamageInfo?), typeof(PawnDiedOrDownedThoughtsKind) })]
	internal static class Patch_LeaderDeathMourning
	{
		// Parameter names must match the RimWorld 1.7 original method (victim, dinfo, thoughtsKind):
		// Harmony 3 binds Postfix arguments by name, not by position.
		private static void Postfix(Pawn victim, DamageInfo? dinfo, PawnDiedOrDownedThoughtsKind thoughtsKind)
		{
			if (thoughtsKind != PawnDiedOrDownedThoughtsKind.Died)
				return;

			TraitDef leaderTrait = MilesLeaderDefs.LeaderTrait;
			ThoughtDef mourning = MilesLeaderDefs.DeathMourning;
			if (leaderTrait == null || mourning == null)
				return;
			if (victim == null || victim.story == null || victim.story.traits == null)
				return;
			if (!victim.story.traits.HasTrait(leaderTrait))
				return;

			Map map = victim.Map;
			if (map == null || map.mapPawns == null)
				return;

			List<Pawn> colonists = map.mapPawns.FreeColonists;
			for (int i = 0; i < colonists.Count; i++)
			{
				Pawn pawn = colonists[i];
				if (pawn == null || pawn == victim || pawn.Dead)
					continue;
				if (pawn.Faction != victim.Faction)
					continue;
				pawn.needs?.mood?.thoughts?.memories?.TryGainMemory(mourning, victim, null);
			}
		}
	}
}
