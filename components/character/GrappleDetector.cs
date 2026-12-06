using Godot;
using Godot.Collections;
using System.Collections.Generic;

[GlobalClass]
public partial class GrappleDetector : Area3D {
	private Player _player;
	private readonly List<Node3D> _interactiblesInRange = [];

	public override void _Ready() {
		_player = GetNode<Player>("../..");
	}

	public void OnAreaEntered(Area3D area) {
		if (area.IsInGroup("grapple_points")) {
			_interactiblesInRange.Add(area);
		}
	}

	public void OnAreaExited(Area3D area) {
		_interactiblesInRange.Remove(area);
		area.GetParent().Call("Illuminate", 90.0f);
	}

	public override void _Process(double delta) {
		foreach (Node3D d in _interactiblesInRange) {
			float value = GetLookatValue(d);
			d.GetParent().Call("Illuminate", value);
		}
	}

	public Variant GetClosestGrapplePoint() {
		Vector3 forward = _player.GetForward();

		float closest = float.PositiveInfinity;
		bool canGrapple = false;
		Vector3 best = Vector3.Zero;
		float grapplePointDistance = 1.0f;

		foreach (Node3D d in _interactiblesInRange) {
			Node gp = d.GetParent();
			Node3D cameraAnchor = _player.CameraAnchor;
			Vector3 head = cameraAnchor.GlobalPosition;
			Vector3 direction = (head - d.GlobalPosition).Normalized();
			float angle = Mathf.RadToDeg(direction.AngleTo(forward));

			if (angle < 25 && angle < closest) {
				Vector3 grappleDirection = direction;

				Variant landOnTop = gp.Get("LandOnTop");
				if (landOnTop.VariantType != Variant.Type.Nil && landOnTop.AsBool()) {
					grappleDirection = GetHeightAdjustedDirection(d);
				}

				closest = angle;
				best = -grappleDirection;
				canGrapple = RaycastToGrapple(head, d.GlobalPosition) == d;
				grapplePointDistance = (d.GlobalPosition - _player.GlobalPosition).Length();
			}
		}

		if (canGrapple && best != Vector3.Zero && closest < 25) {
			return new Array { best, grapplePointDistance };
		}

		return default;
	}

	private float GetLookatValue(Node3D d) {
		Vector3 forward = _player.GetForward();
		Node3D cameraAnchor = _player.CameraAnchor;
		Vector3 headPosition = cameraAnchor.GlobalPosition;
		Vector3 direction = (headPosition - d.GlobalPosition).Normalized();
		return Mathf.RadToDeg(forward.AngleTo(direction));
	}

	private Vector3 GetHeightAdjustedDirection(Node3D d) {
		Vector3 grapplePosition = d.GlobalPosition;
		grapplePosition.Y += _player.GetHeight() * 1.5f;
		return (_player.GlobalPosition - grapplePosition).Normalized();
	}

	private Area3D RaycastToGrapple(Vector3 from, Vector3 to) {
		uint mask = (uint)Utils.GetCollitionLayerByName("interactable").AsInt64();
		var raycastQuery = PhysicsRayQueryParameters3D.Create(from, to, mask);
		raycastQuery.CollideWithAreas = true;

		Dictionary result = _player.SpaceState.IntersectRay(raycastQuery);
		return result.TryGetValue("collider", out Variant collider)
			? collider.AsGodotObject() as Area3D
			: null;
	}
}
