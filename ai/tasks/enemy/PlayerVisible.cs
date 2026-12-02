using Godot;

[Tool]
public partial class PlayerVisible : BTCondition {
	[Export]
	public bool Invert = false;

	public override Status _tick(double delta) {
		var enemy = Agent as BaseEnemy;
		bool playerVisible = enemy != null && enemy.CanSeePlayer() != null;

		if (Invert) {
			playerVisible = !playerVisible;
		}

		return playerVisible ? Status.Success : Status.Failure;
	}

	public override string _generate_name() {
		string cond = Invert ? "is not" : "is";
		return $"Check if: 'player' {cond} 'visible'";
	}
}
