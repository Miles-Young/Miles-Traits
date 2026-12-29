using System;
using System.Collections.Generic;
using System.Text;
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
	internal static bool TryGetChainState(Pawn pawn, CompProperties_MilesPathUpgrade props, out int currentIndex, out List<Trait> heldTraits)
	{
		currentIndex = -1;
		heldTraits = new List<Trait>();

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

		if (props == null || props.chain == null || props.chain.Count == 0)
		{
			reason = "Miles_PathUpgrade_InvalidChain".Translate().ToString();
			return false;
		}

		int currentIndex;
		List<Trait> held;
		if (!TryGetChainState(pawn, props, out currentIndex, out held))
		{
			reason = "Miles_PathUpgrade_NoChainTrait".Translate().ToString();
			return false;
		}

		MilesPathUpgradeStage currentStage = props.chain[currentIndex];
		if (currentIndex >= props.chain.Count - 1)
		{
			int peakRank = currentStage != null ? currentStage.rank : 0;
			reason = string.Format("Miles_PathUpgrade_MaxRank".Translate().ToString(), FormatRank(peakRank));
			return false;
		}

		MilesPathUpgradeStage nextStage = props.chain[currentIndex + 1];
		if (nextStage == null || nextStage.trait == null)
		{
			reason = "Miles_PathUpgrade_InvalidChain".Translate().ToString();
			return false;
		}

		return true;
	}

	internal static string GetTopRightLabel(Pawn pawn, CompProperties_MilesPathUpgrade props)
	{
		int currentIndex;
		List<Trait> held;
		if (!TryGetChainState(pawn, props, out currentIndex, out held))
			return null;
		if (currentIndex < 0 || currentIndex >= props.chain.Count - 1)
			return null;

		MilesPathUpgradeStage cur = props.chain[currentIndex];
		MilesPathUpgradeStage next = props.chain[currentIndex + 1];
		if (cur == null || next == null)
			return null;

		return string.Format("Miles_PathUpgrade_TopRightFormat".Translate().ToString(), cur.rank, next.rank);
	}

	internal static string GetTooltip(Pawn pawn, CompProperties_MilesPathUpgrade props)
	{
		StringBuilder sb = new StringBuilder();

		int currentIndex;
		List<Trait> held;
		bool hasChain = TryGetChainState(pawn, props, out currentIndex, out held);

		if (props == null || props.chain == null || props.chain.Count == 0)
		{
			sb.AppendLine("Miles_PathUpgrade_InvalidChain".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		if (!hasChain)
		{
			sb.AppendLine("Miles_PathUpgrade_NoChainTrait".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		MilesPathUpgradeStage cur = currentIndex >= 0 && currentIndex < props.chain.Count ? props.chain[currentIndex] : null;
		if (cur == null)
		{
			sb.AppendLine("Miles_PathUpgrade_InvalidChain".Translate().ToString());
			return sb.ToString().TrimEnd();
		}

		sb.AppendLine(string.Format("Miles_PathUpgrade_TooltipCurrent".Translate().ToString(), FormatRank(cur.rank)));

		if (currentIndex >= props.chain.Count - 1)
		{
			sb.AppendLine(string.Format("Miles_PathUpgrade_MaxRank".Translate().ToString(), FormatRank(cur.rank)));
			sb.AppendLine();
			sb.AppendLine("Miles_PathUpgrade_CurrentStatsHeader".Translate().ToString());
			sb.Append(BuildStatBlock(cur.trait, cur.degree));
			return sb.ToString().TrimEnd();
		}

		MilesPathUpgradeStage next = props.chain[currentIndex + 1];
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

		int currentIndex;
		List<Trait> held;
		if (!TryGetChainState(pawn, props, out currentIndex, out held))
			return;
		if (currentIndex < 0 || currentIndex >= props.chain.Count - 1)
			return;

		MilesPathUpgradeStage cur = props.chain[currentIndex];
		MilesPathUpgradeStage next = props.chain[currentIndex + 1];
		if (cur == null || next == null || next.trait == null)
			return;

		StringBuilder body = new StringBuilder();
		body.AppendLine(string.Format("Miles_PathUpgrade_ConfirmPrompt".Translate().ToString(), pawn.LabelShortCap));
		body.AppendLine();
		body.AppendLine(string.Format("Miles_PathUpgrade_TooltipCurrent".Translate().ToString(), FormatRank(cur.rank)));
		body.AppendLine(string.Format("Miles_PathUpgrade_TooltipNext".Translate().ToString(), FormatRank(next.rank)));
		body.AppendLine();
		body.AppendLine("Miles_PathUpgrade_CurrentStatsHeader".Translate().ToString());
		body.AppendLine(BuildStatBlock(cur.trait, cur.degree));
		body.AppendLine();
		body.AppendLine("Miles_PathUpgrade_NextStatsHeader".Translate().ToString());
		body.AppendLine(BuildStatBlock(next.trait, next.degree));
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
		string reason;
		if (!CanUpgrade(pawn, props, out reason))
		{
			if (!string.IsNullOrEmpty(reason))
				Messages.Message(reason, MessageTypeDefOf.RejectInput, false);
			return;
		}

		int currentIndex;
		List<Trait> held;
		if (!TryGetChainState(pawn, props, out currentIndex, out held) || currentIndex < 0 || currentIndex >= props.chain.Count - 1)
			return;

		MilesPathUpgradeStage prevStage = props.chain[currentIndex];
		MilesPathUpgradeStage nextStage = props.chain[currentIndex + 1];
		if (prevStage == null || nextStage == null || nextStage.trait == null)
			return;

		TraitSet traitSet = pawn.story.traits;
		// Remove every chain trait currently held first. Vanilla RemoveTrait also strips the
		// removed degree's abilities (including this upgrade ability), so granting the next
		// rank afterwards cleanly re-establishes it without stale duplicate entries.
		List<Trait> toRemove = new List<Trait>(held);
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
			MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, moteText, pathColor, 2.2f);

			if (props.upgradeSound != null)
				SoundStarter.PlayOneShot(props.upgradeSound, SoundInfo.InMap(new TargetInfo(pawn.Position, pawn.Map, false), MaintenanceType.None));
		}
	}
}
