using Godot;

[Tool]
[GlobalClass]
public partial class ChainLinkBarrier : Node3D {
	private Vector2 _size = Vector2.One;

	[Export]
	public Vector2 Size {
		get => _size;
		set {
			float xVal = Mathf.Max(0.0f, value.X);
			float yVal = Mathf.Max(0.0f, value.Y);
			_size = new Vector2(xVal, yVal);
			UpdateTiles();
			UpdateConfigurationWarnings();
		}
	}

	public override void _Ready() {
		UpdateTiles();
	}

	public override string[] _GetConfigurationWarnings() {
		if (_size.X <= 0.001f || _size.Y <= 0.001f) {
			return [
				"The tile size is too small or zero! The mesh and collision shape will be invisible or broken."
			];
		}

		return [];
	}

	public void UpdateTiles() {
		if (!Engine.IsEditorHint() && !IsInsideTree()) {
			return;
		}

		if (!HasNode("Mesh") || !HasNode("StaticBody/Collider")) {
			return;
		}

		var meshNode = GetNode<MeshInstance3D>("Mesh");
		var colliderNode = GetNode<CollisionShape3D>("StaticBody/Collider");

		if (meshNode.Mesh is QuadMesh quad) {
			quad.Size = _size;
		} else if (meshNode.Mesh is PlaneMesh plane) {
			plane.Size = _size;
		}

		if (colliderNode.Shape is BoxShape3D box) {
			box.Size = new Vector3(_size.X, box.Size.Y, _size.Y);
		}
	}
}
