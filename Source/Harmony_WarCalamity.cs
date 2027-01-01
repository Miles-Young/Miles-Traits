using HarmonyLib;
using RimWorld;
using System;
using UnityEngine;
using Verse;

namespace MilesTraits
{
	internal static class MilesWarCalamityDefs
	{
		private const string TraitName = "Miles_S_WarCalamityDemon";
		private const string HediffName = "Miles_WarCalamity";

		private static TraitDef trait;
		private static bool traitResolved;
		private static HediffDef hediff;
		private static bool hediffResolved;

		internal static TraitDef Trait
		{
			get
			{
				if (!traitResolved)
				{
					trait = DefDatabase<TraitDef>.GetNamedSilentFail(TraitName);
					traitResolved = true;
				}
				return trait;
			}
		}

		internal static HediffDef Hediff
		{
			get
			{
				if (!hediffResolved)
				{
					hediff = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName);
					hediffResolved = true;
				}
				return hediff;
			}
		}
	}

	public class HediffCompProperties_WarCalamity : HediffCompProperties
	{
		public HediffCompProperties_WarCalamity()
		{
			compClass = typeof(HediffComp_WarCalamity);
		}
	}

	// Removes stale stacks if the owning trait is no longer present (e.g. removed by external tools).
	public class HediffComp_WarCalamity : HediffComp
	{
		public override void CompPostTick(ref float severityAdjustment)
		{
			Pawn pawn = Pawn;
			if (pawn == null || !pawn.IsHashIntervalTick(2500))
				return;

			TraitDef traitDef = MilesWarCalamityDefs.Trait;
			if (traitDef == null || pawn.story == null || pawn.story.traits == null || pawn.story.traits.GetTrait(traitDef) == null)
				pawn.health.RemoveHediff(parent);
		}
	}

	// RimWorld 1.7: RecordsUtility.Notify_PawnKilled(Pawn killed, Pawn killer) is invoked for kill records.
	// Postfix grants one "War Calamity" stack (max 5) when a pawn with the trait personally kills a hostile target.
	[HarmonyPatch(typeof(RecordsUtility), nameof(RecordsUtility.Notify_PawnKilled))]
	internal static class Patch_WarCalamity
	{
		private const float MaxStacks = 5f;
		private static readonly Color MoteColor = new Color(1f, 0.627f, 0.188f);

		private static void Postfix(Pawn killed, Pawn killer)
		{
			try
			{
				if (killer == null || killed == null || killer.Dead)
					return;
				if (killer.story == null || killer.story.traits == null)
					return;

				TraitDef traitDef = MilesWarCalamityDefs.Trait;
				if (traitDef == null || !killer.story.traits.HasTrait(traitDef))
					return;

				if (!killed.HostileTo(killer))
					return;

				HediffDef hediffDef = MilesWarCalamityDefs.Hediff;
				if (hediffDef == null || killer.health == null || killer.health.hediffSet == null)
					return;

				Hediff hediff = killer.health.hediffSet.GetFirstHediffOfDef(hediffDef);
				if (hediff == null)
				{
					hediff = killer.health.AddHediff(hediffDef);
					if (hediff == null)
						return;
					hediff.Severity = 1f;
				}
				else
				{
					if (hediff.Severity >= MaxStacks)
						return;
					hediff.Severity = Mathf.Min(MaxStacks, hediff.Severity + 1f);
				}

				if (killer.Spawned && killer.Map != null)
				{
					MoteMaker.ThrowText(killer.DrawPos, killer.Map,
						"Miles_WarCalamity_Triggered".Translate().ToString(),
						MoteColor, 2f);
				}
			}
			catch (Exception ex)
			{
				Log.ErrorOnce("[Miles' Traits] WarCalamity postfix failed: " + ex, 0x6C4A2D12);
			}
		}
	}

	// Clear War Calamity stacks when the pawn rests/sleeps.
	[HarmonyPatch(typeof(Need_Rest), nameof(Need_Rest.TickResting))]
	internal static class Patch_WarCalamity_ClearOnSleep
	{
		private static void Postfix(Pawn ___pawn)
		{
			try
			{
				Pawn pawn = ___pawn;
				if (pawn == null || pawn.health == null || pawn.health.hediffSet == null)
					return;

				HediffDef hediffDef = MilesWarCalamityDefs.Hediff;
				if (hediffDef == null)
					return;

				Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(hediffDef);
				if (hediff != null)
					pawn.health.RemoveHediff(hediff);
			}
			catch (Exception ex)
			{
				Log.ErrorOnce("[Miles' Traits] WarCalamity clear-on-sleep postfix failed: " + ex, 0x6C4A2D13);
			}
		}
	}
}
