using Godot;
using Godot.Collections;

[GlobalClass]
public partial class HitQuery3D : RefCounted {
	public static readonly uint HurtboxMask = (uint)Utils.GetCollitionLayerByName("HurtBox").AsInt64();

	public static Array<HurtBox> QueryBox(
		PhysicsDirectSpaceState3D space,
		Transform3D queryTransform,
		Vector3 size,
		Array<Rid> exclude = null,
		int maxResults = 32
	) {
		Array<Node3D> nodes = PhysicsUtils.QueryBoxCollision(
			space,
			queryTransform,
			size,
			HurtboxMask,
			exclude,
			maxResults
		);

		var hurtboxes = new Array<HurtBox>();
		foreach (Node3D node in nodes) {
			if (node is HurtBox hurtBox) {
				hurtboxes.Add(hurtBox);
			}
		}

		return hurtboxes;
	}
}
