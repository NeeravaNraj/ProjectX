using Godot;

public enum StatIdent {
	// Core
	MaxHealth = 0,
	HealthRegeneration = 1,

	MaxEnergy = 2,
	EnergyGrowthRate = 5,

	MaxMomentum = 3,
	MomentumGrowthTime = 4,
	MomentumGrowthRate = 6,
	
	// Movement
	MoveSpeed = 20,
	DashMoveSpeed = 21,
	MaxDashCharges = 22,
	DashCooldown = 23,

	// Energy growth
	IdleEnergyGrowthFactor = 40,
	MovementEnergyGrowthFactor = 41,
	DashEnergyGrowthFactor = 42,
	JumpEnergyGrowthFactor = 43,
	WallRunEnergyGrowthFactor = 44,
	GrappleEnergyGrowthFactor = 45,
	BoostEnergyGrowthFactor = 46,

	// Momentum growth
	IdleMomentumGrowthFactor = 60,
	BoostMomentumGrowthFactor = 61,
	AttackMomentumGrowthFactor = 62,

	// Jump
	AirJumpMax = 80,
	JumpVelocity = 81,
	WallRunJumpVelocity = 82,

	// Grapple
	GrappleTime = 100,
	MaxGrappleSpeed = 101,
	MinGrappleSpeed = 102,

	// Attack
	AttackDamage = 120,
	AttackRange = 121,
	AttackSpeed = 122,
	CritChance = 123,
	CritDamage = 124,

	// AI / targeting
	VisionDistance = 140,
	AvoidanceSpeed = 141,
	AimPredictionTime = 142,
	MinDistanceFromTarget = 143,
	PreferredAllyDistance = 144,
}

public enum ModificationKind {
	Add,
	AdditivePercentage,
	MultiplicativePercentage,
	MinClamp,
	MaxClamp,
	Override,
}

public static class StatsUtils {
	public static string GetStatTrText(StatIdent stat) {
		var name = stat.ToString().ToSnakeCase().ToUpper();
		return TranslationServer.Translate($"STAT_{name}");
	}
	
	public static string GetModiferFormat(ModificationKind op) {
		var name = op.ToString().ToSnakeCase().ToUpper();
		return TranslationServer.Translate($"STAT_FORMAT_{name}");
	}
}