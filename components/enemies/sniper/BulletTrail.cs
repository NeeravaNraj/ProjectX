using Godot;

[GlobalClass]
public partial class BulletTrail : Node3D {
	private MeshInstance3D _trailMesh;

	private float _trailLength;
	public float TrailLength {
		get => _trailLength;
		set {
			_trailLength = value;
			if (_trailMesh == null) {
				_trailMesh = GetNodeOrNull<MeshInstance3D>("TrailMesh");
			}

			if (_trailMesh == null) {
				return;
			}

			_trailMesh.Position = new Vector3(
				_trailMesh.Position.X,
				_trailMesh.Position.Y,
				-_trailLength / 2.0f
			);
			((CylinderMesh)_trailMesh.Mesh).Height = _trailLength;
		}
	}

	public override void _Ready() {
		_trailMesh = GetNode<MeshInstance3D>("TrailMesh");
		FadeOut();
	}

	public void FadeOut() {
		Material mat = _trailMesh.GetActiveMaterial(0);
		Tween tween = CreateTween();
		tween.TweenProperty(mat, "albedo_color:a", 0.0f, 1.0);
		tween.TweenCallback(Callable.From(QueueFree));
	}
}
