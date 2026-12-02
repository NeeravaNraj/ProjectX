using Godot;

[GlobalClass]
public partial class CameraPivot : Node3D {
	private static readonly float MaxTiltAngle = Mathf.DegToRad(2.5f);

	public Vector2 MouseInput = Vector2.Zero;
	public Vector3 CurrentRotation = Vector3.Zero;
	public float TargetCameraTilt = 0.0f;
	public bool BlockMovementTilt = false;

	private Player _player;

	public float GetPitch() {
		return Mathf.RadToDeg(CurrentRotation.X);
	}

	public override void _Ready() {
		_player = GetParent<Player>();
		CurrentRotation = _player.Rotation;
	}

	public override void _UnhandledInput(InputEvent @event) {
		bool isCameraMotion =
			@event is InputEventMouseMotion
			&& Input.MouseMode == Input.MouseModeEnum.Captured;

		if (isCameraMotion) {
			MouseInput += ((InputEventMouseMotion)@event).ScreenRelative * _player.MouseSens;
		}
	}

	public override void _PhysicsProcess(double delta) {
		float dt = (float)delta;

		CurrentRotation.X = Mathf.Clamp(
			CurrentRotation.X - MouseInput.Y,
			Mathf.DegToRad(-80),
			Mathf.DegToRad(90)
		);
		CurrentRotation.Y -= MouseInput.X;

		var pitch = new Vector3(CurrentRotation.X, 0.0f, 0.0f);
		var yaw = new Vector3(0.0f, CurrentRotation.Y, 0.0f);

		Rotation = pitch;
		Transform3D globalTransform = _player.GlobalTransform;
		globalTransform.Basis = Basis.FromEuler(yaw);
		_player.GlobalTransform = globalTransform;

		MouseInput = Vector2.Zero;

		Camera3D camera = _player.Camera;
		if (BlockMovementTilt && camera != null) {
			Vector3 cameraRotation = camera.Rotation;
			cameraRotation.Z = Mathf.Lerp(cameraRotation.Z, TargetCameraTilt, dt * 12.0f);
			camera.Rotation = cameraRotation;
		}

		TiltCameraFromMovement(dt);
	}

	private void TiltCameraFromMovement(float delta) {
		if (BlockMovementTilt) {
			return;
		}

		Camera3D camera = _player.Camera;
		if (camera == null) {
			return;
		}

		Vector2 moveDirection = _player.VelocityComponent?.RawDirection ?? Vector2.Zero;
		Vector3 side = Vector3.Forward * (MaxTiltAngle * moveDirection.X);
		Vector3 forward = Vector3.Right * ((MaxTiltAngle / 2.0f) * moveDirection.Y);
		Vector3 rot = forward + side;

		camera.Rotation = camera.Rotation.Lerp(rot, delta * 6.0f);
	}
}
