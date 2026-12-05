using Godot;

public partial class InteractionDetector : Area3D {
	[Export]	
	public Player Player;

	[Signal]
	public delegate void CanInteractEventHandler(Node3D body);
	
	public override void _Ready() {
	}
	
	public Node3D GetNearestInteractable() {
		Node3D nearestBody = null;
		float nearestDistance = Mathf.Inf;
		var bodies = GetOverlappingBodies();
		
		foreach (Node3D body in bodies) {
			var distance = Player.GlobalPosition.DistanceTo(body.GlobalPosition);
			
			if (distance < nearestDistance) {
				nearestDistance = distance;
				nearestBody = body;
			}
		}
		
		return nearestBody;	
	}
	
	public void OnBodyEntered(Node3D _)	{
		var body = GetNearestInteractable();
		EmitSignal(SignalName.CanInteract, body);
	}
	
	public void OnBodyLeave(Node3D _) {
		var body = GetNearestInteractable();
		EmitSignal(SignalName.CanInteract, body);
	}
}
