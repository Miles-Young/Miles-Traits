using HarmonyLib;
using RimWorld;
using System;
using Verse;

namespace MilesTraits
{
	// Data-driven config for Chain Shot passive, declared on Miles_A_ChainShot.modExtensions.
	public class ChainShotExtension : DefModExtension
	{
		public float chance = 0.13f;
	}

	internal static class MilesChainShotDefs
	{
		private const string TraitName = "Miles_A_ChainShot";

		private static TraitDef trait;
		private static bool traitResolved;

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
	}

	// RimWorld 1.7: Verb.TryCastNextBurstShot() fires one shot and, when the burst/action is
	// finished, sets state back to Idle. Postfix detects "action finished" (state == Idle)
	// so it rolls once per fire action (including burst weapons, not once per pellet).
	// On success it forces an immediate extra fire action with no warmup via WarmupComplete().
	// Chaining is allowed (the extra action will roll again when it finishes) up to MaxChain.
	[HarmonyPatch(typeof(Verb), "TryCastNextBurstShot")]
	internal static class Patch_ChainShot
	{
		[ThreadStatic]
		private static int chainDepth;

		private const int MaxChain = 20;

		private static void Postfix(Verb __instance)
		{
			if (chainDepth >= MaxChain)
				return;

			Verb verb = __instance;
			// Only roll when the fire action has finished (single shot done or burst ended).
			if (verb == null || verb.state != VerbState.Idle)
				return;

			if (!verb.CasterIsPawn)
				return;

			Pawn pawn = verb.CasterPawn;
			if (pawn == null || pawn.Dead || pawn.story == null || pawn.story.traits == null)
				return;

			// Only ranged weapon verbs held by a pawn ("持枪小人远程武器 verb").
			if (verb.EquipmentSource == null)
				return;
			if (verb.IsMeleeAttack)
				return;
			VerbProperties props = verb.verbProps;
			if (props == null || !props.Ranged)
				return;

			TraitDef traitDef = MilesChainShotDefs.Trait;
			if (traitDef == null || !pawn.story.traits.HasTrait(traitDef))
				return;

			ChainShotExtension ext = traitDef.GetModExtension<ChainShotExtension>();
			if (ext == null || ext.chance <= 0f)
				return;

			if (!Rand.Chance(ext.chance))
				return;

			if (!CanFireNow(verb, pawn))
				return;

			chainDepth++;
			try
			{
				if (pawn.Spawned && pawn.Map != null)
				{
					MoteMaker.ThrowText(pawn.DrawPos, pawn.Map,
						"Miles_ChainShot_Triggered".Translate().ToString(),
						new UnityEngine.Color(0.702f, 0.533f, 1f), 2f);
				}

				// Immediate extra fire action: no warmup, normal shot resolution.
				verb.WarmupComplete();
			}
			catch (Exception ex)
			{
				Log.ErrorOnce("[Miles' Traits] ChainShot postfix failed: " + ex, 0x6C4A2D11);
			}
			finally
			{
				chainDepth--;
			}
		}

		private static bool CanFireNow(Verb verb, Pawn pawn)
		{
			if (verb == null || pawn == null || pawn.Dead || !pawn.Spawned)
				return false;
			if (verb.Caster == null || !verb.Caster.Spawned)
				return false;
			if (verb.state == VerbState.Bursting)
				return false;
			if (!verb.Available())
				return false;
			LocalTargetInfo target = verb.CurrentTarget;
			if (!target.IsValid)
				return false;
			if (!verb.CanHitTarget(target))
				return false;
			return true;
		}
	}
}
