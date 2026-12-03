using Godot;

[GlobalClass]
public partial class GrenadeLauncher : Node3D {
	private RangedZoningEnemy _parent;
	private Marker3D _bulletSpawner;
	private PackedScene _grenadeScene;

	public float TimeToReach = 1.0f;

	public override void _Ready() {
		_parent = GetParent<RangedZoningEnemy>();
		_bulletSpawner = GetNode<Marker3D>("../ViewModel/Gun/MeshInstance3D/BulletSpawner");
		_grenadeScene = GD.Load<PackedScene>("res://components/enemies/ranged_zoning/zoning_grenade.tscn");
	}

	public void Launch(Vector3 target) {
		var grenade = _grenadeScene.Instantiate<ZoningGrenade>();
		AddChild(grenade);
		grenade.TopLevel = true;
		grenade.BulletHitbox.Exclude.Add(_parent);
		grenade.AddCollisionExceptionWith(_parent);
		grenade.Packet = new DamagePacket(_parent.Stats.GetBaseValue(StatsComponent.StatIdent.AttackDamage));
		grenade.GlobalPosition = _bulletSpawner.GlobalPosition;
		grenade.LinearVelocity = GetLaunchVelocity(target);
	}

	public Vector3 GetLaunchVelocity(Vector3 target) {
		return PhysicsUtils.CalculateBallisticLaunchVelocity(target, GlobalPosition, TimeToReach);
	}

	public float GetPitch(Vector3 target) {
		Vector3 shootVelocity = GetLaunchVelocity(target);
		float horizontalVelocity = new Vector3(shootVelocity.X, 0.0f, shootVelocity.Z).Length();
		return Mathf.Atan2(shootVelocity.Y, horizontalVelocity);
	}

	public float GetProjectileSpeed(Vector3 target) {
		Vector3 startingPosition = _bulletSpawner.GlobalPosition;
		float distance = startingPosition.DistanceTo(target);
		return distance / TimeToReach;
	}
}
