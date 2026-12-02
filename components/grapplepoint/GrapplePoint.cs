using Godot;

[GlobalClass]
public partial class GrapplePoint : Node3D {
	[Export]
	public bool LandOnTop = true;

	[Export]
	public bool Omnidirectional;

	private Node _detector;

	public override void _Ready() {
		_detector = GetNode("Detector");
		_detector.AddToGroup("grapple_points");
	}

	public void Illuminate(float angle) {
		Tween tween = CreateTween();
		if (angle < 25f) {
			tween.TweenProperty(GetNode("Billboard"), "modulate", new Color(0.2f, 0.7f, 0.7f, 1.0f), 0.3);
		} else {
			tween.TweenProperty(GetNode("Billboard"), "modulate", new Color(1f, 1f, 1f), 0.3);
		}
	}
}
