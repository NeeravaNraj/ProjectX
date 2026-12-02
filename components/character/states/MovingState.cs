using Godot;

public partial class MovingState : PlayerState {
	public void OnMovingStatePhysicsProcessing(float delta) {
		if (Player == null) {
			return;
		}

		if (
			Player.VelocityComponent.RawDirection.Length() == 0f
			&& Player.Velocity.Length() < 0.5f
		) {
			Player.StateChart.SendEvent("onIdle");
		} else {
			Player.StateChart.SendEvent("onSprinting");
		}
	}

	public void OnMovingStateEntered() {
		float movementEnergyGrowthFactor = Stats
			.GetComputedStat(StatsComponent.StatIdent.MovementEnergyGrowthFactor)
			.AsSingle();
		Player.StatEnergy.GrowthRate = Player.StatEnergy.MaxValue * movementEnergyGrowthFactor;
	}
}
