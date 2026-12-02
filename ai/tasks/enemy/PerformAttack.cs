using Godot;

[Tool]
public partial class PerformAttack : BTAction {
	public override void _enter() {
		Agent.Call("Attack");
	}

	public override Status _tick(double delta) {
		return Status.Success;
	}
}
