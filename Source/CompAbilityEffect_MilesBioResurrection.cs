using RimWorld;
using Verse;

// Data-driven parameters for the "bio-resurrection" ability effect.
public class CompProperties_MilesBioResurrection : CompProperties_Resurrect
{
	public int maxCorpseAgeTicks = 108000; // 3 days
	public HediffDef casterHediff;
	public HediffDef revivedHediff;

	public CompProperties_MilesBioResurrection()
	{
		compClass = typeof(CompAbilityEffect_MilesBioResurrection);
	}
}

// Reuses the vanilla resurrection ability comp (message, flash mote, dessicated-corpse check)
// and adds the trait's corpse-age/humanlike restrictions plus both cost hediffs.
public class CompAbilityEffect_MilesBioResurrection : CompAbilityEffect_Resurrect
{
	private CompProperties_MilesBioResurrection BioProps => (CompProperties_MilesBioResurrection)props;

	public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest)
	{
		return Valid(target, false);
	}

	public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
	{
		if (!base.Valid(target, throwMessages))
			return false;

		Corpse corpse = target.Thing as Corpse;
		if (corpse == null || !corpse.Spawned)
			return false;

		Pawn inner = corpse.InnerPawn;
		if (inner == null || inner.RaceProps == null || !inner.RaceProps.Humanlike || inner.Discarded)
			return false;

		if (Find.TickManager == null)
			return false;
		int age = Find.TickManager.TicksGame - corpse.timeOfDeath;
		return age >= 0 && age <= BioProps.maxCorpseAgeTicks;
	}

	public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
	{
		Corpse corpse = target.Thing as Corpse;
		Pawn pawn = corpse?.InnerPawn;
		if (pawn == null)
			return;

		// Vanilla CompAbilityEffect_Resurrect.Apply resurrects with side effects,
		// sends the vanilla resurrection message and spawns the flash mote.
		base.Apply(target, dest);
		if (pawn.Dead)
			return;

		ApplyOrRefresh(pawn, BioProps.revivedHediff);
		Pawn caster = parent?.pawn;
		if (caster != null)
			ApplyOrRefresh(caster, BioProps.casterHediff);
	}

	private static void ApplyOrRefresh(Pawn pawn, HediffDef def)
	{
		if (pawn == null || def == null || pawn.Dead || pawn.health == null || pawn.health.hediffSet == null)
			return;

		Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(def, false);
		if (existing != null)
		{
			existing.Severity = def.initialSeverity;
			return;
		}
		pawn.health.AddHediff(def);
	}
}
