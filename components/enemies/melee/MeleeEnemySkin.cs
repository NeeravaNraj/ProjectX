using Godot;

[GlobalClass]
public partial class MeleeEnemySkin : Node3D {
	[Export]
	public HurtBox ParentHurtbox;

	[Signal]
	public delegate void AttackFinishedEventHandler();

	[Signal]
	public delegate void SearchFinishedEventHandler();

	public enum MovementStates {
		Idle = 0,
		Running = 1,
	}

	private AnimationTree _animTree;
	private HitBox _hitbox;
	private AnimationNodeStateMachinePlayback _animPlayback;

	public override void _Ready() {
		System.Diagnostics.Debug.Assert(
			ParentHurtbox != null,
			$"parent_hurtbox should be defined in [{GetPath()}]"
		);

		_animTree = GetNode<AnimationTree>("AnimationTree");
		_hitbox = GetNode<HitBox>("Armature/Skeleton3D/BoneAttachment3D/MeshInstance3D/HitBox");
		_animPlayback = (AnimationNodeStateMachinePlayback)_animTree.Get("parameters/playback");

		_animTree.AnimationFinished += OnStateFinished;
		_hitbox.Exclude.Add(ParentHurtbox);
	}

	public void Searching() {
		_animPlayback.Travel("Searching");
	}

	public void Die() {
		_animPlayback.Travel("Dying");
	}

	public void Locomotion(MovementStates state) {
		Tween tween = CreateTween();
		tween.TweenProperty(_animTree, "parameters/Locomotion/blend_position", (float)state, 0.3);
	}

	public void Stagger() {
		int value = GD.RandRange(0, 1);
		_animTree.Set("parameters/Stagger/Blend2/blend_amount", value);
		_animPlayback.Travel("Stagger");
	}

	private void OnStateFinished(StringName name) {
		switch ((string)name) {
			case "Attack":
				EmitSignal(SignalName.AttackFinished);
				break;
			case "Searching":
				EmitSignal(SignalName.SearchFinished);
				break;
		}
	}
}
