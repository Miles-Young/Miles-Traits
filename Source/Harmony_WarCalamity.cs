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

		internal static TraitDef Trait => MilesDefCache.Get<TraitDef>(TraitName);

		internal static HediffDef Hediff => MilesDefCache.Get<HediffDef>(HediffName);
	}

	// Removes stale stacks if the owning trait is no longer present (e.g. removed by external tools).
	// The cleanup itself is the shared HediffComp_TraitOwned; see Source/HediffComp_TraitOwned.cs.
	// A temporarily suppressed trait keeps its stacks, so they are only dropped when the trait is
	// really gone.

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
				if (!MilesTraitUtil.HasTrait(killer, traitDef))
					return;

				if (!killed.HostileTo(killer))
					return;

				HediffDef hediffDef = MilesWarCalamityDefs.Hediff;
				if (hediffDef == null || killer.health == null || killer.health.hediffSet == null)
					return;

				Hediff hediff = killer.health.hediffSet.GetFirstHediffOfDef(hediffDef, false);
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

				MilesMote.ThrowTextKey(killer, "Miles_WarCalamity_Triggered", MoteColor, 2f);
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

				Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(hediffDef, false);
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
