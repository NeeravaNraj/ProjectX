using Godot;

[GlobalClass]
public partial class EnemyStatOverrides : Resource {
	[Export]
	public float AttackDamage = 10f;

	[Export]
	public float AttackRange = 1.5f;

	[Export]
	public float AttackSpeed = 1.0f;

	[Export]
	public float VisionDistance = 50.0f;

	[Export]
	public float MoveSpeed = 8.0f;

	[Export]
	public float SearchSpeed = 6.0f;

	[Export]
	public float AvoidanceSpeed = 8.0f;

	[Export]
	public float AimPredictionTime = 0.0f;

	[Export]
	public float MinDistanceFromTarget = 0.0f;

	[Export]
	public float PreferredAllyDistance = 0.0f;
}
