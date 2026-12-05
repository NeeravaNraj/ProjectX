using Godot;

public partial class InteractionDetector : Area3D {
	[Export]	
	public Player Player;

	[Signal]
	public delegate void CanInteractEventHandler(Node3D body);

	private Node3D _body;
	public Node3D Body {
		get => _body;
		set {
			if (_body != null) _body.TreeExited -= OnBodyTreeExit;
			_body = value;
			if (_body != null) _body.TreeExited += OnBodyTreeExit;
		}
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
		Body = nearestBody;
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
	
	private void OnBodyTreeExit() {
		Body = null;
		EmitSignal(SignalName.CanInteract, Body);
	}
}
