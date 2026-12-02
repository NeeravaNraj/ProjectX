using Godot;

public partial class JumpPad : Node3D {
	[Export]
	public float JumpPower = 20.0f;

	public void OnEntityDetectorBodyEntered(Node3D body) {
		if (body is not CharacterBody3D) {
			return;
		}

		VelocityComponent velocity = null;
		if (body is Player player) {
			velocity = player.VelocityComponent;
		} else if (body is BaseEnemy enemy) {
			velocity = enemy.VelocityComponent;
		}

		if (velocity == null) {
			return;
		}

		velocity.SetVelocity(GlobalBasis.Y.Normalized() * JumpPower);
	}
}
