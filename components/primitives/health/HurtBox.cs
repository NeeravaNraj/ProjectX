using System;
using Godot;

[GlobalClass]
public partial class HurtBox : Area3D {
	[Export]
	public HealthComponent HealthComponent;
	
	[Export]
	public bool AutoSpawnDamageNumber = true;
	
	[Signal]
	public delegate void HitEventHandler(DamagePacket packet);
	
	private PackedScene DamageNumberScene;

	public override void _Ready() {
		if (HealthComponent == null) {
			throw new InvalidOperationException(
				$"HurtBox requires reference to a Health component to work - {GetPath()}"
			);
		}
		
		if (AutoSpawnDamageNumber)
			DamageNumberScene = GD.Load<PackedScene>("res://components/primitives/health/damage_number.tscn");
	}

	public void Damage(DamagePacket packet) {
		HealthComponent.Damage((int)packet.Damage);
		EmitSignal(SignalName.Hit, packet);
		
		SpawnDamageNumber((int)packet.Damage);
	}
	
	private void SpawnDamageNumber(int damageValue) {
		if (!AutoSpawnDamageNumber) return;
		
		var number = DamageNumberScene.Instantiate<DamageNumber>();
		number.Text = damageValue.ToString();

		AddChild(number);
	}
}
