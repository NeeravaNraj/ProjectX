using Godot;

[GlobalClass]
public partial class SniperEnemyStats : Resource {
	[Export]
	public float AttackDamage = 90f;

	[Export]
	public float AimRange = 1000.0f;

	[Export]
	public float MoveSpeed = 5.0f;

	[Export]
	public float ScaredDistance = 10.0f;

	[Export]
	public float ScaredMoveDistance = 2.0f;
}
