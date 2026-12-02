using Godot;

[GlobalClass]
public partial class DamagePacket : RefCounted {
	public Vector3 AttackDirection = Vector3.Zero;
	public float Damage;
	public float BaseKnockback = 1.5f;
	public float KnockbackModifier = 0.0f;
	public float FlatDamageModifier = 0.0f;

	public DamagePacket() {
	}

	public DamagePacket(
		float damage,
		float knockbackModifier = 20.0f,
		Vector3 attackDirection = default
	) {
		Damage = damage;
		AttackDirection = attackDirection;
		KnockbackModifier = knockbackModifier;
	}
}
