using Godot;
using StatIdent = StatsComponent.StatIdent;

public partial class MovingState : PlayerState {
	public void OnMovingStatePhysicsProcessing(float _) {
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
		float growthFactor = Stats.GetComputedStat(StatIdent.MovementEnergyGrowthFactor);
		StatModifier energyGrowthRate = StatModifier.Flat(this, StatIdent.EnergyGrowthRate, growthFactor);
		Stats.AddModifier(energyGrowthRate);
	}
	
	public void OnMovingStateExited() {
		Stats.RemoveModifiersBySource(this);
	}
}
