using Godot;
using Godot.Collections;

[GlobalClass]
public partial class LaserBeam : Node3D {
	[Export]
	public bool Enabled = true;

	[Export]
	public float MaxLaserLength = 10000.0f;

	private PhysicsDirectSpaceState3D _spaceState;
	private MeshInstance3D _beamMesh;

	public override void _Ready() {
		_spaceState = GetWorld3D().DirectSpaceState;
		_beamMesh = GetNode<MeshInstance3D>("BeamMesh");
	}

	public override void _PhysicsProcess(double delta) {
		if (!Enabled) {
			if (Visible) {
				Visible = false;
			}

			return;
		}

		if (!Visible) {
			var material = (BaseMaterial3D)_beamMesh.GetActiveMaterial(0);
			Color color = material.AlbedoColor;
			color.A = 0.0f;
			material.AlbedoColor = color;

			Tween tween = CreateTween();
			tween.TweenProperty(material, "albedo_color:a", 1.0f, 2.5);

			Visible = true;
		}

		Vector3 from = GlobalPosition;
		Vector3 to = GlobalPosition + (-GlobalTransform.Basis.Z * MaxLaserLength);
		var query = PhysicsRayQueryParameters3D.Create(from, to);

		Dictionary result = _spaceState.IntersectRay(query);

		float laserLength = MaxLaserLength;
		if (result.Count > 0) {
			laserLength = (result["position"].AsVector3() - GlobalPosition).Length();
		}

		_beamMesh.Position = new Vector3(_beamMesh.Position.X, _beamMesh.Position.Y, -laserLength);
		_beamMesh.Scale = new Vector3(_beamMesh.Scale.X, laserLength * 2.0f, _beamMesh.Scale.Z);
	}
}
