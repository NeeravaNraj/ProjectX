using Godot;
using Godot.Collections;

[GlobalClass]
public partial class PhysicsUtils : Node {
	public static Array<Node3D> QueryBoxCollision(
		PhysicsDirectSpaceState3D space,
		Transform3D queryTransform,
		Vector3 size,
		uint collisionMask,
		Array<Rid> exclude,
		int maxResults
	) {
		var shape = new BoxShape3D {
			Size = size,
		};

		var parameters = new PhysicsShapeQueryParameters3D {
			Shape = shape,
			Transform = queryTransform,
			CollisionMask = collisionMask,
			CollideWithAreas = true,
			CollideWithBodies = true,
			Exclude = exclude ?? [],
		};

		var colliders = new Array<Node3D>();
		var seen = new Dictionary();

		foreach (Dictionary result in space.IntersectShape(parameters, maxResults)) {
			var collider = result["collider"].As<Node3D>();
			if (collider == null) {
				continue;
			}

			ulong id = collider.GetInstanceId();
			if (!seen.ContainsKey(id)) {
				seen[id] = true;
				colliders.Add(collider);
			}
		}

		return colliders;
	}

	public static Vector3 CalculateBallisticLaunchVelocity(Vector3 target, Vector3 origin, float timeToReach) {
		Vector3 gravityVector = Utils.GetGravityVector();
		Vector3 displacement = target - origin;

		return (displacement - 0.5f * gravityVector * timeToReach * timeToReach) / timeToReach;
	}
}
