using Godot;
using System.Diagnostics;

[Tool]
public partial class WaitVar : BTAction {
	[Export]
	public StringName DurationVar = "";

	[Export]
	public float DefaultValue = 1.0f;

	private float _duration;

	public override void _enter() {
		Variant value = Blackboard.GetVar(DurationVar, DefaultValue);
		Debug.Assert(value.VariantType == Variant.Type.Float);
		_duration = value.AsSingle();
	}

	public override Status _tick(double delta) {
		if (GetElapsedTime() < _duration) {
			return Status.Running;
		}

		return Status.Success;
	}
}
