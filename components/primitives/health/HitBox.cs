using Godot;
using Godot.Collections;

[GlobalClass]
public partial class HitBox : Area3D {
	[Export]
	public bool AutoHit = false;

	[Export]
	public Array<CollisionObject3D> Exclude = [];

	[Signal]
	public delegate void HitEventHandler(HurtBox hurtbox, DamagePacket packet);

	public DamagePacket DefaultPacket;

	public override void _Ready() {
		if (AutoHit) {
			AreaEntered += OnAreaEntered;
		}
	}

	public void Attack(DamagePacket packet) {
		foreach (Area3D body in GetOverlappingAreas()) {
			var hurtbox = body as HurtBox;
			if (hurtbox != null && Exclude.Contains(hurtbox)) {
				continue;
			}

			if (hurtbox != null) {
				hurtbox.Damage(packet);
				EmitSignal(SignalName.Hit, hurtbox, packet);
			}
		}
	}

	private void OnAreaEntered(Area3D area) {
		if (DefaultPacket != null) {
			Attack(DefaultPacket);
		}
	}
}
