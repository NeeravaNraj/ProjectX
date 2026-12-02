using System.Collections.Generic;
using Godot;

[Tool]
[GlobalClass]
public partial class Line3D : Node3D {
	[Export]
	public Material Material;

	[Export]
	public float Thickness = 0.5f;

	[Export]
	public int Segments = 8;

	[Export]
	public Vector3 Origin = Vector3.Zero;

	[Export]
	public Vector3 Endpoint = Vector3.Up;

	private MeshInstance3D _lineMesh;
	private readonly List<Vector3> _top = [];
	private readonly List<Vector3> _bottom = [];
	private float _length = 1.0f;
	private Vector3 _direction;

	public override void _Ready() {
		_lineMesh = GetNode<MeshInstance3D>("LineMesh");
	}

	public override void _PhysicsProcess(double delta) {
		if (_lineMesh == null) {
			_lineMesh = GetNodeOrNull<MeshInstance3D>("LineMesh");
			if (_lineMesh == null) {
				return;
			}
		}

		GetEndCapVertices();
		DrawSides();
		DrawEnds();
		ApplyMaterials();
	}

	public void GetEndCapVertices() {
		_top.Clear();
		_bottom.Clear();

		if (Origin == Vector3.Zero) {
			Origin = Position;
		}

		Vector3 target = Origin - Endpoint;
		_direction = target.Normalized();
		_length = target.Length();

		Vector3 tangent = _direction.Cross(Vector3.Up);
		if (tangent.Length() == 0f) {
			tangent = _direction.Cross(Vector3.Right);
		}

		tangent = tangent.Normalized();
		Vector3 bitangent = _direction.Cross(tangent).Normalized();

		for (int i = 0; i <= Segments; i++) {
			float angle = Mathf.Tau * i / Segments;
			Vector3 circleOffset = Mathf.Cos(angle) * tangent * Thickness + Mathf.Sin(angle) * bitangent * Thickness;

			_top.Add(Endpoint + circleOffset);
			_bottom.Add(Origin + circleOffset);
		}
	}

	public void DrawSides() {
		var mesh = (ImmediateMesh)_lineMesh.Mesh;

		mesh.ClearSurfaces();
		mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
		for (int i = 0; i <= Segments; i++) {
			Vector3 topV = _top[i];
			Vector3 botV = _bottom[i];
			Vector3 normal = (_top[i] - Endpoint).Normalized();

			mesh.SurfaceSetNormal(normal);
			mesh.SurfaceAddVertex(topV);

			mesh.SurfaceSetNormal(normal);
			mesh.SurfaceAddVertex(botV);
		}

		mesh.SurfaceEnd();
	}

	public void DrawEnds() {
		DrawEndCap(_top, 1);
		DrawEndCap(_bottom, -1);
	}

	public void DrawEndCap(List<Vector3> points, int sign = 1) {
		var mesh = (ImmediateMesh)_lineMesh.Mesh;
		Vector3 center = Endpoint;

		mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
		if (sign == 1) {
			for (int i = 0; i < Segments; i++) {
				AddEndCapTriangle(mesh, center, points[i], points[i + 1], sign);
			}
		} else {
			center = Origin;
			for (int i = Segments; i > 0; i--) {
				AddEndCapTriangle(mesh, center, points[i], points[i - 1], sign);
			}
		}

		mesh.SurfaceEnd();
	}

	public void ApplyMaterials() {
		if (Material == null) {
			return;
		}

		var mesh = (ImmediateMesh)_lineMesh.Mesh;
		mesh.SurfaceSetMaterial(0, Material);
		mesh.SurfaceSetMaterial(1, Material);
		mesh.SurfaceSetMaterial(2, Material);
	}

	private void AddEndCapTriangle(ImmediateMesh mesh, Vector3 center, Vector3 a, Vector3 b, int sign) {
		Vector3 normal = sign * _direction;
		mesh.SurfaceSetNormal(normal);
		mesh.SurfaceAddVertex(center);

		mesh.SurfaceSetNormal(normal);
		mesh.SurfaceAddVertex(a);

		mesh.SurfaceSetNormal(normal);
		mesh.SurfaceAddVertex(b);
	}
}
