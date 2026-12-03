using Godot;
using StatIdent = StatsComponent.StatIdent;

[Tool]
public partial class GetAllyPosition : BTAction {
	[Export]
	public StringName StoreVar = "target_position";

	private Variant _position;

	public override void _enter() {
		var enemy = Agent as BaseEnemy;
		_position = default;
		if (enemy == null) {
			return;
		}

		_position = enemy.GetPositionNearAlly();
		if (_position.VariantType == Variant.Type.Nil) {
			return;
		}

		Vector3 position = _position.AsVector3();
		Vector3 player = enemy.Player.GlobalPosition;
		if (position.DistanceTo(player) > enemy.Stats.GetBaseValue(StatIdent.AttackRange)) {
			_position = default;
		}
	}

	public override Status _tick(double delta) {
		if (_position.VariantType == Variant.Type.Nil) {
			return Status.Failure;
		}

		Blackboard.SetVar(StoreVar, _position);
		return Status.Success;
	}
}
