using Godot;

public partial class CombatState : PlayerState {
	private bool _held = false;

	public void OnCombatStateUnhandledInput(InputEvent @event) {
		if (Input.IsActionPressed("right_click")) {
			_held = true;
			Player.StateChart.SendEvent("onParry");
		}

		if (_held && Input.IsActionJustReleased("right_click")) {
			_held = false;
			Player.StateChart.SendEvent("onNormal");
		}
	}
}
