using Godot;
using StatIdent = StatsComponent.StatIdent;

public partial class WallRunState : PlayerState {
	private const float TiltAngle = 5.0f;

	private Vector3 _wallNormal = Vector3.Zero;
	private float _wallRunPerpendicular = 0.0f;

	public void OnWallRunningStateEntered() {
		Player.VelocityComponent.SetGravityModifier(-Player.VelocityComponent.Gravity);
		ResetVelocity();
		Player.CameraPivot.BlockMovementTilt = true;
		Player.FpRig.TransitionMovement(PlayerFirstPersonRig.MovementStates.Running);

		float growthFactor = Stats.GetComputedStat(StatsComponent.StatIdent.WallRunEnergyGrowthFactor);
		StatModifier energyGrowthRate = StatModifier.Flat(this, StatIdent.EnergyGrowthRate, growthFactor);
		Stats.AddModifier(energyGrowthRate);
	}

	public void OnWallRunningStateExited() {
		Player.VelocityComponent.SetGravityModifier(0.0f);
		Player.CameraPivot.BlockMovementTilt = false;
		Stats.RemoveModifiersBySource(this);
	}

	public void OnWallRunningStatePhysicsProcessing(float delta) {
		CheckCanWallRun();
		ResetVelocity();
		LerpCameraTilt(delta);
		Player.Sprint();
	}

	public void OnWallRunningStateUnhandledInput(InputEvent @event) {
		if (@event.IsActionPressed("jump")) {
			JumpFromWallRun();
		}
	}

	private void JumpFromWallRun() {
		Vector3 direction = -Player.GetForward();
		direction += Player.GetWallNormal();
		direction.Y = Mathf.Clamp(Player.CameraPivot.GetPitch() * 0.2f, 0.25f, 0.8f);
		float wallRunJumpVelocity = Stats.GetComputedStat(StatsComponent.StatIdent.WallRunJumpVelocity);
		direction *= wallRunJumpVelocity;

		float originalDecel = Player.VelocityComponent.DecelerationCoef;
		Player.VelocityComponent.DecelerationCoef = 0.01f;

		Tween wallJumpDecelTween = CreateTween();
		Tween wallJumpVelocityTween = CreateTween();
		wallJumpDecelTween.SetEase(Tween.EaseType.In);
		wallJumpDecelTween.TweenProperty(
			Player.VelocityComponent,
			"DecelerationCoef",
			originalDecel,
			1.0
		);
		wallJumpVelocityTween.TweenMethod(
			Callable.From((Vector3 velocity) => Player.VelocityComponent.SetVelocity(velocity)),
			Player.Velocity,
			direction,
			0.075
		);
	}

	private void LerpCameraTilt(float delta) {
		var wallTangent = new Vector3(-_wallNormal.Z, 0.0f, _wallNormal.X);
		float leanDirection = wallTangent.Dot(Player.GetForward());

		float angle = TiltAngle;
		if (leanDirection > 0f) {
			angle *= -1f;
		}

		Player.CameraPivot.TargetCameraTilt = Mathf.DegToRad(angle);
	}

	private void CheckCanWallRun() {
		Vector3 forward = Player.GetForward();
		_wallRunPerpendicular = forward.Dot(_wallNormal);

		if (!(_wallRunPerpendicular >= -0.7f && _wallRunPerpendicular <= 0.6f)) {
			Player.StateChart.SendEvent("onNormal");
		}

		if (!Player.IsOnWall()) {
			Player.StateChart.SendEvent("onNormal");
		}
	}

	private void ResetVelocity() {
		float moveSpeed = Stats.GetComputedStat(StatsComponent.StatIdent.MoveSpeed);
		_wallNormal = Player.GetWallNormal();
		Player.Velocity = new Vector3(Player.Velocity.X, 0.0f, Player.Velocity.Z);
		Player.Velocity = Player.Transform.Basis.Z * -moveSpeed * 2f;

		if (_wallNormal != Vector3.Zero) {
			Player.Velocity = Player.Velocity.Slide(_wallNormal);
			Player.Velocity += -_wallNormal * (moveSpeed / 2f);
			Player.VelocityComponent.SetVelocity(Player.Velocity);
		}
	}
}
