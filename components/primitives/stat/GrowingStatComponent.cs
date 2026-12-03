using System;
using Godot;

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
	public StatsComponent.StatIdent StatId;

	[ExportCategory("Auto growth")]
	[Export]
	public bool AutoGrow = false;

	[Export]
	public float GrowthTickDelay = 0.1f;

	[Export]
	public float GrowthRate = 1.0f;

	[Export]
	public float GrowthRateModifier = 0.0f;

	[Export]
	public bool AllowGrowth = true;

	[Signal]
	public delegate void StatValueChangedEventHandler(float delta);

	[Signal]
	public delegate void ReachedMaxEventHandler(float value);

	[Signal]
	public delegate void ReachedMinEventHandler(float value);

	private Timer _growthTimer;
	private SceneTreeTimer _autoGrowTimer;

	public void UpdateValue(float delta) {
		float previous = Value;

		float maxValue = MaxValue;
		if (PullMaxFromStats) {
			maxValue = Stats.GetComputedStat(StatId);
		}

		Value = Mathf.Clamp(Value + delta, MinValue, maxValue);
		EmitSignal(SignalName.StatValueChanged, Value - previous);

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

	public override void _Ready() {
		_growthTimer = GetNode<Timer>("GrowthDelay");
		ProcessMode = AutoGrow ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;

		_growthTimer.WaitTime = GrowthTickDelay;
		_growthTimer.Timeout += OnGrowth;

		if (PullMaxFromStats && Stats == null) {
			throw new InvalidOperationException("stats is required when pull_max_from_stats is true");
		}
	}

	public override void _Process(double delta) {
		if (_growthTimer.IsStopped()) _growthTimer.Start();
	}

	private void OnGrowth() {
		if (!AllowGrowth) return;
		UpdateValue(GrowthRate + GrowthRateModifier);
	}
}
