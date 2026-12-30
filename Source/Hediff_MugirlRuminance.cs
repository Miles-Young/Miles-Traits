using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MilesTraits
{
	// Shared counting helper for the Mugirl-only EX trait "Mugirl Ruminance" (牛寻思之力).
	// Companions are the other colonists on the same map that also carry the trait; the holder
	// itself never counts. Only free colonists of the player faction count (prisoners and guests
	// are not colonists).
	internal static class MilesMugirlRuminanceUtility
	{
		internal const string TraitDefName = "Miles_EX_MugirlRuminance";

		private static TraitDef trait;
		private static bool traitResolved;

		// Resolve Def reference lazily, only after Def loading has completed.
		internal static TraitDef Trait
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
		internal static bool HasTrait(Pawn pawn)
		{
			if (pawn == null || pawn.story == null || pawn.story.traits == null)
				return false;

			TraitDef traitDef = Trait;
			if (traitDef == null)
				return false;

			return pawn.story.traits.HasTrait(traitDef);
		}

		internal static int CountCompanions(Pawn pawn)
		{
			if (pawn == null)
				return 0;

			Map map = pawn.Map;
			if (map == null || map.mapPawns == null)
				return 0;

			// FreeColonists is a shared cached list that is refilled on every access, so the count
			// is done defensively: a failure only means "no change this tick".
			try
			{
				List<Pawn> colonists = map.mapPawns.FreeColonists;
				if (colonists == null)
					return 0;

				int count = 0;
				int last = colonists.Count - 1;
				for (int i = 0; i <= last; i++)
				{
					Pawn other = colonists[i];
					if (other == null || other == pawn || other.Dead)
						continue;
					if (!HasTrait(other))
						continue;
					count++;
				}
				return count;
			}
			catch (Exception)
			{
				return 0;
			}
		}
	}

	// Carrier hediff for "Mugirl Ruminance". Its severity is the number of companions on the
	// same map, and the stage's stat offsets are multiplied by that severity, so psychic
	// sensitivity and meditation psyfocus gain scale with the number of companions.
	// ShouldRemove is overridden to false so the hediff survives at severity 0 (no companions
	// left) and can pick the count up again later; PassiveTraitHediff.cs removes it when the
	// trait itself is gone.
	public class MilesHediff_CattleThought : HediffWithComps
	{
		public override bool ShouldRemove => false;
	}

	// Comp properties for HediffComp_CattleThoughtSync. RimWorld needs a HediffCompProperties
	// subclass in the hediff def's <comps> list, not the comp class itself.
	public class HediffCompProperties_CattleThoughtSync : HediffCompProperties
	{
		public HediffCompProperties_CattleThoughtSync()
		{
			compClass = typeof(HediffComp_CattleThoughtSync);
		}
	}

	// Keeps the hediff severity in sync with the current companion count.
	public class HediffComp_CattleThoughtSync : HediffComp
	{		private const int SyncIntervalTicks = 30;

		private int ticksUntilSync;

		public override void CompPostMake()
		{
			base.CompPostMake();

			// The pawn is already known here, so the severity can be correct from the first tick.
			Pawn pawn = parent?.pawn;
			if (pawn != null)
				parent.Severity = MilesMugirlRuminanceUtility.CountCompanions(pawn);
		}

		public override void Notify_Spawned()
		{
			base.Notify_Spawned();

			// A pawn that walks onto a map (or is dropped there) should pick up its companions
			// right away instead of waiting for the next sync tick.
			Pawn pawn = Pawn;
			if (pawn != null)
				parent.Severity = MilesMugirlRuminanceUtility.CountCompanions(pawn);
		}

		public override void CompPostTick(ref float severityAdjustment)
		{
			ticksUntilSync--;
			if (ticksUntilSync > 0)
				return;
			ticksUntilSync = SyncIntervalTicks;

			Pawn pawn = Pawn;
			if (pawn == null)
				return;

			// RimWorld removes a hediff whose tick throws, which would silently kill the passive.
			// A failed count just means "no change this tick".
			try
			{
				float target = MilesMugirlRuminanceUtility.CountCompanions(pawn);
				if (!Mathf.Approximately(parent.Severity, target))
					severityAdjustment += target - parent.Severity;
			}
			catch (Exception)
			{
			}
		}

		public override string CompTipStringExtra
		{
			get
			{
				Pawn pawn = Pawn;
				if (pawn == null)
					return null;

				// The severity already is the companion count, so the tooltip does not have to
				// count again (the tooltip is rebuilt every frame while it is shown).
				return "Miles_CattleThought_Companions".Translate(Mathf.RoundToInt(parent.Severity));
			}
		}
	}
}
