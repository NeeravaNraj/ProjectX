using Godot;

[GlobalClass]
public partial class Shuriken : Node3D {
	[Signal]
	public delegate void ShurikenHitEventHandler(Vector3 location);

	[Signal]
	public delegate void ShurikenDespawnEventHandler();

	public float MaxSpeed = 90f;
	public float RotationSpeed = 20f;

	public Node3D AttachedTo;
	public Vector3 AttachedLocation = Vector3.Zero;
	public Vector3 Direction = Vector3.Zero;

	private RigidBody3D _body;
	private Sprite3D _grappleSprite;
	private Timer _despawnTimer;

	public override void _Ready() {
		_body = GetNode<RigidBody3D>("ShurikenBody");
		_grappleSprite = GetNode<Sprite3D>("Sprite3D");
		_despawnTimer = GetNode<Timer>("DespawnTimer");
		SetPhysicsProcess(false);
	}

	public void Throw(Vector3 direction) {
		Direction = direction;
		_body.LinearVelocity = -Direction * MaxSpeed;
		_body.AngularVelocity = Vector3.Forward * RotationSpeed;
	}

	public void Illuminate(float angle) {
		Tween tween = CreateTween();
		if (angle < 25f) {
			tween.TweenProperty(_grappleSprite, "modulate", new Color(0.2f, 0.7f, 0.7f, 1.0f), 0.3);
		} else {
			tween.TweenProperty(_grappleSprite, "modulate", new Color(1f, 1f, 1f), 0.3);
		}
	}

	public override void _PhysicsProcess(double delta) {
		if (AttachedTo == null) {
			Despawn();
			return;
		}

		GlobalPosition = AttachedTo.ToGlobal(AttachedLocation);
		_body.GlobalPosition = AttachedTo.ToGlobal(AttachedLocation);
		_grappleSprite.GlobalPosition = AttachedTo.ToGlobal(AttachedLocation);
	}

	private void Stop() {
		_body.Freeze = true;
		_body.LinearVelocity = Vector3.Zero;
		_body.AngularVelocity = Vector3.Zero;
		_body.AddToGroup("pickup");
		_despawnTimer.Start();
	}

	public void OnBodyEntered(Node3D body) {
		Stop();
		_body.CollisionLayer = Utils.GetCollitionLayerByName("interactable").AsUInt32();
		_body.CollisionMask = 0;

		if (body.IsInGroup("enemy")) {
			AttachedTo = body;
			AttachedLocation = body.ToLocal(_body.GlobalPosition);

			Illuminate(0);
			_grappleSprite.GlobalPosition = _body.GlobalPosition;
			_grappleSprite.Visible = true;

			_body.AddToGroup("grapple_points");
			EmitSignal(SignalName.ShurikenHit, body.GlobalPosition);
			SetPhysicsProcess(true);
		}
	}

	public void OnDespawnTimerTimeout() {
		Despawn();
	}

	private void Despawn() {
		_grappleSprite.Visible = false;
		AttachedTo = null;
		SetPhysicsProcess(false);
		EmitSignal(SignalName.ShurikenDespawn);
		_despawnTimer.Stop();
		QueueFree();
	}
}
