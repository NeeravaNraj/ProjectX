using System;
using Godot;

[GlobalClass]
public partial class PlayerFirstPersonRig : Node3D {
	public enum MovementStates {
		Idle = 0,
		Running = 1,
		Falling = -1,
	}

	[Export]
	public CharacterBody3D Player;

	private AnimationTree _animationTree;
	private Timer _fingerTwidleTimer;
	private AnimationNodeStateMachinePlayback _animationPlayback;

	public override void _Ready() {
		_animationTree = GetNode<AnimationTree>("AnimationTree");
		_fingerTwidleTimer = GetNode<Timer>("FingerTwidleTimer");
		_animationPlayback = (AnimationNodeStateMachinePlayback)_animationTree.Get(
			"parameters/StateMachine/playback"
		);
	}

	public void TransitionMovement(MovementStates state) {
		Tween tween = CreateTween();
		tween.TweenProperty(
			_animationTree,
			"parameters/StateMachine/Locomotion/blend_position",
			(float)state,
			0.3
		);
	}

	public void AbortJump() {
		if (_animationPlayback.GetCurrentNode() == "Parry") {
			return;
		}

		_animationTree.Set("parameters/StateMachine/conditions/leave_jump", true);
		_animationPlayback.Travel("Locomotion");
	}

	public void Parry(bool value) {
		if (value) {
			_animationTree.Set("parameters/StateMachine/conditions/leave_parry", false);
			_animationPlayback.Travel("Parry");
		} else {
			_animationPlayback.Travel("Locomotion");
		}
	}

	public void AttachWeapon(Node3D weapon) {
		Node3D weaponSocket = GetNode<Node3D>("%WeaponSocket");
		weaponSocket.AddChild(weapon);

		var grip = weapon.GetNode("%GripPoint") as Marker3D;
		if (grip == null) {
			throw new InvalidOperationException("Cannot attach weapon without grip!");
		}

		Transform3D correction = weaponSocket.GlobalTransform * grip.GlobalTransform.AffineInverse();
		weapon.GlobalTransform = correction * weapon.GlobalTransform;
	}

	public override void _UnhandledInput(InputEvent @event) {
		if (Input.MouseMode != Input.MouseModeEnum.Captured) {
			return;
		}

		if (@event.IsActionPressed("jump")) {
			Jump();
		}

		if (@event.IsActionPressed("left_click")) {
			Attack();
		}

		if (@event.IsActionPressed("inspect")) {
			Inspect();
		}
	}

	public override void _PhysicsProcess(double delta) {
		PlayFingerTwidle();
	}

	private void PlayFingerTwidle() {
		if (!_fingerTwidleTimer.IsStopped()) {
			return;
		}

		_fingerTwidleTimer.WaitTime = (float)GD.RandRange(5.0, 15.0);
		_fingerTwidleTimer.Start();
	}

	private void Attack() {
		int value = GD.RandRange(0, 1);
		_animationTree.Set("parameters/StateMachine/Attack/attack_blend/blend_amount", value);
		_animationPlayback.Travel("Attack");
	}

	private void Jump() {
		if (_animationPlayback.GetCurrentNode() == "Parry") {
			return;
		}

		int value = GD.RandRange(0, 10);
		if (value >= 9) {
			_animationPlayback.Travel("BladeSpin");
		} else {
			_animationTree.Set("parameters/StateMachine/conditions/leave_jump", false);
			_animationPlayback.Travel("Jumping");
		}
	}

	private void Inspect() {
		_animationPlayback.Travel("Inspect");
	}

	private void FireOneshot(string path) {
		_animationTree.Set(path, (int)AnimationNodeOneShot.OneShotRequest.Fire);
	}

	private void FadeOutOneshot(string path) {
		_animationTree.Set(path, (int)AnimationNodeOneShot.OneShotRequest.FadeOut);
	}

	private void AbortOneshot(string path) {
		_animationTree.Set(path, (int)AnimationNodeOneShot.OneShotRequest.Abort);
	}

	public void OnFingerTwidleTimerTimeout() {
		if (_animationPlayback.GetCurrentNode() == "Locomotion") {
			FireOneshot("parameters/finger_twidle_oneshot/request");
		}
	}
}
