class_name ItemStat extends Resource

@export var stat_id: StatsComponent.StatIdent
@export var operation: StatModifier.ModificationKind

## Percentage values should be in decimal i.e 10% -> 0.1
@export var value: float
