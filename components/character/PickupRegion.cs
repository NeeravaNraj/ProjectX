using Godot;

[GlobalClass]
public partial class PickupRegion : Area3D {
	private CharacterBody3D _player;

	public override void _Ready() {
		_player = GetNode<CharacterBody3D>("../..");
	}

	public void OnBodyEntered(Node3D body) {
		if (body.IsInGroup("pickup")) {
			_player.Call("add_item", body.GetParent());
		}
	}
}
