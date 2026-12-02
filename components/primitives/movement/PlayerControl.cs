using Godot;

[GlobalClass]
public partial class PlayerControl : BaseControl {
	[Export]
	public InputEventAction InputActionUp;

	[Export]
	public InputEventAction InputActionDown;

	[Export]
	public InputEventAction InputActionLeft;

	[Export]
	public InputEventAction InputActionRight;

	[Export]
	public InputEventAction InputActionSprint;

	public override void _Ready() {
		base._Ready();

		if (InputActionUp == null) {
			ResetActionUp();
		}

		if (InputActionDown == null) {
			ResetActionDown();
		}

		if (InputActionLeft == null) {
			ResetActionLeft();
		}

		if (InputActionRight == null) {
			ResetActionRight();
		}

		if (InputActionSprint == null) {
			ResetActionSprint();
		}
	}

	public override void _Process(double delta) {
		VelocityComponent.RawDirection = Input.GetVector(
			InputActionLeft.Action,
			InputActionRight.Action,
			InputActionUp.Action,
			InputActionDown.Action
		);
	}

	public void ResetActionUp() {
		InputActionUp = new InputEventAction {
			Action = DefaultActionUp,
		};
	}

	public void ResetActionDown() {
		InputActionDown = new InputEventAction {
			Action = DefaultActionDown,
		};
	}

	public void ResetActionLeft() {
		InputActionLeft = new InputEventAction {
			Action = DefaultActionLeft,
		};
	}

	public void ResetActionRight() {
		InputActionRight = new InputEventAction {
			Action = DefaultActionRight,
		};
	}

	public void ResetActionSprint() {
		InputActionSprint = new InputEventAction {
			Action = DefaultActionSprint,
		};
	}
}
