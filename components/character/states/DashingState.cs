using Godot;
using StatIdent = StatsComponent.StatIdent;

public partial class DashingState : PlayerState {
	private Timer _dashTimer;
	private float _acceleration;

	public override void _Ready() {
		base._Ready();
		_dashTimer = GetNode<Timer>("DashTimer");
	}

	public void OnDashingStateEntered() {
		Player.VelocityComponent.DisableInterpolation = true;
		_acceleration = Player.VelocityComponent.AccelerationCoef;
		Player.VelocityComponent.AccelerationModifer = -_acceleration * 0.7f;
		Player.VelocityComponent.GravityModifier = -Player.VelocityComponent.Gravity;
		Player.VelocityComponent.AirborneAccelerationFactorModifier = 1f - Player.VelocityComponent.AirborneAccelerationFactor;

		float growthFactor = Stats.GetComputedStat(StatsComponent.StatIdent.MovementEnergyGrowthFactor);
		StatModifier energyGrowthRate = StatModifier.Flat(this, StatIdent.EnergyGrowthRate, growthFactor);
		Stats.AddModifier(energyGrowthRate);

		_dashTimer.Start();
	}

	public void OnDashingStateExited() {
		Player.VelocityComponent.DisableInterpolation = false;
		Player.VelocityComponent.GravityModifier = 0f;
		Player.VelocityComponent.AccelerationModifer = 0f;
		Player.VelocityComponent.AirborneAccelerationFactorModifier = 0f;
		Stats.RemoveModifiersBySource(this);

		var horizontal = new Vector2(Player.Velocity.X, Player.Velocity.Z);
		if (horizontal.LengthSquared() < 0.01f) {
			return;
		}

		float moveSpeed = Stats.GetComputedStat(StatsComponent.StatIdent.MoveSpeed);
		var brakeTarget = new Vector3(
			horizontal.Normalized().X * moveSpeed,
			Player.Velocity.Y,
			horizontal.Normalized().Y * moveSpeed
		);

		Tween brakeTween = CreateTween();
		brakeTween.SetEase(Tween.EaseType.Out);
		brakeTween.SetTrans(Tween.TransitionType.Quad);
		brakeTween.TweenMethod(
			Callable.From((Vector3 velocity) => Player.VelocityComponent.SetVelocity(velocity)),
			Player.Velocity,
			brakeTarget,
			0.1
		);
	}

	public void OnDashTimerTimeout() {
		Player.StateChart.SendEvent("onNormal");
	}
}
