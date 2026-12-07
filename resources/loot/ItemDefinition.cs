using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ItemDefinition : Resource {
	[Export]
	public StringName Id;

	[Export]
	public Rarity Rarity;

	[Export]
	public Array<ItemStat> Stats = [];

	[Export]
	public PackedScene ViewScene;
	
	[Export]
	public Texture2D ItemIcon;

	[Export]
	public Script ItemScript;

	public string GetItemNameTrText() {
		return TranslationServer.Translate($"ITEM_{Id.ToString().ToUpper()}_NAME");
	}

	public string GetDescriptionTrText() {
		return TranslationServer.Translate($"ITEM_{Id.ToString().ToUpper()}_DESCRIPTION");
	}
}
