using Godot;

[Tool]
public partial class LoadFromAgent : BTAction {
	[Export]
	public string PropertyPath;

	[Export]
	public StringName TargetVarName;

	[Export]
	public bool LoadOnTick = false;

	public override void _enter() {
		Load();
	}

	public override Status _tick(double delta) {
		if (!LoadOnTick) {
			return Status.Success;
		}

		Load();
		return Status.Success;
	}

	private void Load() {
		Variant value = Agent.GetIndexed(PropertyPath);
		Blackboard.SetVar(TargetVarName, value);
	}

	public override string _generate_name() {
		return $"Load '{PropertyPath}' from agent into '{TargetVarName}'";
	}
}
