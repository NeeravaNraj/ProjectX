@tool
extends BTAction


func _enter() -> void:
	agent.Attack()


func _tick(_delta: float) -> Status:
	return SUCCESS
