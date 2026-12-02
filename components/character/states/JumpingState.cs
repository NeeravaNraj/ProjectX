using Godot;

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

		float jumpEnergyGrowthFactor = Stats
			.GetComputedStat(StatsComponent.StatIdent.JumpEnergyGrowthFactor)
			.AsSingle();

		_jumpTimer.Start();
		Player.VelocityComponent.GravityModifier = 0.0f;
		Player.StatEnergy.GrowthRate = Player.StatEnergy.MaxValue * jumpEnergyGrowthFactor;
	}

	public void OnJumpTimerTimeout() {
		if (Player == null) {
			return;
		}

		Player.StateChart.SendEvent("onFalling");
	}

	public void OnJumpingStateExited() {
		_jumpTimer.Stop();
	}
}
