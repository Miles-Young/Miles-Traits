using RimWorld;
using Verse;

namespace MilesTraits
{
	// Comp properties for HediffComp_TraitOwned. RimWorld needs a HediffCompProperties
	// subclass in the hediff def's <comps> list, not the comp class itself.
	public class HediffCompProperties_TraitOwned : HediffCompProperties
	{
		// The trait that owns this hediff. The hediff is removed when the pawn no longer holds it.
		public TraitDef trait;

		public HediffCompProperties_TraitOwned()
		{
			compClass = typeof(HediffComp_TraitOwned);
		}
	}

	// Removes a trait-owned hediff when its owning trait is gone (e.g. removed by external tools).
	// A temporarily suppressed trait keeps its hediff, so accumulated state is not thrown away.
	public class HediffComp_TraitOwned : HediffComp
	{
		private const int CleanupIntervalTicks = 2500;

		private TraitDef OwnerTrait => (props as HediffCompProperties_TraitOwned)?.trait;

		public override void CompPostTick(ref float severityAdjustment)
		{
			Pawn pawn = Pawn;
			if (pawn == null || !pawn.IsHashIntervalTick(CleanupIntervalTicks))
				return;

			if (!MilesTraitUtil.HoldsTrait(pawn, OwnerTrait))
				pawn.health.RemoveHediff(parent);
		}
	}
}
