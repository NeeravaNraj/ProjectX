using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Sniper : Node3D {
	[Export]
	public float Range = 10000.0f;

	private PhysicsDirectSpaceState3D _spaceState;
	private LaserBeam _laserBeam;
	private Marker3D _bulletOrigin;
	private PackedScene _bulletTrailScene;

	public override void _Ready() {
		_spaceState = GetWorld3D().DirectSpaceState;
		_laserBeam = GetNode<LaserBeam>("LaserOrigin/LaserBeam");
		_bulletOrigin = GetNode<Marker3D>("BulletOrigin");
		_bulletTrailScene = GD.Load<PackedScene>("res://components/enemies/sniper/bullet_trail.tscn");
		_laserBeam.MaxLaserLength = Range;
	}

	public void BeginAiming() {
		_laserBeam.Enabled = true;
	}

	public void StopAiming() {
		_laserBeam.Enabled = false;
	}

	public HurtBox Shoot() {
		uint wallCollisionLayer = Utils.GetCollitionLayerByName("world").AsUInt32();
		uint hurtBoxCollisionLayer = Utils.GetCollitionLayerByName("hurtbox").AsUInt32();
		System.Diagnostics.Debug.Assert(hurtBoxCollisionLayer != 0);

		Vector3 from = _bulletOrigin.GlobalPosition;
		Vector3 to = from + (-_bulletOrigin.GlobalBasis.Z * Range);
		var query = PhysicsRayQueryParameters3D.Create(
			from,
			to,
			wallCollisionLayer | hurtBoxCollisionLayer
		);
		query.CollideWithAreas = true;

		Dictionary result = _spaceState.IntersectRay(query);

		float distance = Range;
		GodotObject collider = null;
		if (result.Count > 0) {
			distance = _bulletOrigin.GlobalPosition.DistanceTo(result["position"].AsVector3());
			collider = result["collider"].AsGodotObject();
		}

		var trailInstance = _bulletTrailScene.Instantiate<BulletTrail>();
		GetTree().CurrentScene.AddChild(trailInstance);
		trailInstance.GlobalTransform = _bulletOrigin.GlobalTransform;
		trailInstance.TrailLength = distance * 2.0f;

		return collider as HurtBox;
	}
}
