class_name ReactiveInt extends Reactive


var value: int = 0:
	set(v):
		value = v
		reactive_changed.emit(self)
		return value

func _init(initial_value: int, initial_owner: Reactive = null) -> void:
	super._init(initial_owner)
	value = initial_value
