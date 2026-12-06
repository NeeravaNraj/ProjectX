using System.Collections.Generic;
using Godot;
using StatIdent = StatsComponent.StatIdent;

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

		float energyGrowthFactor = Stats.GetComputedStat(StatIdent.IdleEnergyGrowthFactor);
		float momentumGrowthFactor = Stats.GetComputedStat(StatIdent.IdleMomentumGrowthFactor);

		List<StatModifier> modifiers = [
			StatModifier.Override(this, StatIdent.EnergyGrowthRate, energyGrowthFactor),
			StatModifier.Override(this, StatIdent.MomentumGrowthRate, momentumGrowthFactor),
		];
		Stats.AddModifiers(modifiers);
		Player.StatMomentum.AllowGrowth = true;
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Idle);
	}

	public void OnIdleStateExited() {
		if (Player == null || Stats == null) return;

		Stats.RemoveModifiersBySource(this);
		if (!Player.BoostEnabled) Player.StatMomentum.AllowGrowth = false;
	}
}
