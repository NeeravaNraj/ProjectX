using Godot;

[Tool]
public partial class CooldownVar : BTDecorator {
	[Export]
	public StringName DurationVar = "";

	[Export]
	public float DefaultValue = 1.0f;

	[Export]
	public bool ProcessPause = false;

	[Export]
	public bool TriggerOnFailure = false;

	private SceneTreeTimer _timer;
	private float _duration;
	private bool _running;

	public override void _enter() {
		Variant value = Blackboard.GetVar(DurationVar, DefaultValue, false);
		if (value.VariantType == Variant.Type.Nil) {
			GD.PushWarning(
				$"Could not find blackboard variable '{DurationVar}' setting default value '{DefaultValue}'"
			);
			_duration = DefaultValue;
		} else {
			System.Diagnostics.Debug.Assert(value.VariantType == Variant.Type.Float);
			_duration = value.AsSingle();
		}
	}

	public override Status _tick(double delta) {
		if (GetChildCount() == 0) {
			GD.PushError("CooldownVar has no child.");
			return Status.Failure;
		}

		if (_running) {
			return Status.Failure;
		}

		Status status = ExecuteChild(0, delta);
		if (status == Status.Success || (TriggerOnFailure && status == Status.Failure)) {
			Chill();
		}

		return status;
	}

	private void Chill() {
		_running = true;
		if (_timer != null && GodotObject.IsInstanceValid(_timer)) {
			_timer.TimeLeft = _duration;
		} else {
			_timer = Agent.GetTree().CreateTimer(_duration, ProcessPause);
			if (_timer == null) {
				GD.PushError("Failed to create timer in CooldownVar");
				return;
			}

			_timer.Timeout += OnTimeout;
		}
	}

	private void OnTimeout() {
		if (_timer != null && GodotObject.IsInstanceValid(_timer)) {
			_timer.Timeout -= OnTimeout;
		}

		_timer = null;
		_running = false;
	}

	public override string _generate_name() {
		Variant value = DurationVar != default && DurationVar != ""
			? DurationVar
			: DefaultValue;
		return $"Cooldown: '{value}'";
	}
}
