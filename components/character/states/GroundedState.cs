using Godot;

public partial class GroundedState : PlayerState {
	public void OnGroundedChildStateEntered() {
		Player.FpRig.AbortJump();
		Player.DashCtrl.OnLanded();
	}

	public void OnGroundedStatePhysicsProcessing(float delta) {
		if (Player == null) return;

		if (!Player.IsOnFloor()) {
			Player.StateChart.SendEvent("onAirborne");
		}
	}

	public void OnGroundedStateUnhandledInput(InputEvent @event) {
		if (Input.IsActionJustPressed("jump")) {
			Player.Jump();
			Player.StateChart.SendEvent("onJumping");
		}
	}
}
