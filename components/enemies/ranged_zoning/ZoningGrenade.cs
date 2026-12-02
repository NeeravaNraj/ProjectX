using Godot;

[GlobalClass]
public partial class ZoningGrenade : RigidBody3D {
	private Timer _hitTimer;
	private Timer _despawnTimer;
	public HitBox BulletHitbox;
	private HitBox _explosionArea;
	private MeshInstance3D _visualBody;
	private FogVolume _explosionFog;
	private MeshInstance3D _explosionMesh;
	private CollisionShape3D _explosionCollisionShape;

	private DamagePacket _packet;
	public DamagePacket Packet {
		get => _packet;
		set {
			_packet = value;
			if (BulletHitbox != null) {
				BulletHitbox.DefaultPacket = value;
			}
		}
	}

	public override void _Ready() {
		_hitTimer = GetNode<Timer>("HitTimer");
		_despawnTimer = GetNode<Timer>("DespawnTimer");
		BulletHitbox = GetNode<HitBox>("BulletHitbox");
		_explosionArea = GetNode<HitBox>("ExplosionArea");
		_visualBody = GetNode<MeshInstance3D>("VisualBody");
		_explosionFog = GetNode<FogVolume>("ExplosionFog");
		_explosionMesh = GetNode<MeshInstance3D>("Explosion");
		_explosionCollisionShape = GetNode<CollisionShape3D>("ExplosionArea/CollisionShape3D");

		if (_packet != null) {
			BulletHitbox.DefaultPacket = _packet;
		}

		SetPhysicsProcess(false);
	}

	public void OnBodyEntered(Node body) {
		Freeze = true;
		CollisionMask = 0;
		_visualBody.Visible = false;
		_explosionFog.Visible = true;
		_explosionMesh.Visible = true;
		_explosionArea.Monitoring = true;

		_despawnTimer.Start();
		SetPhysicsProcess(true);

		Tween tween = CreateTween();
		tween.TweenMethod(Callable.From<float>(GrowBlastArea), 0.5f, 5.0f, 0.2f);
	}

	private void GrowBlastArea(float radius) {
		var visualShape = (SphereMesh)_explosionMesh.Mesh;
		var collisionShape = (SphereShape3D)_explosionCollisionShape.Shape;

		collisionShape.Radius = radius;
		visualShape.Radius = radius;
		visualShape.Height = radius * 2f;
		_explosionFog.Size = Vector3.One * radius;
	}

	public async void OnDespawnTimerTimeout() {
		Tween tween = CreateTween();
		tween.TweenMethod(Callable.From<float>(GrowBlastArea), 5.0f, 0.01f, 0.5f);
		await ToSignal(tween, Tween.SignalName.Finished);
		QueueFree();
	}

	public override void _PhysicsProcess(double delta) {
		if (_hitTimer.IsStopped()) {
			_hitTimer.Start();
			_explosionArea.Attack(Packet);
		}
	}
}
