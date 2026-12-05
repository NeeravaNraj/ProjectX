using Godot;

public partial class InteractionDetector : Area3D {
	[Export]	
	public Player Player;

	[Signal]
	public delegate void InteractableEventHandler();
	
	public override void _Ready() {
	}
	
	public void OnBodyEntered(Node3D body)	{
		if (body is LootCrate) {
			
		} else if (body is Item) {
			
		}
	}
}
