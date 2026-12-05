using Godot;
using StatIdent = StatsComponent.StatIdent;

public partial class FallingState : PlayerState {
	private StatModifier EnergyGrowthRate;
	
	public override void _Ready() {
		EnergyGrowthRate = StatModifier.Override(this, StatIdent.EnergyGrowthRate, 0.0f);
	}

	public void OnFallingStateEntered() {
		if (Player == null) return;
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Falling);
		Stats.AddModifier(EnergyGrowthRate);
	}
	
	public void OnFallingStateExited() {
		if (Stats == null) return;
		Stats.RemoveModifiersBySource(this);
	}
}
