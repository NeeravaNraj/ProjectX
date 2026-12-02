class_name DebugTrackerRow extends PanelContainer

@onready var key_label: Label = $HBox/Key
@onready var value_label: Label = $HBox/Value

var _key: String = ""
var _value: Variant = null

func setup(key: String, value: Variant) -> void:
	_key = key
	_value = value
	if is_node_ready():
		_apply()

func set_value(value: Variant) -> void:
	_value = value
	if is_node_ready():
		value_label.text = _format(value)

func _ready() -> void:
	_apply()

func _apply() -> void:
	key_label.text = _key
	value_label.text = _format(_value)

func _format(v: Variant) -> String:
	if typeof(v) == TYPE_FLOAT:
		return "%.2f" % v
	return str(v)
