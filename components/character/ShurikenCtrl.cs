using Godot;

[GlobalClass]
public partial class ShurikenCtrl : Node3D {
	private const float MaxDistance = 25f;

	private Player _player;
	private Timer _shurikenTimer;
	private Node3D _shurikenSpawn;
	private PackedScene _shurikenScene;

	private Vector3? _grappleLocation;
	private Node3D _currentShuriken;

	public override void _Ready() {
		_player = GetParent<Player>();
		_shurikenTimer = GetNode<Timer>("ShurikenTimer");
		_shurikenSpawn = GetNode<Node3D>("ShurikenSpawnPoint");
		_shurikenScene = GD.Load<PackedScene>("res://components/shuriken/shuriken.tscn");
	}

	public Variant GetGrappleLocation() {
		if (_grappleLocation == null) return default;

		Vector3 grapplePosition = GetHeightAdjustedLocation();
		Vector3 direction = (grapplePosition - _player.GlobalPosition).Normalized();
		float distance = (_grappleLocation.Value - _player.GlobalPosition).Length();

		if (distance > MaxDistance) return default;

		return new Godot.Collections.Array { direction, distance };
	}

	public void ThrowShuriken() {
		if (!_shurikenTimer.IsStopped()) {
			return;
		}

		Vector3 direction = _player.GetForward();
		var shuriken = _shurikenScene.Instantiate<Shuriken>();
		AddChild(shuriken);
		_currentShuriken = shuriken;

		shuriken.ShurikenHit += OnShurikenHit;
		shuriken.ShurikenDespawn += OnShurikenDespawn;

		shuriken.Visible = true;
		shuriken.TopLevel = true;
		Transform3D transform = shuriken.Transform;
		transform.Origin = _shurikenSpawn.GlobalPosition;
		shuriken.Transform = transform;

		shuriken.Throw(direction);
		_shurikenTimer.Start();
	}

	public void PickupShuriken(Node3D shuriken) {
		_grappleLocation = null;
		if (shuriken == null) {
			return;
		}

		_currentShuriken = null;
		_shurikenTimer.Stop();
		shuriken.QueueFree();
	}

	public override void _PhysicsProcess(double delta) {
		if (_currentShuriken is not Shuriken shuriken) {
			return;
		}

		float distance = GetDistance();
		shuriken.Illuminate(distance < MaxDistance ? 0f : 100f);
	}

	private float GetDistance() {
		if (_grappleLocation == null) {
			return 100f;
		}

		return (_grappleLocation.Value - _player.GlobalPosition).Length();
	}

	private Vector3 GetHeightAdjustedLocation() {
		Vector3 grapplePosition = _grappleLocation.Value;
		grapplePosition.Y += _player.GetHeight() * 1.5f;
		return grapplePosition;
	}

	private void OnShurikenHit(Vector3 location) {
		_grappleLocation = location;
		_player.EmitSignal(Player.SignalName.Attack);
	}

	private void OnShurikenDespawn() {
		_grappleLocation = null;
		_currentShuriken = null;
	}
}
