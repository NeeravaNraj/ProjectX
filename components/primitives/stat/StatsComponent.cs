using Godot;
using System;
using System.Collections.Generic;
using ModificationKind = StatModifier.ModificationKind;

[GlobalClass]
public partial class StatsComponent : Node {
	public enum StatIdent {
		// Core
		MaxHealth = 0,
		HealthRegeneration = 1,

		MaxEnergy = 2,
		EnergyGrowthRate = 5,

		MaxMomentum = 3,
		MomentumGrowthTime = 4,
		MomentumGrowthRate = 6,
		
		// Movement
		MoveSpeed = 20,
		DashMoveSpeed = 21,

		// Energy growth
		IdleEnergyGrowthFactor = 40,
		MovementEnergyGrowthFactor = 41,
		DashEnergyGrowthFactor = 42,
		JumpEnergyGrowthFactor = 43,
		WallRunEnergyGrowthFactor = 44,
		GrappleEnergyGrowthFactor = 45,
		BoostEnergyGrowthFactor = 46,

		// Momentum growth
		IdleMomentumGrowthFactor = 60,
		BoostMomentumGrowthFactor = 61,
		AttackMomentumGrowthFactor = 62,

		// Jump
		AirJumpMax = 80,
		JumpVelocity = 81,
		WallRunJumpVelocity = 82,

		// Grapple
		GrappleTime = 100,
		MaxGrappleSpeed = 101,
		MinGrappleSpeed = 102,

		// Attack
		AttackDamage = 120,
		AttackRange = 121,
		AttackSpeed = 122,
		CritChance = 123,
		CritDamage = 124,

		// AI / targeting
		VisionDistance = 140,
		AvoidanceSpeed = 141,
		AimPredictionTime = 142,
		MinDistanceFromTarget = 143,
		PreferredAllyDistance = 144,
	}

	public class Stat {
		public float Value;
		public Dictionary<ModificationKind, List<StatModifier>> Modifiers;

		public Stat(float value = 0f) {
			Value = value;
			Modifiers = [];
			foreach (ModificationKind kind in Enum.GetValues(typeof(ModificationKind))) {
				Modifiers[kind] = [];
			}
		}
	}

	[Signal]
	public delegate void StatChangedEventHandler(StatIdent statId);

	public static readonly Dictionary<StatIdent, float> DefaultValues = new() {
		[StatIdent.MaxHealth] = 100.0f,
		[StatIdent.HealthRegeneration] = 1.0f,

		[StatIdent.MaxEnergy] = 2.0f,
		[StatIdent.EnergyGrowthRate] = 0.0f,

		[StatIdent.MaxMomentum] = 5.0f,
		[StatIdent.MomentumGrowthTime] = 0.2f,
		[StatIdent.MomentumGrowthRate] = 0.0f,

		[StatIdent.MoveSpeed] = 10.0f,
		[StatIdent.DashMoveSpeed] = 35.0f,

		[StatIdent.AirJumpMax] = 0f,
		[StatIdent.JumpVelocity] = 12.0f,
		[StatIdent.WallRunJumpVelocity] = 15f,

		[StatIdent.IdleEnergyGrowthFactor] = -0.1f,
		[StatIdent.MovementEnergyGrowthFactor] = 0.1f,
		[StatIdent.DashEnergyGrowthFactor] = 0.15f,
		[StatIdent.JumpEnergyGrowthFactor] = 0.125f,
		[StatIdent.WallRunEnergyGrowthFactor] = 0.2f,
		[StatIdent.GrappleEnergyGrowthFactor] = 0.25f,
		[StatIdent.BoostEnergyGrowthFactor] = 0.15f,

		[StatIdent.IdleMomentumGrowthFactor] = -0.1f,
		[StatIdent.BoostMomentumGrowthFactor] = -0.05f,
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

	public Dictionary<StatIdent, Stat> Stats = new();
	private readonly Dictionary<object, List<ModifierEntry>> _modifiersBySource = new();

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
		List<StatModifier> overrides = stat.Modifiers[ModificationKind.Override];

		if (overrides.Count > 0) {
			return overrides[0].Value;
		}

		List<StatModifier> add = stat.Modifiers[ModificationKind.Add];
		List<StatModifier> addPercent = stat.Modifiers[ModificationKind.AdditivePercentage];
		List<StatModifier> multPercent = stat.Modifiers[ModificationKind.MultiplicativePercentage];
		List<StatModifier> minClamp = stat.Modifiers[ModificationKind.MinClamp];
		List<StatModifier> maxClamp = stat.Modifiers[ModificationKind.MaxClamp];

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
	
	public void AddModifier(StatModifier modifier) {
		Stats[modifier.Target].Modifiers[modifier.Kind].Add(modifier);
		if (!_modifiersBySource.TryGetValue(modifier.Source, out List<ModifierEntry> entries)) {
			entries = [];
			_modifiersBySource[modifier.Source] = entries;
		}

		entries.Add(new ModifierEntry {
			StatId = modifier.Target,
			Modifier = modifier,
		});
	}

	public void AddModifiers(List<StatModifier> modifiers) {
		var statSet = new HashSet<StatIdent>();

		foreach (StatModifier mod in modifiers) {
			statSet.Add(mod.Target);
			AddModifier(mod);
		}

		foreach (StatIdent id in statSet) {
			EmitSignal(SignalName.StatChanged, (int)id);
		}
	}

	public List<StatModifier> GetModifiersBySource(object src) {
		var result = new List<StatModifier>();
		if (!_modifiersBySource.TryGetValue(src, out List<ModifierEntry> entries)) {
			return result;
		}

		foreach (ModifierEntry entry in entries) {
			result.Add(entry.Modifier);
		}

		return result;
	}
	
	public void UpdateStacksBySource(object src, int by = 1) {
		if (!_modifiersBySource.TryGetValue(src, out List<ModifierEntry> entries)) return;

		foreach (ModifierEntry entry in entries) {
			entry.Modifier.Stacks += by;
			EmitSignal(SignalName.StatChanged, (int)entry.StatId);
		}
	}

	public void RemoveModifiersBySource(object src) {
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
