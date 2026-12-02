class_name ItemDefinition extends Resource

@export var id: StringName
@export var name: String
@export var description: String
@export var rarity: LootRegistry.Rarity

@export var stats: Array[ItemStat] = []

@export var view_scene: PackedScene

@export var item_script: Script = null
