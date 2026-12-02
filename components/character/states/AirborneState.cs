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
		Vector3 wallNormal = Player.GetWallNormal();
		Vector3 forward = Player.GetForward();
		float perpendicular = forward.Dot(wallNormal);

		if (perpendicular >= -0.7f && perpendicular <= 0.6f) {
			Player.StateChart.SendEvent("onWallrun");
		}
	}
}
