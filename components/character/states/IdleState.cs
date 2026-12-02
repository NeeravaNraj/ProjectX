using Godot;

public partial class IdleState : PlayerState {
	public void OnIdleStatePhysicsProcessing(float delta) {
		if (Player != null && Player.VelocityComponent.RawDirection.Length() > 0f) {
			Player.StateChart.SendEvent("onMoving");
		}
	}

	public void OnIdleStateEntered() {
		if (Player == null || Stats == null) {
			return;
		}

		float idleEnergyGrowthFactor = Stats
			.GetComputedStat(StatsComponent.StatIdent.IdleEnergyGrowthFactor)
			.AsSingle();
		float idleMomentumGrowthFactor = Stats
			.GetComputedStat(StatsComponent.StatIdent.IdleMomentumGrowthFactor)
			.AsSingle();

		Player.StatEnergy.GrowthRate = Player.StatEnergy.MaxValue * idleEnergyGrowthFactor;
		Player.StatMomentum.GrowthRate = Player.StatMomentum.MaxValue * idleMomentumGrowthFactor;
		Player.StatMomentum.AllowGrowth = true;
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Idle);
	}

	public void OnIdleStateExited() {
		if (Player == null || Stats == null) {
			return;
		}

		float idleEnergyGrowthFactor = Stats
			.GetComputedStat(StatsComponent.StatIdent.IdleEnergyGrowthFactor)
			.AsSingle();

		Player.StatMomentum.GrowthRate = Player.StatMomentum.MaxValue * idleEnergyGrowthFactor;
		Player.StatMomentum.AllowGrowth = false;
	}
}
