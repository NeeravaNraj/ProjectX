@tool
extends BTCondition

@export var invert: bool = false


func _tick(_delta: float) -> Status:
	var player_visible: bool = agent != null and agent.CanSeePlayer() != null

	if invert:
		player_visible = not player_visible

	if player_visible:
		return SUCCESS
	return FAILURE


func _generate_name() -> String:
	var cond = "is not" if invert else "is"
	return "Check if: 'player' %s 'visible'" % [cond]
