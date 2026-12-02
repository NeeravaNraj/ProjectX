using Godot;

[Tool]
public partial class CopyValue : BTAction {
	[Export]
	public StringName Source;

	[Export]
	public StringName Target;

	public override void _enter() {
		Variant value = Blackboard.GetVar(Source);
		Blackboard.SetVar(Target, value);
	}

	public override Status _tick(double delta) {
		return Status.Success;
	}
}
