using RimWorld;
using Verse;

// Note: these two classes must stay in the global namespace so that the XML
// Class="CompProperties_MilesSummonMist" resolves (Verse looks the type up by its
// full name, which must not contain a namespace). Same convention as the other ability comps.
public class CompProperties_MilesSummonMist : CompProperties_AbilityEffect
{
	// Radius (in cells) of the deadlife dust cloud around the caster.
	public float radius = 5f;

	// Gas amount used for the corpse marking pass. GasUtility estimates how far that
	// amount spreads, so a bigger value raises corpses in a wider area.
	public int corpseGasAmount = 2;

	public CompProperties_MilesSummonMist()
	{
		compClass = typeof(CompAbilityEffect_MilesSummonMist);
	}
}

// Releases deadlife dust around the caster.
// GasUtility.AddGas fills every cell within the radius, so the cloud is exactly as wide as
// requested (the vanilla release ability has no radius and only seeds a single cell).
// GasUtility.AddDeadifeGas keeps the vanilla behaviour of marking corpses for the caster's
// faction, which lets the dust raise them as shamblers. Both calls do nothing without the
// Anomaly DLC, and the trait itself only exists when that DLC is active.
public class CompAbilityEffect_MilesSummonMist : CompAbilityEffect
{
	private CompProperties_MilesSummonMist MistProps => (CompProperties_MilesSummonMist)props;

	public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest)
	{
		return Valid(target, false);
	}

	public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
	{
		if (!base.Valid(target, throwMessages))
			return false;

		Pawn caster = target.Thing as Pawn ?? parent?.pawn;
		return caster != null && !caster.Dead && caster.Map != null;
	}

	public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
	{
		Pawn caster = target.Thing as Pawn ?? parent?.pawn;
		if (caster == null || caster.Map == null)
			return;

		Map map = caster.Map;
		IntVec3 center = caster.Position;

		// The mist itself: every cell within the radius is filled with deadlife dust.
		GasUtility.AddGas(center, map, GasType.DeadlifeDust, MistProps.radius);

		// Vanilla behaviour: corpses the dust reaches can be raised as shamblers.
		GasUtility.AddDeadifeGas(center, map, caster.Faction, MistProps.corpseGasAmount);
	}
}
