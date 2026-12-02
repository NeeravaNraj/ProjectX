class_name Hud extends Control

var player: Player

func _enter_tree() -> void:
	$BottomHalf/HealthBar.health_component = player.get_node("Stats/Health")

func _ready() -> void:
	assert(player, "Player is required for HUD.")