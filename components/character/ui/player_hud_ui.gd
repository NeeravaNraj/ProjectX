class_name PlayerUiHud extends CanvasLayer

@export var player: Player

@onready var hud = $HUD
@onready var debug_tracker: DebugTracker = $DebugTracker
@onready var state_chart_debugger = $StateChartDebugger

func _enter_tree() -> void:
	$HUD.player = player

func _unhandled_input(event: InputEvent) -> void:
	
	if event.is_action(&"dev_console"):
		debug_tracker.visible = !debug_tracker.visible
