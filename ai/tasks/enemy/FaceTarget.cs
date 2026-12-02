using Godot;

[Tool]
public partial class FaceTarget : BTDecorator {
	[Export]
	public float TweenDuration = 0.1f;

	public override Status _tick(double delta) {
		Variant targetVariant = Blackboard.GetVar("target_position");
		if (targetVariant.VariantType == Variant.Type.Nil) {
			return Status.Failure;
		}

		var enemy = Agent as BaseEnemy;
		if (enemy == null) {
			return Status.Failure;
		}

		enemy.LookAtTarget(targetVariant.AsVector3(), TweenDuration);

		if (GetChildCount() == 0) {
			return Status.Failure;
		}

		return ExecuteChild(0, delta);
	}
}
