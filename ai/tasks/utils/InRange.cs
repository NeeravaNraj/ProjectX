using Godot;

[Tool]
public partial class InRange : BTCondition {
	[Export]
	public float MaxDistValue = 5.0f;

	[Export]
	public float MinDistValue = 0.0f;

	[Export]
	public StringName TargetVar;

	private float _maxSquared;
	private float _minSquared;

	public override void _setup() {
		_maxSquared = MaxDistValue * MaxDistValue;
		_minSquared = MinDistValue * MinDistValue;
	}

	public override Status _tick(double delta) {
		Variant targetVariant = Blackboard.GetVar(TargetVar, default);
		var target = targetVariant.AsGodotObject() as Node3D;
		if (!GodotObject.IsInstanceValid(target)) {
			return Status.Failure;
		}

		var agent3D = Agent as Node3D;
		if (agent3D == null) {
			return Status.Failure;
		}

		float dist = agent3D.GlobalPosition.DistanceSquaredTo(target.GlobalPosition);
		if (!Utils.InRange(dist, _minSquared, _maxSquared)) {
			return Status.Failure;
		}

		return Status.Success;
	}
}
