using Godot;

[GlobalClass]
public partial class Hook : Node3D {
	public HitBox HitBox;
	public MeshInstance3D HookArm;
	public Vector3 Origin;
	public Node3D HookedBody;

	public override void _Ready() {
		HitBox = GetNode<HitBox>("HitBox");
		HookArm = GetNode<MeshInstance3D>("ViewModel/HookArm");
	}

	public void SetupHitbox(float damage) {
		var packet = new DamagePacket(damage);
		HitBox.DefaultPacket = packet;
		HitBox.AutoHit = true;
	}

	public void Release() {
		HookedBody = null;
	}

	private void Drag() {
		if (HookedBody == null) {
			return;
		}

		HookedBody.GlobalPosition = GlobalPosition;
	}

	public override void _PhysicsProcess(double delta) {
		Drag();
	}

	public void OnHookBoxBodyEntered(Node3D body) {
		HookedBody = body;
		GlobalPosition = body.GlobalPosition;
	}
}
