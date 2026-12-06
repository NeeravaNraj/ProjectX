using Godot;
using System;

using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class GrowingStatComponent : Node {
	[ExportCategory("Config")]
	[Export]
	public float Value = 0.0f;

	[Export]
	public float MaxValue = 0.0f;

	[Export]
	public float MinValue = 0.0f;

	[Export]
	public bool PullMaxFromStats = false;

	[Export]
	public StatsComponent Stats;

	[Export]
	public StatIdent MaxStatId;

	[ExportCategory("Auto growth")]
	[Export]
	public bool AutoGrow = false;

	[Export]
	public float GrowthTickDelay = 0.1f;

	[Export]
	public StatIdent GrowthRateStatId;

	[Export]
	public bool AllowGrowth = true;

	[Signal]
	public delegate void ChangedEventHandler(float current, float delta);

	[Signal]
	public delegate void MaxChangedEventHandler(float current, float delta);

	[Signal]
	public delegate void ReachedMaxEventHandler(float value);

	[Signal]
	public delegate void ReachedMinEventHandler(float value);

	public Timer _growthTimer;
	public SceneTreeTimer _autoGrowTimer;

	public void UpdateValue(float delta) {
		float previous = Value;

		Value = Mathf.Clamp(Value + delta, MinValue, MaxValue);
		EmitSignal(SignalName.Changed, Value, Value - previous);

		if (Value == MaxValue) {
			EmitSignal(SignalName.ReachedMax, Value);
		}

		if (Value == MinValue) {
			EmitSignal(SignalName.ReachedMin, Value);
		}
	}
	
	public void EnableGrowthForDuration(float duration) {
		AllowGrowth = true;
		_autoGrowTimer?.Dispose();
		_autoGrowTimer = GetTree().CreateTimer(duration);
		_autoGrowTimer.Timeout += () => AllowGrowth = false;
	}

	public bool AtMaximum() {
		return Value == MaxValue;
	}
	
	public bool AtMinimum() {
		return Value == MinValue;
	}

	public override void _Ready() {
		_growthTimer = GetNode<Timer>("GrowthDelay");
		ProcessMode = AutoGrow ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;

		_growthTimer.WaitTime = GrowthTickDelay;
		_growthTimer.Timeout += OnGrowth;
		
		MaxValue = Stats.GetComputedStat(MaxStatId);
		Stats.StatChanged += OnMaxChanged;

		if (PullMaxFromStats && Stats == null) {
			throw new InvalidOperationException("stats is required when pull_max_from_stats is true");
		}
	}

	public override void _Process(double delta) {
		if (_growthTimer.IsStopped()) _growthTimer.Start();
	}

	private void OnGrowth() {
		if (!AllowGrowth) return;
		var growthRate = Stats.GetComputedStat(GrowthRateStatId);
		UpdateValue(growthRate);
	}
	
	private void OnMaxChanged(StatIdent statId) {
		if (statId != MaxStatId) return;
		float previous = MaxValue;
		MaxValue = Stats.GetComputedStat(MaxStatId);
		EmitSignal(SignalName.MaxChanged, MaxValue, MaxValue - previous);
	}
}
