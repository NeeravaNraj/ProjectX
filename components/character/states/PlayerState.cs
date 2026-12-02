using Godot;

[GlobalClass]
public partial class PlayerState : Node {
	public Player Player;
	public StatsComponent Stats;

	public override void _Ready() {
		var actors = GetNodeOrNull("%StateActors") as PlayerStateActor;
		if (actors != null) {
			Player = actors.Player;
			Stats = actors.Stats;
		}
	}
}
