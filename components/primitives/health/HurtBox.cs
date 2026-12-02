using System;
using Godot;

[GlobalClass]
public partial class HurtBox : Area3D {
	[Export]
	public HealthComponent HealthComponent;

	[Signal]
	public delegate void HitEventHandler(DamagePacket packet);

	public override void _Ready() {
		if (HealthComponent == null) {
			throw new InvalidOperationException(
				$"HurtBox requires reference to a Health component to work - {GetPath()}"
			);
		}
	}

	public void Damage(DamagePacket packet) {
		HealthComponent.Damage((int)packet.Damage);
		EmitSignal(SignalName.Hit, packet);
	}
}
