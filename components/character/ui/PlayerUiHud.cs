using Godot;
using GodotStateCharts;

[GlobalClass]
public partial class PlayerUiHud : CanvasLayer {
	[Export]
	public Player Player;

	private Hud _hud;
	private DebugTracker _debugTracker;
	private Control _stateChartDebugger;

	public DebugTracker DebugTracker => _debugTracker;

	public override void _EnterTree() {
		_hud = GetNode<Hud>("HUD");
		_hud.Player = Player;
	}

	public override void _Ready() {
		_debugTracker = GetNode<DebugTracker>("DebugTracker");
		_stateChartDebugger = GetNode<Control>("StateChartDebugger");
		
		_debugTracker.Visible = false;
		_stateChartDebugger.Visible = false;
	}

	public override void _UnhandledInput(InputEvent @event) {
		if (@event.IsActionPressed("dev_console")) {
			_debugTracker.Visible = !_debugTracker.Visible;
			_stateChartDebugger.Visible = !_stateChartDebugger.Visible;
		}
	}
}
