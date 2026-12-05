@tool
extends BTAction

@export var store_var: StringName = &"target_position"

var position = null


func _enter() -> void:
	position = agent.GetPositionNearAlly()

	if typeof(position) != TYPE_VECTOR3:
		position = null
		return

	var player = agent.Player.global_position
	if position.distance_to(player) > agent.GetAttackRange():
		position = null


func _tick(_delta: float) -> Status:
	if position == null:
		return FAILURE
	blackboard.set_var(store_var, position)
	return SUCCESS
