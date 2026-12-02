using Godot;

[Tool]
public partial class CanAttackPlayer : BTCondition {
	[Export]
	public bool Invert = false;

	public override Status _tick(double delta) {
		var enemy = Agent as BaseEnemy;
		bool canAttack = enemy != null && enemy.CanAttackPlayer();

		if (Invert) {
			canAttack = !canAttack;
		}

		return canAttack ? Status.Success : Status.Failure;
	}

	public override string _generate_name() {
		string cond = Invert ? "cannot" : "can";
		return $"Check if: 'player' {cond} be attacked";
	}
}
