using Godot;
using StatIdent = StatsComponent.StatIdent;

public partial class JumpingState : PlayerState {
	private Timer _jumpTimer;

	public override void _Ready() {
		base._Ready();
		_jumpTimer = GetNode<Timer>("JumpTimer");
	}

	public void OnJumpingStateEntered() {
		if (_jumpTimer.IsStopped()) {
			_jumpTimer.Stop();
		}


		_jumpTimer.Start();
		Player.VelocityComponent.GravityModifier = 0.0f;

		float growthFactor = Stats.GetComputedStat(StatsComponent.StatIdent.JumpEnergyGrowthFactor);
		StatModifier energyGrowthRate = StatModifier.Flat(this, StatIdent.EnergyGrowthRate, growthFactor);
		Stats.AddModifier(energyGrowthRate);
	}

	public void OnJumpTimerTimeout() {
		if (Player == null) {
			return;
		}

		Player.StateChart.SendEvent("onFalling");
	}

	public void OnJumpingStateExited() {
		_jumpTimer.Stop();
		Stats.RemoveModifiersBySource(this);
	}
}
