using Godot;

[GlobalClass]
public partial class TargetDummy : Node3D {
	private HealthComponent _health;

	public override void _Ready() {
		_health = GetNode<HealthComponent>("Health");
	}

	public void OnHurtBoxHit(DamagePacket packet) {
		_health.Heal((int)packet.Damage);
		GD.Print($"Hit: Damage '{packet.Damage}'");
	}
}
