extends ProgressBar

var health_component: Health

func _ready() -> void:
	assert(health_component, "HealthComponent is needed for Player Health bar.")
	max_value = health_component.max_health
	value = health_component.health

func _on_health_changed(health: int) -> void:
	var tween = create_tween()
	tween.set_ease(Tween.EASE_OUT)
	tween.tween_property(self, "value", health, 0.2)

func _on_max_changed(max: int) -> void:
	max_value = max
