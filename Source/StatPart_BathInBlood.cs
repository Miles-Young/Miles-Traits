using RimWorld;
using Verse;

namespace MilesTraits
{
	// StatPart for Blood Fight's passive "Bath in blood" (浴血), attached to Core MeleeDamageFactor.parts
	// via Patches/Miles_BloodFight.xml. Each unhealed, non-permanent Hediff_Injury on a Blood Fight pawn
	// adds factorPerInjury to MeleeDamageFactor (additive, uncapped).
	public class StatPart_BathInBlood : StatPart
	{
		private const string BloodFightTraitDefName = "Miles_S_BloodFight";

		public float factorPerInjury = 0.05f;

		private static TraitDef bloodFightTrait;
		private static bool bloodFightTraitResolved;

		// Resolve Def reference lazily, only after Def loading has completed.
		private static TraitDef BloodFightTrait
		{
			get
			{
				if (!bloodFightTraitResolved)
				{
					bloodFightTrait = DefDatabase<TraitDef>.GetNamedSilentFail(BloodFightTraitDefName);
					bloodFightTraitResolved = true;
				}
				return bloodFightTrait;
			}
		}

		private static bool ActiveFor(Pawn pawn)
		{
			if (pawn == null || pawn.health == null || pawn.story == null || pawn.story.traits == null)
				return false;

			TraitDef traitDef = BloodFightTrait;
			if (traitDef == null)
				return false;

			// Match native StatWorker behavior: suppressed traits do not contribute stat modifiers.
			var traits = pawn.story.traits.allTraits;
			if (traits == null)
				return false;

			for (int i = 0; i < traits.Count; i++)
			{
				Trait t = traits[i];
				if (t != null && t.def == traitDef && !t.Suppressed)
					return true;
			}
			return false;
		}

		// Count unhealed physical wounds (Hediff_Injury instances not yet turned into permanent scars).
		// Bandaged wounds that have not healed still count. Missing body parts (Hediff_MissingPart),
		// permanent scars, diseases, toxins and implants are excluded. Each instance counts separately.
		private static int CountInjuries(Pawn pawn)
		{
			HediffSet hediffSet = pawn?.health?.hediffSet;
			if (hediffSet == null || hediffSet.hediffs == null)
				return 0;

			int count = 0;
			var hediffs = hediffSet.hediffs;
			for (int i = 0; i < hediffs.Count; i++)
			{
				Hediff hd = hediffs[i];
				if (hd is Hediff_Injury && !HediffUtility.IsPermanent(hd))
					count++;
			}
			return count;
		}

		public override void TransformValue(StatRequest req, ref float val)
		{
			Pawn pawn = req.Thing as Pawn;
			if (!ActiveFor(pawn))
				return;

			int injuries = CountInjuries(pawn);
			if (injuries > 0)
				val += factorPerInjury * injuries;
		}

		public override string ExplanationPart(StatRequest req)
		{
			if (!req.HasThing)
				return null;

			Pawn pawn = req.Thing as Pawn;
			if (!ActiveFor(pawn))
				return null;

			int injuries = CountInjuries(pawn);
			float offset = factorPerInjury * injuries;
			string offsetText = parentStat != null
				? parentStat.ValueToString(offset, ToStringNumberSense.Offset, true)
				: offset.ToStringPercent();

			return "Miles_StatsReport_BathInBlood".Translate(injuries, offsetText);
		}
	}
}
