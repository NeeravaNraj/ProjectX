using Godot;

public partial class AirborneState : PlayerState {
	public void OnAirborneStatePhysicsProcessing(float delta) {
		if (Player == null) {
			return;
		}

		if (Player.IsOnFloor()) {
			Player.StateChart.SendEvent("onGround");
		}

		if (Player.IsOnWall()) {
			TrySwitchToWallRun();
		}
	}

	private void TrySwitchToWallRun() {
		if (Player.HasSolidWallContact()) {
			Player.StateChart.SendEvent("onWallrun");
		}
	}
}
