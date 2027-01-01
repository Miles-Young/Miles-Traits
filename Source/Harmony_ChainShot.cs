using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using Verse;

namespace MilesTraits
{
	// Data-driven config for the "fire again immediately" passive (Chain Shot / Torrent etc.).
	// Declared on TraitDef.modExtensions. Defaults preserve the original Chain Shot behavior.
	public class ChainShotExtension : DefModExtension
	{
		public float chance = 0.13f;
		public string messageKey = "Miles_ChainShot_Triggered";
		public float moteR = 0.702f;
		public float moteG = 0.533f;
		public float moteB = 1f;
	}

	internal static class MilesChainShotUtility
	{
		private static List<TraitDef> cached;

		internal static List<TraitDef> GetTraits()
		{
			if (cached == null)
			{
				cached = new List<TraitDef>();
				List<TraitDef> defs = DefDatabase<TraitDef>.AllDefsListForReading;
				for (int i = 0; i < defs.Count; i++)
				{
					TraitDef def = defs[i];
					if (def != null && def.GetModExtension<ChainShotExtension>() != null)
						cached.Add(def);
				}
			}
			return cached;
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

			List<TraitDef> traits = MilesChainShotUtility.GetTraits();
			ChainShotExtension ext = null;
			for (int i = 0; i < traits.Count; i++)
			{
				TraitDef traitDef = traits[i];
				if (traitDef == null || !pawn.story.traits.HasTrait(traitDef))
					continue;

				ChainShotExtension candidate = traitDef.GetModExtension<ChainShotExtension>();
				if (candidate == null || candidate.chance <= 0f)
					continue;

				ext = candidate;
				break;
			}

			if (ext == null)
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
						ext.messageKey.Translate().ToString(),
						new UnityEngine.Color(ext.moteR, ext.moteG, ext.moteB), 2f);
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
