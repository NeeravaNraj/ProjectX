class_name LootCrate extends StaticBody3D


@onready var animation_player: AnimationPlayer = $Model/AnimationPlayer

var item_scene = preload("res://components/loot/items/primitives/item.tscn")

var _opened := false

func open():
	if _opened: return
	_opened = true
	_launch_item()
	animation_player.play(&"OpenChest")

func _launch_item():
	var item: Item = item_scene.instantiate()
	item.item_def = _get_item()
	item._crate_id = get_rid()
	add_child(item)
	item.global_position = global_position + Vector3.UP * 0.5
	item.linear_velocity = _item_launch_velocity()

func _get_item():
	var item = LootRegistryScene.roll_item(LootRegistry.Rarity.Common)
	return item
	
func _item_launch_velocity():
	return PhysicsUtils.calculate_ballistic_launch_velocity(to_global(Vector3.RIGHT * 2), global_position, 1)
