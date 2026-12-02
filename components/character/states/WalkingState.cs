using Godot;

public partial class WalkingState : PlayerState {
	public void OnWalkingStatePhysicsProcessing(float delta) {
		if (Player == null) {
			return;
		}

		Player.Walk();
	}
}
