using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ItemDefinition : Resource {
	[Export]
	public StringName Id;

	[Export]
	public string ItemName;

	[Export]
	public string Description;

	[Export]
	public LootRegistry.Rarity Rarity;

	[Export]
	public Array<ItemStat> Stats = [];

	[Export]
	public PackedScene ViewScene;

	[Export]
	public Script ItemScript;
}
