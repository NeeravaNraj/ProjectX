using Godot;

[GlobalClass]
public partial class PlayerStats : Resource {
	[Export]
	public float MoveSpeed = 12.0f;

	[Export]
	public float DashMoveSpeed = 35.0f;

	[Export]
	public int AirJumpMax = 0;

	[Export]
	public float JumpVelocity = 12.0f;

	[Export]
	public float WallRunJumpVelocity = 16.0f;

	[Export]
	public float GrappleTime = 0.32f;

	[Export]
	public float MaxGrappleSpeed = 38.0f;

	[Export]
	public float MinGrappleSpeed = 30.0f;

	[Export]
	public float IdleEnergyGrowthFactor = -0.1f;

	[Export]
	public float MovementEnergyGrowthFactor = 0.025f;

	[Export]
	public float DashEnergyGrowthFactor = 0.05f;

	[Export]
	public float JumpEnergyGrowthFactor = 0.06f;

	[Export]
	public float WallRunEnergyGrowthFactor = 0.08f;

	[Export]
	public float GrappleEnergyGrowthFactor = 0.1f;

	[Export]
	public float BoostEnerygyGrowthFactor = 0.15f;

	[Export]
	public float IdleMomentumGrowthFactor = -0.1f;

	[Export]
	public float BoostMomentumGrowthFactor = -0.1f;

	[Export]
	public float AttackMomentumGrowthFactor = 0.2f;
}
