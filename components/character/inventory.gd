class_name Inventory extends Node


@export var player: Player
@export var stats: StatsComponent

class ItemSlot:
	var item: Variant
	var quantity: int
	
	func _init(p_item: Variant, p_quantity: int = 1) -> void:
		item = p_item
		quantity = p_quantity
	
var _inventory: Dictionary[StringName, ItemSlot] = {}

signal item_added(item: ItemSlot)
signal item_updated(item: ItemSlot)
signal item_removed(item: ItemSlot)

func _ready() -> void:
	assert(player, "Inventory needs access Player.")
	assert(stats, "Inventory needs access StatsComponent.")

func pickup(item: ItemDefinition):
	var added = true
	
	if _inventory.has(item.id):
		if _inventory[item.id].quantity < INT16_MAX:
			_inventory[item.id].quantity += 1
			_update_stacks(_inventory[item.id].item)
		else: added = false
	else:
		_inventory[item.id] = ItemSlot.new(item)
		_add_modifiers(_inventory[item.id].item)
		print("PICKED UP ITEM ", item)
		
	return added

func drop(item_id: StringName, quantity: int = 1):
	if not _inventory.has(item_id): return
	var slot = _inventory[item_id]
	
	if slot.quantity - quantity <= 0:
		_inventory.erase(item_id)
		stats.remove_modifiers_by_source(slot.item)
	else:
		slot.quantity -= quantity
		_update_stacks(slot.item, -1)

func _add_modifiers(item_def: ItemDefinition):
	var modifiers: Array[StatModifier] = []	
	
	for stat in item_def.stats:
		var mod = StatModifier.new(item_def, stat.stat_id, stat.operation, stat.value)
		modifiers.append(mod)
	
	stats.add_modifiers(modifiers)

func _update_stacks(item_def: ItemDefinition, value = 1):
	var mods = stats.get_modifiers_by_source(item_def)
	
	for mod in mods:
		mod.stacks += value
