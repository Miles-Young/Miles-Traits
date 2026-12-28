using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MilesTraits
{
	// Resolve optional Def references lazily, only after Def loading has completed.
	internal static class MilesMiracleDoctorDefs
	{
		private const string DoctorTraitName = "Miles_EX_MiracleDoctor";

		private static TraitDef doctorTrait;
		private static bool doctorTraitResolved;

		internal static TraitDef DoctorTrait
		{
			get
			{
				if (!doctorTraitResolved)
				{
					doctorTrait = DefDatabase<TraitDef>.GetNamedSilentFail(DoctorTraitName);
					doctorTraitResolved = true;
				}
				return doctorTrait;
			}
		}
	}

	[HarmonyPatch(typeof(TendUtility), nameof(TendUtility.DoTend),
		new[] { typeof(Pawn), typeof(Pawn), typeof(Medicine) })]
	internal static class Patch_MiracleDoctor
	{
		private const float MiracleChance = 0.25f;

		// Parameter names must match RimWorld 1.7 TendUtility.DoTend(doctor, patient, medicine):
		// Harmony 3 binds patch arguments by name, not by position.
		private static void Prefix(Pawn doctor, Pawn patient, Medicine medicine, ref object __state)
		{
			TraitDef trait = MilesMiracleDoctorDefs.DoctorTrait;
			if (trait == null || doctor == null || doctor.story == null || doctor.story.traits == null)
				return;
			if (!doctor.story.traits.HasTrait(trait))
				return;
			if (patient == null || patient.health == null || patient.health.hediffSet == null)
				return;

			// Snapshot the hediffs this tend call is about to treat via the vanilla selector.
			List<Hediff> toTend = new List<Hediff>();
			TendUtility.GetOptimalHediffsToTendWithSingleTreatment(patient, medicine != null, toTend, null);
			if (toTend.Count == 0)
				return;

			List<Hediff_Injury> eligible = new List<Hediff_Injury>();
			for (int i = 0; i < toTend.Count; i++)
			{
				Hediff_Injury injury = toTend[i] as Hediff_Injury;
				if (injury == null || HediffUtility.IsPermanent(injury))
					continue;
				eligible.Add(injury);
			}
			if (eligible.Count > 0)
				__state = eligible;
		}

		private static void Postfix(object __state)
		{
			List<Hediff_Injury> eligible = __state as List<Hediff_Injury>;
			if (eligible == null)
				return;

			for (int i = 0; i < eligible.Count; i++)
			{
				Hediff_Injury injury = eligible[i];
				Pawn patient = injury.pawn;
				if (patient == null || patient.Dead || patient.health == null || patient.health.hediffSet == null)
					continue;
				if (!patient.health.hediffSet.hediffs.Contains(injury))
					continue;
				// DoTend may early-return; only cure wounds that were actually tended.
				if (injury.TendableNow(false))
					continue;
				float severity = injury.Severity;
				if (severity <= 0f || !Rand.Chance(MiracleChance))
					continue;

				injury.Heal(severity);
				if (patient.Spawned && patient.Map != null)
					MoteMaker.ThrowText(patient.DrawPos, patient.Map,
						"Miles_MiracleDoctor_CureMote".Translate().ToString(), 2f);
			}
		}
	}
}
