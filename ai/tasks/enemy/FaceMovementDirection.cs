using Godot;

[Tool]
public partial class FaceMovementDirection : BTDecorator {
	public override Status _tick(double delta) {
		var enemy = Agent as BaseEnemy;
		if (enemy == null) {
			return Status.Failure;
		}

		Vector3 direction = enemy.GetMovementDirection();
		direction.Y = 0.0f;

		if (direction.Length() > 0.001f) {
			enemy.LookAt(enemy.GlobalPosition + direction, Vector3.Up);
		}

		if (GetChildCount() == 0) {
			return Status.Failure;
		}

		return ExecuteChild(0, delta);
	}
}
