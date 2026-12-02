using Godot;
using Godot.Collections;

[GlobalClass]
public partial class LootPool : Resource {
	[Export]
	public Array<ItemDefinition> Common = [];

	[Export]
	public Array<ItemDefinition> Uncommon = [];

	[Export]
	public Array<ItemDefinition> Rare = [];

	[Export]
	public Array<ItemDefinition> Epic = [];

	[Export]
	public Array<ItemDefinition> Legendary = [];
}
