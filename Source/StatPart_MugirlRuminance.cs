using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MilesTraits
{
	// StatPart for the Mugirl-exclusive EX trait "Mugirl Ruminance" (牛寻思之力).
	// Attached to the Core PsychicSensitivity and MeditationFocusGain stats via
	// 1.7/Mugirl/Patches/Miles_MugirlRuminance.xml, which only loads when HAR.MugirlRace is active.
	// For every other colonist on the same map that also carries the trait (the pawn itself is never
	// counted), the pawn gains perUnitOffset of that stat.
	public class StatPart_MugirlRuminance : StatPart
	{
		private const string TraitDefName = "Miles_EX_MugirlRuminance";

		public float perUnitOffset = 1f;

		private static TraitDef trait;
		private static bool traitResolved;

		// Resolve Def reference lazily, only after Def loading has completed.
		private static TraitDef Trait
		{
			get
			{
				if (!traitResolved)
				{
					trait = DefDatabase<TraitDef>.GetNamedSilentFail(TraitDefName);
					traitResolved = true;
				}
				return trait;
			}
		}

		// HasTrait in RimWorld 1.7 already returns false for suppressed traits, matching the native
		// StatWorker behavior of skipping stat modifiers of suppressed traits.
		private static bool ActiveFor(Pawn pawn)
		{
			if (pawn == null || pawn.story == null || pawn.story.traits == null)
				return false;

			TraitDef traitDef = Trait;
			if (traitDef == null)
				return false;

			return pawn.story.traits.HasTrait(traitDef);
		}

		// Number of other colonists on the pawn's map that also carry the trait. The pawn itself never
		// counts. Only free colonists of the player faction count; prisoners and guests do not.
		private static int CountCompanions(Pawn pawn)
		{
			Map map = pawn.Map;
			if (map == null || map.mapPawns == null)
				return 0;

			List<Pawn> colonists = map.mapPawns.FreeColonists;
			if (colonists == null)
				return 0;

			int count = 0;
			for (int i = 0; i < colonists.Count; i++)
			{
				Pawn other = colonists[i];
				if (other == null || other == pawn || other.Dead)
					continue;
				if (!ActiveFor(other))
					continue;
				count++;
			}
			return count;
		}

		public override void TransformValue(StatRequest req, ref float val)
		{
			Pawn pawn = req.Thing as Pawn;
			if (!ActiveFor(pawn))
				return;

			int companions = CountCompanions(pawn);
			if (companions > 0)
				val += perUnitOffset * companions;
		}

		public override string ExplanationPart(StatRequest req)
		{
			if (!req.HasThing)
				return null;

			Pawn pawn = req.Thing as Pawn;
			if (!ActiveFor(pawn))
				return null;

			int companions = CountCompanions(pawn);
			if (companions <= 0)
				return null;

			float offset = perUnitOffset * companions;
			string offsetText = parentStat != null
				? parentStat.ValueToString(offset, ToStringNumberSense.Offset, true)
				: offset.ToStringPercent();

			return "Miles_StatsReport_MugirlRuminance".Translate(companions, offsetText);
		}
	}
}
