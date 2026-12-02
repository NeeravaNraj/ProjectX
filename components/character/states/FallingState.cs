using Godot;

public partial class FallingState : PlayerState {
	public void OnFallingStateEntered() {
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Falling);
		Player.StatEnergy.GrowthRate = 0.0f;
	}
}
