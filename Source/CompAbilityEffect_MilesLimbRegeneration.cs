using System.Collections.Generic;
using MilesTraits;
using RimWorld;
using Verse;

// Note: these two classes must stay in the global namespace so that the XML
// Class="CompProperties_MilesLimbRegeneration" resolves (Verse looks the type up by its
// full name, which must not contain a namespace). Same convention as the resurrect comp.
public class CompProperties_MilesLimbRegeneration : CompProperties_AbilityEffect
{
	public HediffDef casterHediff;
	public HediffDef targetHediff;

	public CompProperties_MilesLimbRegeneration()
	{
		compClass = typeof(CompAbilityEffect_MilesLimbRegeneration);
	}
}

// Restores one randomly chosen missing body part (a limb or an organ) of the target pawn and
// charges both sides: the caster gets the caster hediff, the target gets the target hediff.
public class CompAbilityEffect_MilesLimbRegeneration : CompAbilityEffect
{
	private CompProperties_MilesLimbRegeneration LimbProps => (CompProperties_MilesLimbRegeneration)props;

	public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest)
	{
		return Valid(target, false);
	}

	public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
	{
		if (!base.Valid(target, throwMessages))
			return false;

		Pawn targetPawn = target.Thing as Pawn;
		if (targetPawn == null)
			return false;
		if (targetPawn == parent?.pawn)
			return false;
		if (targetPawn.Dead)
			return false;
		if (targetPawn.RaceProps == null || !targetPawn.RaceProps.Humanlike)
			return false;
		if (targetPawn.health == null || targetPawn.health.hediffSet == null)
			return false;

		return MissingParts(targetPawn).Count > 0;
	}

	public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
	{
		Pawn targetPawn = target.Thing as Pawn;
		if (targetPawn == null)
			return;

		List<Hediff_MissingPart> missing = MissingParts(targetPawn);
		if (missing.Count == 0)
			return;

		// One random missing part; restoring a parent part restores its missing children too.
		Hediff_MissingPart chosen = missing[Rand.Range(0, missing.Count)];
		if (chosen.Part == null)
			return;

		targetPawn.health.RestorePart(chosen.Part, null, true);

		MilesHediffUtility.ApplyOrRefresh(targetPawn, LimbProps.targetHediff);

		Pawn caster = parent?.pawn;
		if (caster != null)
			MilesHediffUtility.ApplyOrRefresh(caster, LimbProps.casterHediff);
	}

	private static List<Hediff_MissingPart> MissingParts(Pawn pawn)
	{
		if (pawn == null || pawn.health == null || pawn.health.hediffSet == null)
			return new List<Hediff_MissingPart>();

		List<Hediff_MissingPart> missing = pawn.health.hediffSet.GetMissingPartsCommonAncestors();
		return missing ?? new List<Hediff_MissingPart>();
	}
}
