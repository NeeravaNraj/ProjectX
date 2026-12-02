using Godot;

public partial class SprintingState : PlayerState {
	public void OnSprintingStatePhysicsProcessing(float delta) {
		if (Player == null) {
			return;
		}

		Player.Sprint();
	}

	public void OnSprintingStateEntered() {
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Running);
	}
}
