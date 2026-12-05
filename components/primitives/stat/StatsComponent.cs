using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;

[GlobalClass]
public partial class StatsComponent : Node {
	public enum StatIdent {
		MaxHealth,
		HealthRegeneration,
		MaxEnergy,
		MaxMomentum,
		MomentumGrowthTime,

		MoveSpeed,
		DashMoveSpeed,

		IdleEnergyGrowthFactor,
		MovementEnergyGrowthFactor,
		DashEnergyGrowthFactor,
		JumpEnergyGrowthFactor,
		WallRunEnergyGrowthFactor,
		GrappleEnergyGrowthFactor,
		BoostEnergyGrowthFactor,

		IdleMomentumGrowthFactor,
		BoostMomentumGrowthFactor,
		AttackMomentumGrowthFactor,

		AirJumpMax,
		JumpVelocity,
		WallRunJumpVelocity,

		GrappleTime,
		MaxGrappleSpeed,
		MinGrappleSpeed,

		AttackDamage,
		AttackRange,
		AttackSpeed,
		CritChance,
		CritDamage,

		VisionDistance,
		AvoidanceSpeed,
		AimPredictionTime,
		MinDistanceFromTarget,
		PreferredAllyDistance,
	}

	public class Stat {
		public float Value;
		public System.Collections.Generic.Dictionary<StatModifier.ModificationKind, List<StatModifier>> Modifiers;

		public Stat(float value = 0f) {
			Value = value;
			Modifiers = new System.Collections.Generic.Dictionary<StatModifier.ModificationKind, List<StatModifier>>();
			foreach (StatModifier.ModificationKind kind in Enum.GetValues(typeof(StatModifier.ModificationKind))) {
				Modifiers[kind] = [];
			}
		}
	}

	[Signal]
	public delegate void StatChangedEventHandler(StatIdent statId);

	public static readonly System.Collections.Generic.Dictionary<StatIdent, float> DefaultValues = new() {
		[StatIdent.MaxHealth] = 100.0f,
		[StatIdent.HealthRegeneration] = 1.0f,
		[StatIdent.MaxEnergy] = 2.0f,
		[StatIdent.MaxMomentum] = 5.0f,
		[StatIdent.MomentumGrowthTime] = 0.2f,
		[StatIdent.MoveSpeed] = 10.0f,
		[StatIdent.DashMoveSpeed] = 35.0f,

		[StatIdent.AirJumpMax] = 0f,
		[StatIdent.JumpVelocity] = 12.0f,
		[StatIdent.WallRunJumpVelocity] = 15f,

		[StatIdent.IdleEnergyGrowthFactor] = -0.1f,
		[StatIdent.MovementEnergyGrowthFactor] = 0.025f,
		[StatIdent.DashEnergyGrowthFactor] = 0.05f,
		[StatIdent.JumpEnergyGrowthFactor] = 0.05f,
		[StatIdent.WallRunEnergyGrowthFactor] = 0.08f,
		[StatIdent.GrappleEnergyGrowthFactor] = 0.1f,
		[StatIdent.BoostEnergyGrowthFactor] = 0.15f,

		[StatIdent.IdleMomentumGrowthFactor] = -0.1f,
		[StatIdent.BoostMomentumGrowthFactor] = -0.1f,
		[StatIdent.AttackMomentumGrowthFactor] = 0.2f,

		[StatIdent.GrappleTime] = 0.32f,
		[StatIdent.MaxGrappleSpeed] = 38f,
		[StatIdent.MinGrappleSpeed] = 30f,

		[StatIdent.AttackDamage] = 10.0f,
		[StatIdent.AttackSpeed] = 0f,
		[StatIdent.CritChance] = 0f,
		[StatIdent.CritDamage] = 0f,

		[StatIdent.AttackRange] = 1.5f,
		[StatIdent.VisionDistance] = 50f,
		[StatIdent.AvoidanceSpeed] = 8.0f,
		[StatIdent.AimPredictionTime] = 0.0f,
		[StatIdent.MinDistanceFromTarget] = 0.0f,
		[StatIdent.PreferredAllyDistance] = 2.0f,
	};

	public System.Collections.Generic.Dictionary<StatIdent, Stat> Stats = new();
	private readonly System.Collections.Generic.Dictionary<GodotObject, List<ModifierEntry>> _modifiersBySource = new();

	private class ModifierEntry {
		public StatIdent StatId;
		public StatModifier Modifier;
	}

	public override void _EnterTree() {
		// Build before sibling _Ready (e.g. Health runs before this node's _Ready).
		BuildDefaults();
	}

	public float GetBaseValue(StatIdent statId) {
		return Stats[statId].Value;
	}

	public float GetBaseValueByName(string name) {
		if (!Enum.TryParse(name, out StatIdent statId)) {
			GD.PushError($"Unknown stat name '{name}'");
			return 0f;
		}

		return GetBaseValue(statId);
	}

	public void SetBaseStatValue(StatIdent statId, float value) {
		Stats[statId].Value = value;
		EmitSignal(SignalName.StatChanged, (int)statId);
	}

	public float GetComputedStat(StatIdent statId) {
		if (!Stats.TryGetValue(statId, out Stat stat)) {
			return default;
		}

		float value = stat.Value;
		List<StatModifier> overrides = stat.Modifiers[StatModifier.ModificationKind.Override];

		if (overrides.Count > 0) {
			return overrides[0].Value;
		}

		List<StatModifier> add = stat.Modifiers[StatModifier.ModificationKind.Add];
		List<StatModifier> addPercent = stat.Modifiers[StatModifier.ModificationKind.AdditivePercentage];
		List<StatModifier> multPercent = stat.Modifiers[StatModifier.ModificationKind.MultiplicativePercentage];
		List<StatModifier> minClamp = stat.Modifiers[StatModifier.ModificationKind.MinClamp];
		List<StatModifier> maxClamp = stat.Modifiers[StatModifier.ModificationKind.MaxClamp];

		float flatValue = 0f;
		foreach (StatModifier e in add) {
			flatValue += e.Value * e.Stacks;
		}

		float addPercentValue = 1f;
		foreach (StatModifier e in addPercent) {
			addPercentValue += e.Value * e.Stacks;
		}

		float multPercentValue = 1f;
		foreach (StatModifier e in multPercent) {
			multPercentValue *= Mathf.Pow(1f + e.Value, e.Stacks);
		}

		float minClampValue = minClamp.Count == 0 ? float.NegativeInfinity : minClamp[0].Value;
		float maxClampValue = maxClamp.Count == 0 ? float.PositiveInfinity : maxClamp[0].Value;

		return Mathf.Clamp((value + flatValue) * addPercentValue * multPercentValue, minClampValue, maxClampValue);
	}

	public void AddModifiers(Array<StatModifier> modifiers) {
		var statSet = new HashSet<StatIdent>();

		foreach (StatModifier mod in modifiers) {
			statSet.Add(mod.Target);
			Stats[mod.Target].Modifiers[mod.Kind].Add(mod);

			if (!_modifiersBySource.TryGetValue(mod.Source, out List<ModifierEntry> entries)) {
				entries = [];
				_modifiersBySource[mod.Source] = entries;
			}

			entries.Add(new ModifierEntry {
				StatId = mod.Target,
				Modifier = mod,
			});
		}

		foreach (StatIdent id in statSet) {
			EmitSignal(SignalName.StatChanged, (int)id);
		}
	}

	public Array<StatModifier> GetModifiersBySource(GodotObject src) {
		var result = new Array<StatModifier>();
		if (!_modifiersBySource.TryGetValue(src, out List<ModifierEntry> entries)) {
			return result;
		}

		foreach (ModifierEntry entry in entries) {
			result.Add(entry.Modifier);
		}

		return result;
	}
	
	public void UpdateStacksBySource(GodotObject src, int by = 1) {
		if (!_modifiersBySource.TryGetValue(src, out List<ModifierEntry> entries)) return;

		foreach (ModifierEntry entry in entries) {
			entry.Modifier.Stacks += by;
			EmitSignal(SignalName.StatChanged, (int)entry.StatId);
		}
	}

	public void RemoveModifiersBySource(GodotObject src) {
		if (!_modifiersBySource.TryGetValue(src, out List<ModifierEntry> entries)) {
			return;
		}

		var statSet = new HashSet<StatIdent>();
		foreach (ModifierEntry entry in entries) {
			Stat stat = Stats[entry.StatId];
			statSet.Add(entry.StatId);
			stat.Modifiers[entry.Modifier.Kind].Remove(entry.Modifier);
		}

		foreach (StatIdent id in statSet) {
			EmitSignal(SignalName.StatChanged, (int)id);
		}

		_modifiersBySource.Remove(src);
	}

	private void BuildDefaults() {
		foreach (StatIdent id in Enum.GetValues(typeof(StatIdent))) {
			float value = DefaultValues.TryGetValue(id, out float defaultValue) ? defaultValue : 0f;
			Stats[id] = new Stat(value);
		}
	}
}
