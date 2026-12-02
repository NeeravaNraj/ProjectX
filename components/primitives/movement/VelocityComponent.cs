using System;
using Godot;

[GlobalClass]
public partial class VelocityComponent : Node {
	[Export]
	public float AccelerationCoef = 20f;

	[Export]
	public float DecelerationCoef = 30f;

	[Export]
	public float Gravity = -9.8f;

	public float Speed = 8.0f;
	public float SpeedModifier = 0.0f;

	public float GravityModifier = 0.0f;
	public float AccelerationModifer = 0.0f;
	public float AirborneAccelerationFactor = 0.14f;
	public float AirborneAccelerationFactorModifier = 0.0f;
	public float DecelerationModifer = 0.0f;
	public float AirborneDecelerationFactor = 1.25f;
	public float AirborneDecelerationFactorModifier = 0.0f;

	public bool DisableInterpolation = false;

	public CharacterBody3D Target;
	public Vector2 RawDirection = Vector2.Zero;
	public Vector3 MoveVelocity = Vector3.Zero;
	public Vector3 LastMovedDirection = Vector3.Zero;

	public float GetSpeed() {
		return Speed + SpeedModifier;
	}

	public void SetGravityModifier(float value) {
		GravityModifier = value;
	}

	public void SetVelocity(Vector3 velocity) {
		Target.Velocity = velocity;
		MoveVelocity = velocity;
	}

	public void AddImpulse(Vector3 direction, float power) {
		Target.Velocity += direction.Normalized() * power;
		MoveVelocity = Target.Velocity;
	}

	public void AddImpuseInMoveDirection(float power) {
		Vector3 direction = Target.Transform.Basis * new Vector3(RawDirection.X, 0.0f, RawDirection.Y);
		Target.Velocity += direction * power;
		MoveVelocity = Target.Velocity;
	}

	public void SetSpeed(float value) {
		Speed = Mathf.Clamp(value, -1e7f, 1e7f);
	}

	public void SetSpeedModifier(float value) {
		SpeedModifier = Mathf.Clamp(value, -1e7f, 1e7f);
	}

	public override void _Ready() {
		Target = GetParent() as CharacterBody3D;
		if (Target == null) {
			throw new InvalidOperationException(
				$"Expected VelocityComponent to be child of CharacterBody3D - {GetPath()}"
			);
		}
	}

	public override void _PhysicsProcess(double delta) {
		float dt = (float)delta;

		if (!Target.IsOnFloor()) {
			Target.Velocity += new Vector3(0f, (Gravity + GravityModifier) * dt, 0f);
		}

		var currentVelocity = new Vector2(MoveVelocity.X, MoveVelocity.Z);
		Vector3 direction = (Target.Transform.Basis * new Vector3(RawDirection.X, 0f, RawDirection.Y)).Normalized();

		float finalSpeed = GetSpeed();
		float acceleration = AccelerationCoef + AccelerationModifer;
		float deceleration = DecelerationCoef + DecelerationModifer;

		float gAcceleration = acceleration * dt;
		float aAcceleration = acceleration * dt * (AirborneAccelerationFactor + AirborneAccelerationFactorModifier);

		float gDeceleration = deceleration * dt;
		float aDeceleration = deceleration * dt * (AirborneDecelerationFactor + AirborneDecelerationFactorModifier);

		if (Target.IsOnFloor()) {
			acceleration = gAcceleration;
			deceleration = gDeceleration;
		} else {
			acceleration = aAcceleration;
			deceleration = aDeceleration;
		}

		if (!DisableInterpolation) {
			if (direction != Vector3.Zero) {
				var speedScaledDirection = new Vector2(direction.X, direction.Z) * finalSpeed;
				currentVelocity = currentVelocity.Lerp(speedScaledDirection, acceleration);
			} else {
				currentVelocity = currentVelocity.MoveToward(Vector2.Zero, deceleration);
			}
		}

		MoveVelocity = new Vector3(currentVelocity.X, Target.Velocity.Y, currentVelocity.Y);
		Target.Velocity = MoveVelocity;

		Target.MoveAndSlide();
	}
}
