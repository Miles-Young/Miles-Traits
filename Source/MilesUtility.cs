using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MilesTraits
{
	// The single place where this mod resolves Def references.
	// Every lookup happens lazily (on first use, i.e. after Def loading has finished) and is
	// cached afterwards, so no Def is ever queried from a Def constructor or a static initializer.
	// Missing Defs are not cached, so a later lookup can still succeed.
	internal static class MilesDefCache
	{
		private static readonly Dictionary<Type, Dictionary<string, object>> caches = new Dictionary<Type, Dictionary<string, object>>();
		private static readonly Dictionary<Type, List<TraitDef>> traitExtensionCaches = new Dictionary<Type, List<TraitDef>>();

		internal static T Get<T>(string defName) where T : Def
		{
			if (string.IsNullOrEmpty(defName))
				return null;

			Dictionary<string, object> byName;
			if (!caches.TryGetValue(typeof(T), out byName))
			{
				byName = new Dictionary<string, object>();
				caches[typeof(T)] = byName;
			}

			object cached;
			if (byName.TryGetValue(defName, out cached))
				return (T)cached;

			T def = DefDatabase<T>.GetNamedSilentFail(defName);
			if (def != null)
				byName[defName] = def;

			return def;
		}

		// All traits that carry a mod extension of the given type. Used by the data driven
		// passives, so a new passive only has to declare its extension in XML.
		internal static List<TraitDef> GetTraitsWithExtension<T>() where T : DefModExtension
		{
			List<TraitDef> cached;
			if (traitExtensionCaches.TryGetValue(typeof(T), out cached))
				return cached;

			cached = new List<TraitDef>();
			List<TraitDef> defs = DefDatabase<TraitDef>.AllDefsListForReading;
			for (int i = 0; i < defs.Count; i++)
			{
				TraitDef def = defs[i];
				if (def != null && def.GetModExtension<T>() != null)
					cached.Add(def);
			}

			traitExtensionCaches[typeof(T)] = cached;
			return cached;
		}
	}

	internal static class MilesTraitUtil
	{
		// TraitSet.HasTrait in RimWorld 1.7 already treats a suppressed trait as absent, which
		// matches the native StatWorker behaviour of skipping the stat modifiers of suppressed
		// traits. Use this single helper everywhere a trait-owned effect is checked.
		internal static bool HasTrait(Pawn pawn, TraitDef traitDef)
		{
			if (pawn == null || traitDef == null || pawn.story == null || pawn.story.traits == null)
				return false;

			return pawn.story.traits.HasTrait(traitDef);
		}

		// True when the pawn holds the trait at all, even while the trait is currently suppressed.
		// Cleanup logic uses this so that accumulated state (e.g. stacks) is not thrown away just
		// because the trait is temporarily suppressed.
		internal static bool HoldsTrait(Pawn pawn, TraitDef traitDef)
		{
			if (pawn == null || traitDef == null || pawn.story == null || pawn.story.traits == null)
				return false;

			List<Trait> traits = pawn.story.traits.allTraits;
			if (traits == null)
				return false;

			for (int i = 0; i < traits.Count; i++)
			{
				Trait trait = traits[i];
				if (trait != null && trait.def == traitDef)
					return true;
			}

			return false;
		}
	}

	internal static class MilesMote
	{
		// Single entry point for the floating combat text this mod shows.
		// The pawn must be on a map: DrawPos is only meaningful there.
		internal static void ThrowText(Pawn pawn, string text, Color color, float size = 2f)
		{
			if (pawn == null || !pawn.Spawned || pawn.Map == null)
				return;

			MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, text, color, size);
		}

		internal static void ThrowTextKey(Pawn pawn, string key, Color color, float size = 2f)
		{
			if (string.IsNullOrEmpty(key))
				return;

			ThrowText(pawn, key.Translate().ToString(), color, size);
		}
	}
}
