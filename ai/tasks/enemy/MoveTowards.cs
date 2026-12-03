using Godot;
using StatIdent = StatsComponent.StatIdent;

[Tool]
public partial class MoveTowards : BTAction {
	private float _speed = 1.0f;

	public override void _enter() {
		_speed = Blackboard.GetVar("move_speed").AsSingle();
	}

	public override Status _tick(double delta) {
		var enemy = Agent as BaseEnemy;
		if (enemy == null) {
			return Status.Failure;
		}

		Vector3 target = Blackboard.GetVar("target_position").AsVector3();
		enemy.SetNavigationTargetPosition(target);
		enemy.Stats.SetBaseStatValue(StatIdent.MoveSpeed, _speed);
		bool moved = enemy.MoveTowardsTarget();

		return moved ? Status.Running : Status.Success;
	}
}
