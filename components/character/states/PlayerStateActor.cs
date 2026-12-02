using Godot;

[GlobalClass]
public partial class PlayerStateActor : Node {
	[ExportCategory("References")]
	[Export]
	public Player Player;

	[Export]
	public StatsComponent Stats;
}
