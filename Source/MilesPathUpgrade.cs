using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using MilesTraits;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

// Note: the XML-referenced classes below (CompProperties_MilesPathUpgrade,
// CompAbility_MilesPathUpgrade, Command_MilesPathUpgrade, MilesPathUpgradeStage) stay in the
// global namespace so <li Class="..."> and <gizmoClass>...</gizmoClass> resolve them by plain name.
// Same convention as the other ability comps in this mod.

public class MilesPathUpgradeStage
{
	// Target trait to grant when advancing into this stage. Resolved by the XML Def cross-ref loader.
	public TraitDef trait;

	// Display rank number (Physician Path: 9 -> 8 -> 7, smaller number means higher rank).
	public int rank;

	// Degree of the TraitDef to instantiate (all current Path rank TraitDefs use degree 0).
	public int degree;
}

public class CompProperties_MilesPathUpgrade : AbilityCompProperties
{
	// Ordered from lowest rank (chain start, e.g. rank 9) to highest rank (chain peak, e.g. rank 7).
	public List<MilesPathUpgradeStage> chain = new List<MilesPathUpgradeStage>();

	// Optional Core Def references resolved by the XML loader (null-safe in code).
	public SoundDef upgradeSound;
	public FleckDef upgradeFleck;
	public float fleckScale = 2.5f;

	public CompProperties_MilesPathUpgrade()
	{
		compClass = typeof(CompAbility_MilesPathUpgrade);
	}
}

// Data carrier / gizmo-disable hook for the chain. All button interaction is handled by
// Command_MilesPathUpgrade so no job, warmup or target selection is started.
public class CompAbility_MilesPathUpgrade : AbilityComp
{
	private CompProperties_MilesPathUpgrade PathProps => props as CompProperties_MilesPathUpgrade;

	public override bool GizmoDisabled(out string reason)
	{
		if (base.GizmoDisabled(out reason))
			return true;

		string pathReason;
		if (!MilesPathUpgradeLogic.CanUpgrade(parent != null ? parent.pawn : null, PathProps, out pathReason))
		{
			reason = pathReason;
			return true;
		}

		return false;
	}
}

public class Command_MilesPathUpgrade : Command_Ability
{
	public Command_MilesPathUpgrade(Ability ability, Pawn pawn) : base(ability, pawn)
	{
	}

	private Ability BoundAbility => Ability;

	private CompProperties_MilesPathUpgrade PathProps => MilesPathUpgradeLogic.GetProps(BoundAbility != null ? BoundAbility.def : null);

	public override string Label => MilesPathUpgradeLogic.GetLabel();

	public override string TopRightLabel => MilesPathUpgradeLogic.GetTopRightLabel(BoundAbility != null ? BoundAbility.pawn : null, PathProps);

	public override string Tooltip => MilesPathUpgradeLogic.GetTooltip(BoundAbility != null ? BoundAbility.pawn : null, PathProps);

	protected override void DisabledCheck()
	{
		base.DisabledCheck();
		if (disabled)
			return;

		string reason;
		if (!MilesPathUpgradeLogic.CanUpgrade(BoundAbility != null ? BoundAbility.pawn : null, PathProps, out reason))
			DisableWithReason(reason);
	}

	public override void ProcessInput(Event ev)
	{
		Pawn pawn = BoundAbility != null ? BoundAbility.pawn : null;
		AbilityDef abilityDef = BoundAbility != null ? BoundAbility.def : null;
		CompProperties_MilesPathUpgrade props = PathProps;

		// Handle clicks directly instead of queuing a vanilla cast job: upgrading is an instant
		// out-of-combat progression action confirmed through a dialog.
		string reason;
		if (!MilesPathUpgradeLogic.CanUpgrade(pawn, props, out reason))
		{
			if (!string.IsNullOrEmpty(reason))
				Messages.Message(reason, MessageTypeDefOf.RejectInput, false);
			return;
		}

		SoundStarter.PlayOneShotOnCamera(SoundDefOf.Tick_Tiny, pawn.Map);
		MilesPathUpgradeLogic.OpenConfirmDialog(pawn, abilityDef, props);
	}
}

internal static class MilesPathUpgradeLogic
{
	// The gizmo's disabled state, its top-right label and its tooltip are all queried while the UI
	// draws them, i.e. once per frame. Rebuilding them means walking the pawn's traits and
	// formatting several strings every frame, so the result is cached per pawn and refreshed at
	// most once per second. The action path (ExecuteUpgrade) forces a refresh, so a stale cache
	// can never let a player jump two ranks at once.
	private const int UiCacheDurationTicks = 60;

	private class UiCache
	{
		public int stampTick = int.MinValue;
		public int currentIndex = -1;
		public readonly List<Trait> heldTraits = new List<Trait>();
		public bool chainValid;
		public bool canUpgrade;
		public string upgradeReason;
		public string topRightLabel;
		public string tooltip;
	}

	// ConditionalWeakTable so dead pawns are not kept alive by the cache.
	private static readonly ConditionalWeakTable<Pawn, UiCache> uiCaches = new ConditionalWeakTable<Pawn, UiCache>();

	private static UiCache CreateUiCache(Pawn pawn)
	{
		return new UiCache();
	}

	private static UiCache GetUiCache(Pawn pawn, CompProperties_MilesPathUpgrade props, bool forceRefresh)
	{
		if (pawn == null)
			return null;

		UiCache cache = uiCaches.GetValue(pawn, CreateUiCache);

		int tick = Find.TickManager != null ? Find.TickManager.TicksGame : int.MinValue;
		if (!forceRefresh)
		{
			if (cache.stampTick == tick)
				return cache;
			if (tick != int.MinValue && cache.stampTick != int.MinValue && tick - cache.stampTick < UiCacheDurationTicks)
				return cache;
		}

		cache.stampTick = tick;
		Refresh(pawn, props, cache);
		return cache;
	}

	private static void Refresh(Pawn pawn, CompProperties_MilesPathUpgrade props, UiCache cache)
	{
		cache.currentIndex = -1;
		cache.heldTraits.Clear();
		cache.chainValid = TryGetChainState(pawn, props, out cache.currentIndex, cache.heldTraits);

		cache.canUpgrade = false;
		cache.upgradeReason = null;

		if (props == null || props.chain == null || props.chain.Count == 0)
		{
			cache.upgradeReason = "Miles_PathUpgrade_InvalidChain".Translate().ToString();
		}
		else if (!cache.chainValid)
		{
			cache.upgradeReason = "Miles_PathUpgrade_NoChainTrait".Translate().ToString();
		}
		else if (cache.currentIndex >= props.chain.Count - 1)
		{
			MilesPathUpgradeStage currentStage = props.chain[cache.currentIndex];
			int peakRank = currentStage != null ? currentStage.rank : 0;
			cache.upgradeReason = string.Format("Miles_PathUpgrade_MaxRank".Translate().ToString(), FormatRank(peakRank));
		}
		else
		{
			MilesPathUpgradeStage nextStage = props.chain[cache.currentIndex + 1];
			if (nextStage == null || nextStage.trait == null)
				cache.upgradeReason = "Miles_PathUpgrade_InvalidChain".Translate().ToString();
			else
				cache.canUpgrade = true;
		}

		cache.topRightLabel = BuildTopRightLabel(props, cache);
		cache.tooltip = BuildTooltip(props, cache);
	}

	internal static CompProperties_MilesPathUpgrade GetProps(AbilityDef abilityDef)
	{
		if (abilityDef == null || abilityDef.comps == null)
			return null;

		for (int i = 0; i < abilityDef.comps.Count; i++)
		{
			CompProperties_MilesPathUpgrade typed = abilityDef.comps[i] as CompProperties_MilesPathUpgrade;
			if (typed != null)
				return typed;
		}

		return null;
	}

	internal static string GetLabel()
	{
		return "Miles_PathUpgrade_Label".Translate().ToString();
	}

	private static string FormatRank(int rank)
	{
		return string.Format("Miles_PathUpgrade_RankFormat".Translate().ToString(), rank);
	}

	// Returns true when at least one trait from the chain is currently held.
	// currentIndex is the furthest advanced stage held (chain is ordered start -> peak).
	// Fills the caller supplied list so the cached list can be reused without allocating.
	private static bool TryGetChainState(Pawn pawn, CompProperties_MilesPathUpgrade props, out int currentIndex, List<Trait> heldTraits)
	{
		currentIndex = -1;
		heldTraits.Clear();

		if (pawn == null || pawn.story == null || pawn.story.traits == null || props == null || props.chain == null)
			return false;

		List<Trait> allTraits = pawn.story.traits.allTraits;
		if (allTraits == null)
			return false;

		for (int i = 0; i < allTraits.Count; i++)
		{
			Trait t = allTraits[i];
			if (t == null || t.def == null)
				continue;

			int idx = FindStageIndex(props, t.def);
			if (idx < 0)
				continue;

			heldTraits.Add(t);
			if (idx > currentIndex)
				currentIndex = idx;
		}

		return heldTraits.Count > 0;
	}

	private static int FindStageIndex(CompProperties_MilesPathUpgrade props, TraitDef def)
	{
		if (props == null || props.chain == null || def == null)
			return -1;

		for (int i = 0; i < props.chain.Count; i++)
		{
			MilesPathUpgradeStage stage = props.chain[i];
			if (stage != null && stage.trait == def)
				return i;
		}

		return -1;
	}

	internal static bool CanUpgrade(Pawn pawn, CompProperties_MilesPathUpgrade props, out string reason)
	{
		reason = null;

		UiCache cache = GetUiCache(pawn, props, false);
		if (cache == null)
			return false;

		reason = cache.upgradeReason;
		return cache.canUpgrade;
	}

	internal static string GetTopRightLabel(Pawn pawn, CompProperties_MilesPathUpgrade props)
	{
		UiCache cache = GetUiCache(pawn, props, false);
		return cache != null ? cache.topRightLabel : null;
	}

	internal static string GetTooltip(Pawn pawn, CompProperties_MilesPathUpgrade props)
	{
		UiCache cache = GetUiCache(pawn, props, false);
		return cache != null ? cache.tooltip : null;
	}

	private static string BuildTopRightLabel(CompProperties_MilesPathUpgrade props, UiCache cache)
	{
		if (props == null || props.chain == null || cache.currentIndex < 0 || cache.currentIndex >= props.chain.Count - 1)
			return null;

		MilesPathUpgradeStage cur = props.chain[cache.currentIndex];
		MilesPathUpgradeStage next = props.chain[cache.currentIndex + 1];
		if (cur == null || next == null)
			return null;

		return string.Format("Miles_PathUpgrade_TopRightFormat".Translate().ToString(), cur.rank, next.rank);
	}

	private static string BuildTooltip(CompProperties_MilesPathUpgrade props, UiCache cache)
	{
		StringBuilder sb = new StringBuilder();

		if (props == null || props.chain == null || props.chain.Count == 0)
		{
			sb.AppendLine("Miles_PathUpgrade_InvalidChain".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		if (!cache.chainValid)
		{
			sb.AppendLine("Miles_PathUpgrade_NoChainTrait".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		MilesPathUpgradeStage cur = cache.currentIndex >= 0 && cache.currentIndex < props.chain.Count ? props.chain[cache.currentIndex] : null;
		if (cur == null)
		{
			sb.AppendLine("Miles_PathUpgrade_InvalidChain".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		sb.AppendLine(string.Format("Miles_PathUpgrade_TooltipCurrent".Translate().ToString(), FormatRank(cur.rank)));

		if (cache.currentIndex >= props.chain.Count - 1)
		{
			sb.AppendLine(string.Format("Miles_PathUpgrade_MaxRank".Translate().ToString(), FormatRank(cur.rank)));
			sb.AppendLine();
			sb.AppendLine("Miles_PathUpgrade_CurrentStatsHeader".Translate().ToString());
			sb.Append(BuildStatBlock(cur.trait, cur.degree));
			return sb.ToString().TrimEnd();
		}

		MilesPathUpgradeStage next = props.chain[cache.currentIndex + 1];
		if (next == null || next.trait == null)
		{
			sb.AppendLine("Miles_PathUpgrade_InvalidChain".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		sb.AppendLine(string.Format("Miles_PathUpgrade_TooltipNext".Translate().ToString(), FormatRank(next.rank)));
		sb.AppendLine();
		sb.AppendLine("Miles_PathUpgrade_CurrentStatsHeader".Translate().ToString());
		sb.Append(BuildStatBlock(cur.trait, cur.degree));
		sb.AppendLine();
		sb.AppendLine();
		sb.AppendLine("Miles_PathUpgrade_NextStatsHeader".Translate().ToString());
		sb.Append(BuildStatBlock(next.trait, next.degree));
		sb.AppendLine();
		sb.AppendLine();
		sb.Append("Miles_PathUpgrade_ReplaceNote".Translate().ToString());
		return sb.ToString();
	}

	private static string BuildStatBlock(TraitDef traitDef, int degree)
	{
		StringBuilder sb = new StringBuilder();
		TraitDegreeData data = traitDef != null ? traitDef.DataAtDegree(degree) : null;

		if (data != null)
		{
			if (data.statOffsets != null)
			{
				for (int i = 0; i < data.statOffsets.Count; i++)
				{
					StatModifier mod = data.statOffsets[i];
					if (mod == null || mod.stat == null)
						continue;

					// Same layout vanilla Trait uses for statOffsets ("    LabelCap Value").
					sb.Append("    ").Append(mod.stat.LabelCap).Append(' ').Append(mod.ValueToStringAsOffset).Append('\n');
				}
			}

			if (data.statFactors != null)
			{
				for (int i = 0; i < data.statFactors.Count; i++)
				{
					StatModifier mod = data.statFactors[i];
					if (mod == null || mod.stat == null)
						continue;

					sb.Append("    ").Append(mod.stat.LabelCap).Append(' ').Append(mod.ToStringAsFactor).Append('\n');
				}
			}
		}

		if (sb.Length == 0)
			sb.Append("    ").Append("Miles_PathUpgrade_None".Translate().ToString()).Append('\n');

		return sb.ToString().TrimEnd('\n');
	}

	internal static void OpenConfirmDialog(Pawn pawn, AbilityDef abilityDef, CompProperties_MilesPathUpgrade props)
	{
		if (pawn == null || props == null || props.chain == null)
			return;

		// Force a fresh read of the chain state: the dialog is not modal over the game.
		UiCache cache = GetUiCache(pawn, props, true);
		if (cache == null || cache.currentIndex < 0 || cache.currentIndex >= props.chain.Count - 1)
			return;

		MilesPathUpgradeStage cur = props.chain[cache.currentIndex];
		MilesPathUpgradeStage next = props.chain[cache.currentIndex + 1];
		if (cur == null || next == null || next.trait == null)
			return;

		StringBuilder body = new StringBuilder();
		body.AppendLine(string.Format("Miles_PathUpgrade_ConfirmPrompt".Translate().ToString(), pawn.LabelShortCap));
		body.AppendLine();
		body.AppendLine(string.Format("Miles_PathUpgrade_TooltipCurrent".Translate().ToString(), FormatRank(cur.rank)));
		body.AppendLine(string.Format("Miles_PathUpgrade_TooltipNext".Translate().ToString(), FormatRank(next.rank)));
		body.AppendLine();
		body.AppendLine("Miles_PathUpgrade_CurrentStatsHeader".Translate().ToString());
		body.Append(BuildStatBlock(cur.trait, cur.degree));
		body.AppendLine();
		body.AppendLine("Miles_PathUpgrade_NextStatsHeader".Translate().ToString());
		body.Append(BuildStatBlock(next.trait, next.degree));
		body.AppendLine();
		body.Append("Miles_PathUpgrade_ReplaceNote".Translate().ToString());

		string title = "Miles_PathUpgrade_ConfirmTitle".Translate().ToString();
		// Re-validate on confirm: the game is not paused for dialogs, and other effects could
		// have changed the pawn's traits in the meantime.
		Action onConfirm = () => ExecuteUpgrade(pawn, abilityDef, props);

		Dialog_MessageBox dialog = Dialog_MessageBox.CreateConfirmation(
			body.ToString(),
			onConfirm,
			false,
			title,
			WindowLayer.Dialog);

		Find.WindowStack.Add(dialog);
	}

	internal static void ExecuteUpgrade(Pawn pawn, AbilityDef abilityDef, CompProperties_MilesPathUpgrade props)
	{
		// Force a refresh here as well: the dialog may have been open for a while.
		UiCache cache = GetUiCache(pawn, props, true);
		if (cache == null)
			return;

		if (!cache.canUpgrade)
		{
			if (!string.IsNullOrEmpty(cache.upgradeReason))
				Messages.Message(cache.upgradeReason, MessageTypeDefOf.RejectInput, false);
			return;
		}

		int currentIndex = cache.currentIndex;
		if (currentIndex < 0 || currentIndex >= props.chain.Count - 1)
			return;

		MilesPathUpgradeStage prevStage = props.chain[currentIndex];
		MilesPathUpgradeStage nextStage = props.chain[currentIndex + 1];
		if (prevStage == null || nextStage == null || nextStage.trait == null)
			return;

		TraitSet traitSet = pawn.story.traits;
		// Remove every chain trait currently held first. Vanilla RemoveTrait also strips the
		// removed degree's abilities (including this upgrade ability), so granting the next
		// rank afterwards cleanly re-establishes it without stale duplicate entries.
		List<Trait> toRemove = new List<Trait>(cache.heldTraits);
		for (int i = 0; i < toRemove.Count; i++)
		{
			Trait t = toRemove[i];
			if (t != null && traitSet.allTraits != null && traitSet.allTraits.Contains(t))
				traitSet.RemoveTrait(t, false);
		}

		traitSet.GainTrait(new Trait(nextStage.trait, nextStage.degree, false), false);

		if (abilityDef != null && pawn.abilities != null)
			pawn.abilities.GainAbility(abilityDef);

		string pawnName = pawn.LabelShortCap;
		string prevRankText = FormatRank(prevStage.rank);
		string nextRankText = FormatRank(nextStage.rank);

		string msg = string.Format("Miles_PathUpgrade_SuccessMessage".Translate().ToString(), pawnName, prevRankText, nextRankText);
		Messages.Message(msg, new LookTargets(pawn), MessageTypeDefOf.PositiveEvent, true);

		if (pawn.Spawned && pawn.Map != null)
		{
			if (props.upgradeFleck != null)
				FleckMaker.Static(pawn.DrawPos, pawn.Map, props.upgradeFleck, props.fleckScale);

			string moteText = string.Format("Miles_PathUpgrade_RankMote".Translate().ToString(), nextRankText);
			// Path label color #8FE8FF.
			Color pathColor = new Color(0.5608f, 0.9098f, 1f, 1f);
			MilesMote.ThrowText(pawn, moteText, pathColor, 2.2f);

			if (props.upgradeSound != null)
				SoundStarter.PlayOneShot(props.upgradeSound, SoundInfo.InMap(new TargetInfo(pawn.Position, pawn.Map, false), MaintenanceType.None));
		}
	}
}
