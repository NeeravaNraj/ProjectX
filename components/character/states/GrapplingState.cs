using Godot;

public partial class GrapplingState : PlayerState {
	private Timer _grappleTimer;

	public override void _Ready() {
		base._Ready();
		_grappleTimer = GetNode<Timer>("GrappleTimer");
		if (Player != null) {
			Player.Grappled += OnPlayerGrappled;
		}
	}

	public void OnGrapplingStateEntered() {
		if (_grappleTimer.IsStopped()) {
			_grappleTimer.Stop();
		}

		_grappleTimer.Start();
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Falling);
		Player.VelocityComponent.GravityModifier = 0.0f;
		float grappleEnergyGrowthFactor = Stats
			.GetComputedStat(StatsComponent.StatIdent.GrappleEnergyGrowthFactor)
			.AsSingle();
		Player.StatEnergy.GrowthRate = Player.StatEnergy.MaxValue * grappleEnergyGrowthFactor;
	}

	public void OnGrappleTimerTimeout() {
		if (Player == null) {
			return;
		}

		Player.StateChart.SendEvent("onFalling");
	}

	public void OnGrapplingStateExited() {
		_grappleTimer.Stop();
	}

	public void OnPlayerGrappled() {
		_grappleTimer.Stop();
		_grappleTimer.Start();
	}
}
