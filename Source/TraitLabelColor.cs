using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace MilesTraits
{
	// Data-driven config for the animated trait label color, declared on the TraitDef's
	// modExtensions. The base color is not configured here: it is taken from the color tag
	// already present in the label, so the animation never fights a second color definition.
	//
	// mode:
	//   "pulse" - the label breathes between a darker and a brighter version of its own color
	//   "hue"   - the hue of the label rotates over time
	//
	// clock:
	//   "game"     - the animation follows the game clock and freezes while the game is paused
	//   "realtime" - the animation follows the wall clock and keeps running while paused
	public class TraitLabelColorExtension : DefModExtension
	{
		public string mode = "pulse";
		public string clock = "game";
		public float period = 3f;
		public float amplitude = 0.35f;
		public float hueDegreesPerCycle = 60f;
	}

	// Rewrites the color tag inside a trait label so the label color can change over time.
	// Unity rich text color tags are static, so the only way to animate them is to rebuild the
	// label string whenever it is requested.
	//
	// Performance (this code runs while the UI draws trait names):
	//   - the animation phase is quantized to a fixed number of steps per cycle, so only a
	//     bounded number of distinct strings ever exists and a new string is built only when
	//     the visible color actually changes (a few times per second, not every frame);
	//   - the sine wave comes from a precomputed table, so no trigonometry per call;
	//   - a label that already carries an animated color is recognized by its color value and
	//     returned unchanged, which keeps the rewrite idempotent and stops the caches from
	//     growing with every animated string.
	internal static class MilesTraitLabelColorUtility
	{
		private const string ColorTagStart = "<color=#";
		private const int HexLength = 6;

		// Discrete steps per color cycle. The animation only ever produces this many distinct
		// colors, which bounds both the cache size and the number of string rebuilds.
		private const int StepsPerCycle = 64;

		// Precomputed sine wave, one entry per step of a cycle.
		private static readonly float[] waveTable = BuildWaveTable();

		private static float[] BuildWaveTable()
		{
			float[] table = new float[StepsPerCycle];
			for (int i = 0; i < StepsPerCycle; i++)
			{
				double angle = (double)i / StepsPerCycle * Math.PI * 2.0;
				table[i] = (float)((Math.Sin(angle) + 1.0) * 0.5);
			}
			return table;
		}

		// One entry per label of a trait: the rebuilt strings, keyed by the animation step.
		private sealed class LabelEntry
		{
			public readonly Dictionary<int, string> byStep = new Dictionary<int, string>();
			public int lastStep = int.MinValue;
			public string lastText;
		}

		// Per trait: the animation config (null when the trait does not animate), the original
		// colors of the trait's labels, and the rebuilt labels.
		private sealed class TraitCache
		{
			public TraitLabelColorExtension extension;
			public bool extensionResolved;
			public bool announced;
			public string[] baseHexes;
			public readonly Dictionary<string, LabelEntry> labels = new Dictionary<string, LabelEntry>();
		}

		private static readonly Dictionary<TraitDef, TraitCache> caches = new Dictionary<TraitDef, TraitCache>();

		// TraitDegreeData instances are the very objects stored in TraitDef.degreeDatas
		// (Trait.CurrentData -> TraitDef.DataAtDegree -> degreeDatas[degree]), so the owning
		// TraitDef can be looked up once and cached.
		private static Dictionary<TraitDegreeData, TraitDef> ownerCache;
		private static int ownerCacheBuilds;

		// One entry memo, so the common case (the same trait asked for again) avoids the
		// dictionary lookup entirely.
		private static TraitDegreeData lastData;
		private static TraitDef lastOwner;

		internal static TraitDef GetOwner(TraitDegreeData data)
		{
			if (data == null)
				return null;

			if (ReferenceEquals(data, lastData) && lastOwner != null)
				return lastOwner;

			TraitDef owner;
			if (ownerCache != null && ownerCache.TryGetValue(data, out owner))
			{
				lastData = data;
				lastOwner = owner;
				return owner;
			}

			// Miss: the map may have been built while the defs were still loading, so rebuild it.
			// The rebuild is limited so a permanently unresolvable data cannot rebuild forever.
			if (ownerCacheBuilds < 2)
			{
				BuildOwnerCache();
				if (ownerCache.TryGetValue(data, out owner))
				{
					lastData = data;
					lastOwner = owner;
					return owner;
				}
			}

			return null;
		}

		private static void BuildOwnerCache()
		{
			ownerCacheBuilds++;
			ownerCache = new Dictionary<TraitDegreeData, TraitDef>();

			List<TraitDef> defs = DefDatabase<TraitDef>.AllDefsListForReading;
			for (int i = 0; i < defs.Count; i++)
			{
				TraitDef def = defs[i];
				if (def == null || def.degreeDatas == null)
					continue;

				for (int j = 0; j < def.degreeDatas.Count; j++)
				{
					TraitDegreeData degreeData = def.degreeDatas[j];
					if (degreeData == null)
						continue;
					if (!ownerCache.ContainsKey(degreeData))
						ownerCache.Add(degreeData, def);
				}
			}
		}

		// Returns the label with its color tag replaced, or null when the trait does not animate.
		internal static string Build(TraitDef traitDef, string label)
		{
			if (traitDef == null || string.IsNullOrEmpty(label))
				return null;

			TraitCache cache;
			if (!caches.TryGetValue(traitDef, out cache))
			{
				cache = new TraitCache();
				caches[traitDef] = cache;
			}

			if (!cache.extensionResolved)
			{
				cache.extension = traitDef.GetModExtension<TraitLabelColorExtension>();
				cache.extensionResolved = true;
			}

			TraitLabelColorExtension ext = cache.extension;
			if (ext == null)
				return null;

			if (!cache.announced)
			{
				cache.announced = true;
				Log.Message("[Miles' Traits] Trait label color active: " + traitDef.defName + " (mode=" + ext.mode + ", clock=" + ext.clock + ")");
			}

			if (cache.baseHexes == null)
				cache.baseHexes = CollectBaseHexes(traitDef);

			// Locate the color tag without allocating.
			int tagIndex = label.IndexOf(ColorTagStart, StringComparison.Ordinal);
			if (tagIndex < 0)
				return label;

			int hexStart = tagIndex + ColorTagStart.Length;
			if (hexStart + HexLength > label.Length)
				return label;

			// A label that already carries an animated color is left alone. That keeps the
			// rewrite idempotent, so the fallback patch below cannot double the effect, and it
			// keeps the caches from filling up with animated strings.
			if (!IsBaseHex(cache.baseHexes, label, hexStart))
				return label;

			LabelEntry entry;
			if (!cache.labels.TryGetValue(label, out entry))
			{
				entry = new LabelEntry();
				cache.labels.Add(label, entry);
			}

			// The clock is only read for traits that actually animate.
			int step = ComputeStep(ext);
			if (entry.lastStep == step)
				return entry.lastText;

			string text;
			if (!entry.byStep.TryGetValue(step, out text))
			{
				text = Rebuild(label, ext, hexStart, step);
				entry.byStep[step] = text;
			}

			entry.lastStep = step;
			entry.lastText = text;
			return text;
		}

		// The animation step: an index into the wave table. It only changes a few times per
		// second, which keeps the number of distinct strings bounded.
		private static int ComputeStep(TraitLabelColorExtension ext)
		{
			// Seconds since the animation started. The game clock freezes while the game is
			// paused; the realtime clock does not. When there is no game at all (main menu,
			// character editor) only the realtime clock is available.
			float seconds;
			string clock = ext.clock;
			if (clock == "realtime")
				seconds = MilesTraitLabelColorClock.Realtime;
			else
			{
				int tick = MilesTraitLabelColorClock.GameTick;
				seconds = tick >= 0 ? tick / 60f : MilesTraitLabelColorClock.Realtime;
			}

			float period = ext.period > 0.01f ? ext.period : 3f;

			double phase = seconds / period;
			phase -= Math.Floor(phase);
			phase *= StepsPerCycle;

			int index = (int)phase;
			if (index < 0)
				index = 0;
			if (index >= StepsPerCycle)
				index = StepsPerCycle - 1;

			if (ext.mode == "hue")
			{
				float degreesPerStep = ext.hueDegreesPerCycle != 0f ? ext.hueDegreesPerCycle : 60f;
				// One step per 5 degrees of hue.
				return (int)Math.Round(phase / StepsPerCycle * degreesPerStep / 5f);
			}

			return index;
		}

		private static string Rebuild(string label, TraitLabelColorExtension ext, int hexStart, int step)
		{
			Color baseColor;
			if (!TryParseHex(label, hexStart, out baseColor))
				return label;

			Color animated;
			if (ext.mode == "hue")
			{
				float degrees = step * 5f;
				animated = RotateHue(baseColor, degrees);
			}
			else
			{
				float wave = waveTable[step];
				float amplitude = ext.amplitude;
				if (amplitude < 0f)
					amplitude = 0f;
				if (amplitude > 1f)
					amplitude = 1f;

				float amount = amplitude * (wave * 2f - 1f);
				animated = ScaleBrightness(baseColor, amount);
			}

			string newHex = ToHex(animated);
			if (string.CompareOrdinal(label, hexStart, newHex, 0, HexLength) == 0)
				return label;

			// Only the six hex digits are replaced, so the string length does not change and
			// the text measurement (CalcSize) stays exactly as expensive as before.
			return string.Concat(label.Substring(0, hexStart), newHex, label.Substring(hexStart + HexLength));
		}

		// The colors the trait's own labels use. They are the values the animation starts from,
		// and they also tell an already animated label apart from an original one.
		private static string[] CollectBaseHexes(TraitDef traitDef)
		{
			List<string> hexes = new List<string>();

			List<TraitDegreeData> degreeDatas = traitDef.degreeDatas;
			if (degreeDatas != null)
			{
				for (int i = 0; i < degreeDatas.Count; i++)
				{
					TraitDegreeData degreeData = degreeDatas[i];
					if (degreeData == null)
						continue;

					AddHexes(hexes, degreeData.label);
					AddHexes(hexes, degreeData.labelMale);
					AddHexes(hexes, degreeData.labelFemale);
				}
			}

			return hexes.ToArray();
		}

		private static void AddHexes(List<string> hexes, string text)
		{
			if (string.IsNullOrEmpty(text))
				return;

			int start = 0;
			while (true)
			{
				int tagIndex = text.IndexOf(ColorTagStart, start, StringComparison.Ordinal);
				if (tagIndex < 0)
					return;

				int hexStart = tagIndex + ColorTagStart.Length;
				if (hexStart + HexLength > text.Length)
					return;

				string hex = text.Substring(hexStart, HexLength);
				if (!hexes.Contains(hex))
					hexes.Add(hex);
				start = hexStart + HexLength;
			}
		}

		// Compares the six hex digits at the given position against the trait's base colors
		// without allocating a string.
		private static bool IsBaseHex(string[] baseHexes, string label, int hexStart)
		{
			for (int i = 0; i < baseHexes.Length; i++)
			{
				if (string.CompareOrdinal(label, hexStart, baseHexes[i], 0, HexLength) == 0)
					return true;
			}
			return false;
		}

		private static bool TryParseHex(string text, int hexStart, out Color color)
		{
			color = Color.white;

			int r = HexValue(text, hexStart);
			int g = HexValue(text, hexStart + 2);
			int b = HexValue(text, hexStart + 4);
			if (r < 0 || g < 0 || b < 0)
				return false;

			color = new Color(r / 255f, g / 255f, b / 255f, 1f);
			return true;
		}

		// Reads two hex digits at the given position without allocating.
		private static int HexValue(string text, int start)
		{
			if (start + 2 > text.Length)
				return -1;

			int value = 0;
			for (int i = 0; i < 2; i++)
			{
				char c = text[start + i];
				int digit;
				if (c >= '0' && c <= '9')
					digit = c - '0';
				else if (c >= 'A' && c <= 'F')
					digit = c - 'A' + 10;
				else if (c >= 'a' && c <= 'f')
					digit = c - 'a' + 10;
				else
					return -1;

				value = (value << 4) | digit;
			}

			return value;
		}

		// Scales the color between a dark and a bright version of itself. Scaling the channels
		// directly barely changes a saturated color like #FF4D4D (the red channel is already at
		// 255 and gets clamped), so the dark end mixes towards black and the bright end towards
		// white instead. That keeps the whole swing visible.
		private static Color ScaleBrightness(Color color, float amount)
		{
			amount = Mathf.Clamp(amount, -1f, 1f);

			if (amount >= 0f)
			{
				// Bright end: mix towards white.
				float t = amount;
				return new Color(
					Mathf.Lerp(color.r, 1f, t),
					Mathf.Lerp(color.g, 1f, t),
					Mathf.Lerp(color.b, 1f, t),
					color.a);
			}

			// Dark end: mix towards black.
			float k = -amount;
			return new Color(
				Mathf.Lerp(color.r, 0f, k),
				Mathf.Lerp(color.g, 0f, k),
				Mathf.Lerp(color.b, 0f, k),
				color.a);
		}

		// Rotates the hue of a color while keeping its saturation and value.
		private static Color RotateHue(Color color, float degrees)
		{
			float hue;
			float saturation;
			float value;
			Color.RGBToHSV(color, out hue, out saturation, out value);

			hue = (hue + degrees / 360f) % 1f;
			if (hue < 0f)
				hue += 1f;

			return Color.HSVToRGB(hue, saturation, value);
		}

		private static string ToHex(Color color)
		{
			int r = Mathf.Clamp(Mathf.RoundToInt(color.r * 255f), 0, 255);
			int g = Mathf.Clamp(Mathf.RoundToInt(color.g * 255f), 0, 255);
			int b = Mathf.Clamp(Mathf.RoundToInt(color.b * 255f), 0, 255);
			return r.ToString("X2") + g.ToString("X2") + b.ToString("X2");
		}
	}

	// RimWorld 1.7: every UI that shows a trait name ends up reading
	// TraitDegreeData.GetLabelFor(gender) or TraitDegreeData.GetLabelCapFor(gender)
	// (through Trait.Label / Trait.LabelCap). Those are ordinary methods, which Harmony patches
	// reliably - unlike the tiny property getters, which the JIT may inline and which Harmony
	// 3.0 refuses to patch in some cases.
	//
	// clock:
	//   game tick - the animation freezes while the game is paused
	//   realtime  - the animation keeps running while the game is paused
	internal static class MilesTraitLabelColorClock
	{
		// The TickManager of the running game. It is created together with the Game, so it
		// stays valid as long as the Game does.
		private static Verse.Game cachedGame;
		private static TickManager cachedTickManager;

		// The game clock: -1 when there is no game (main menu, character editor).
		//
		// Verse.Find.TickManager is `Current.Game.tickManager` without a null check, and
		// Verse.Current.gameInt is null whenever no game is running. Calling it there would
		// throw a NullReferenceException on every single call, and throwing exceptions in a
		// draw path is expensive. The game is therefore looked up first (a plain static field
		// read) and the TickManager is only touched once a game actually exists.
		internal static int GameTick
		{
			get
			{
				try
				{
					Verse.Game game = Verse.Current.Game;
					if (game == null)
						return -1;

					if (!ReferenceEquals(game, cachedGame))
					{
						cachedGame = game;
						cachedTickManager = null;
					}

					TickManager tickManager = cachedTickManager;
					if (tickManager == null)
					{
						tickManager = Find.TickManager;
						if (tickManager == null)
							return -1;

						cachedTickManager = tickManager;
					}

					return tickManager.TicksGame;
				}
				catch (Exception)
				{
					return -1;
				}
			}
		}

		// The wall clock: it keeps running while the game is paused.
		internal static float Realtime
		{
			get
			{
				try
				{
					return Time.realtimeSinceStartup;
				}
				catch (Exception)
				{
					return 0f;
				}
			}
		}
	}

	internal static class MilesTraitLabelColorPatch
	{
		// Shared body of all patches. Rewriting the string here keeps the text and the
		// calculated width in sync, because both use the very same string.
		internal static void Rebuild(TraitDef traitDef, ref string result)
		{
			try
			{
				if (traitDef == null || string.IsNullOrEmpty(result))
					return;

				string rebuilt = MilesTraitLabelColorUtility.Build(traitDef, result);
				if (rebuilt != null)
					result = rebuilt;
			}
			catch (Exception ex)
			{
				Log.ErrorOnce("[Miles' Traits] Trait label color patch failed: " + ex, 0x6C4A2D14);
			}
		}

		internal static void Rebuild(TraitDegreeData data, ref string result)
		{
			if (data == null || string.IsNullOrEmpty(result))
				return;

			TraitDef traitDef = MilesTraitLabelColorUtility.GetOwner(data);
			if (traitDef == null)
				return;

			Rebuild(traitDef, ref result);
		}
	}

	// Leaf of the label chain: Trait.Label -> TraitDegreeData.GetLabelFor(pawn) -> GetLabelFor(gender).
	// Patching the leaf matters because the small property getters above it can be inlined by
	// the JIT, which would silently bypass a patch on them.
	[HarmonyPatch(typeof(TraitDegreeData), "GetLabelFor", new[] { typeof(Gender) })]
	internal static class Patch_TraitDegreeDataGetLabelFor
	{
		private static void Postfix(TraitDegreeData __instance, ref string __result)
		{
			MilesTraitLabelColorPatch.Rebuild(__instance, ref __result);
		}
	}

	// Trait.LabelCap -> TraitDegreeData.GetLabelCapFor(pawn) -> GetLabelCapFor(gender)
	[HarmonyPatch(typeof(TraitDegreeData), "GetLabelCapFor", new[] { typeof(Gender) })]
	internal static class Patch_TraitDegreeDataGetLabelCapFor
	{
		private static void Postfix(TraitDegreeData __instance, ref string __result)
		{
			MilesTraitLabelColorPatch.Rebuild(__instance, ref __result);
		}
	}

	// Fallback layer: the Trait level getters. They carry the trait definition directly, so
	// they work even if the leaf above is not reached.
	[HarmonyPatch(typeof(Trait), "get_Label")]
	internal static class Patch_TraitLabel
	{
		private static void Postfix(Trait __instance, ref string __result)
		{
			MilesTraitLabelColorPatch.Rebuild(__instance != null ? __instance.def : null, ref __result);
		}
	}

	[HarmonyPatch(typeof(Trait), "get_LabelCap")]
	internal static class Patch_TraitLabelCap
	{
		private static void Postfix(Trait __instance, ref string __result)
		{
			MilesTraitLabelColorPatch.Rebuild(__instance != null ? __instance.def : null, ref __result);
		}
	}
}
