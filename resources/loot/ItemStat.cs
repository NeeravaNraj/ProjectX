using Godot;

[GlobalClass]
public partial class ItemStat : Resource {
	[Export]
	public StatIdent StatId;

	[Export]
	public ModificationKind Operation;

	/// <summary>Percentage values should be in decimal i.e 10% -&gt; 0.1</summary>
	[Export]
	public float Value;
	
	public string GetFormatted() {
		var format = StatsUtils.GetModiferFormat(Operation);
		var statName = StatsUtils.GetStatTrText(StatId);
		return string.Format(format, Value, statName);
	}
}
