using Godot;

[GlobalClass]
public partial class ItemStat : Resource {
	[Export]
	public StatsComponent.StatIdent StatId;

	[Export]
	public StatModifier.ModificationKind Operation;

	/// <summary>Percentage values should be in decimal i.e 10% -&gt; 0.1</summary>
	[Export]
	public float Value;
}
