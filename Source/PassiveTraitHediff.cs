using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MilesTraits
{
	// Data-driven link between a TraitDef and a hidden passive HediffDef that provides
	// bonuses TraitDef.statOffsets cannot express (such as the Consciousness PawnCapacityDef).
	// Declared on TraitDef.modExtensions; the numeric bonus lives in HediffDef.stages.capMods.
	public class PassiveTraitHediffExtension : DefModExtension
	{
		public HediffDef hediff;
	}

	// Keeps the passive Hediff present while its owning trait is held (and not suppressed),
	// and removes it when the trait is removed. AddHediff and RemoveHediff both go through
	// HediffSet.AddDirect / DirtyCache, which calls Notify_CapacityLevelsDirty and refreshes
	// the cached consciousness value.
	internal static class MilesPassiveTraitHediffUtility
	{
		private static List<KeyValuePair<TraitDef, HediffDef>> cachedPairs;

		private static void EnsureCache()
		{
			if (cachedPairs != null)
				return;

			cachedPairs = new List<KeyValuePair<TraitDef, HediffDef>>();
			List<TraitDef> defs = MilesDefCache.GetTraitsWithExtension<PassiveTraitHediffExtension>();
			for (int i = 0; i < defs.Count; i++)
			{
				TraitDef def = defs[i];
				if (def == null)
					continue;

				PassiveTraitHediffExtension ext = def.GetModExtension<PassiveTraitHediffExtension>();
				if (ext != null && ext.hediff != null)
					cachedPairs.Add(new KeyValuePair<TraitDef, HediffDef>(def, ext.hediff));
			}
		}

		internal static void SyncAllTraits(Pawn pawn)
		{
			if (pawn == null || pawn.story == null || pawn.story.traits == null)
				return;
			if (pawn.health == null || pawn.health.hediffSet == null)
				return;

			EnsureCache();
			for (int i = 0; i < cachedPairs.Count; i++)
				SyncPair(pawn, cachedPairs[i].Key, cachedPairs[i].Value);
		}

		private static void SyncPair(Pawn pawn, TraitDef traitDef, HediffDef hediffDef)
		{
			if (MilesTraitUtil.HasTrait(pawn, traitDef))
			{
				if (pawn.health.hediffSet.GetFirstHediffOfDef(hediffDef) == null)
					pawn.health.AddHediff(hediffDef);
				return;
			}

			// Trait removed: remove every copy in case external tools added extras.
			List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
			if (hediffs == null)
				return;

			for (int i = hediffs.Count - 1; i >= 0; i--)
			{
				Hediff h = hediffs[i];
				if (h != null && h.def == hediffDef)
					pawn.health.RemoveHediff(h);
			}
		}
	}
}
