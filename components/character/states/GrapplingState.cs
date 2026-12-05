using Godot;
using StatIdent = StatsComponent.StatIdent;

public partial class GrapplingState : PlayerState {
	private Timer _grappleTimer;

	public override void _Ready() {
		base._Ready();
		_grappleTimer = GetNode<Timer>("GrappleTimer");
		if (Player != null) Player.Grappled += OnPlayerGrappled;
	}

	public void OnGrapplingStateEntered() {
		if (_grappleTimer.IsStopped()) {
			_grappleTimer.Stop();
		}

		_grappleTimer.Start();
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Falling);
		Player.VelocityComponent.GravityModifier = 0.0f;
		float growthFactor = Stats.GetComputedStat(StatsComponent.StatIdent.GrappleEnergyGrowthFactor);
		StatModifier energyGrowthRate = StatModifier.Flat(this, StatIdent.EnergyGrowthRate, growthFactor);
		Stats.AddModifier(energyGrowthRate);
	}

	public void OnGrappleTimerTimeout() {
		if (Player == null) {
			return;
		}

		Player.StateChart.SendEvent("onFalling");
	}

	public void OnGrapplingStateExited() {
		_grappleTimer.Stop();
		Stats.RemoveModifiersBySource(this);
	}

	public void OnPlayerGrappled() {
		_grappleTimer.Stop();
		_grappleTimer.Start();
	}
}
