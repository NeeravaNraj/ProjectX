class_name Item extends RigidBody3D

@export var float_height: float = 0.1
@export var float_speed: float = 2.0
@export var spin_speed: float = 90.0

@onready var halo: MeshInstance3D = $Halo
@onready var ground_detector: RayCast3D = $GroundDetector

@onready var base_y: float = position.y

const RARITY_COLOR := {
	LootRegistry.Rarity.Common: Color.WHITE_SMOKE,
	LootRegistry.Rarity.Uncommon: Color.GREEN,
	LootRegistry.Rarity.Rare: Color.BLUE,
	LootRegistry.Rarity.Epic: Color.PURPLE,
	LootRegistry.Rarity.Legendary: Color.ORANGE,
}

var item_def: ItemDefinition
var time: float = 0.0
var _floating = false
var _crate_id: RID

func _ready() -> void:
	assert(item_def, "item_def cannot be null")
	ground_detector.add_exception_rid(_crate_id)
	var material := halo.material_override.duplicate() as ShaderMaterial
	halo.material_override = material
	material.set_shader_parameter("intensity", 2.0)
	material.set_shader_parameter("glow_color", RARITY_COLOR[item_def.rarity])
	var scene = item_def.view_scene.instantiate()
	add_child(scene)

func _process(delta: float) -> void:
	if not _floating: return
	time += delta

	global_position.y = base_y + sin(time * float_speed) * float_height
	rotate_y(-deg_to_rad(spin_speed) * delta)


func _physics_process(_delta: float) -> void:
	if _floating: return
	var point = ground_detector.get_collision_point()
	if point:
		_floating = true    
		freeze = true
		base_y = point.y + 0.75
