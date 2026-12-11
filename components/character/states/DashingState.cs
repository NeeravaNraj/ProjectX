using Godot;

public partial class DashingState : PlayerState {
	private Timer _dashTimer;
	private Tween _brakeTween;
	private float _acceleration;

	public override void _Ready() {
		base._Ready();
		_dashTimer = GetNode<Timer>("DashTimer");
		if (Player != null) {
			Player.Dashed += OnPlayerDashed;
		}
	}

	private void OnPlayerDashed() {
		_brakeTween?.Kill();
		_brakeTween = null;
		_dashTimer.Start();
	}

	public void OnDashingStateEntered() {
		_brakeTween?.Kill();
		_brakeTween = null;

		SetupVelocityForDash();
		float growthFactor = Stats.GetComputedStat(StatIdent.MovementEnergyGrowthFactor);
		StatModifier energyGrowthRate = StatModifier.Flat(this, StatIdent.EnergyGrowthRate, growthFactor);
		Stats.AddModifier(energyGrowthRate);

		_dashTimer.Start();
	}

	public void OnDashingStateExited() {
		RestroreVelocityParameters();
		Stats.RemoveModifiersBySource(this);

		var horizontal = new Vector2(Player.Velocity.X, Player.Velocity.Z);
		if (horizontal.LengthSquared() < 0.01f) {
			return;
		}

		float moveSpeed = Stats.GetComputedStat(StatIdent.MoveSpeed);
		var brakeTarget = new Vector3(
			horizontal.Normalized().X * moveSpeed,
			Player.Velocity.Y,
			horizontal.Normalized().Y * moveSpeed
		);

		_brakeTween?.Kill();
		_brakeTween = CreateTween();
		_brakeTween.SetEase(Tween.EaseType.Out);
		_brakeTween.SetTrans(Tween.TransitionType.Quad);
		_brakeTween.TweenMethod(
			Callable.From((Vector3 velocity) => Player.VelocityComponent.SetVelocity(velocity)),
			Player.Velocity,
			brakeTarget,
			0.1
		);
	}

	public void OnDashTimerTimeout() {
		Player.StateChart.SendEvent("onSkillsNormal");
	}
	
	private void SetupVelocityForDash() {
		var velocity = Player.VelocityComponent;
		velocity.DisableInterpolation = true;
		_acceleration = Player.VelocityComponent.AccelerationCoef;

		velocity.AccelerationModifer = -_acceleration * 0.7f;
		velocity.GravityModifier = -velocity.Gravity;
		velocity.AirborneAccelerationFactorModifier = 1f - velocity.AirborneAccelerationFactor;

	}
	
	private void RestroreVelocityParameters() {
		var velocity = Player.VelocityComponent;
		velocity.DisableInterpolation = false;
		velocity.GravityModifier = 0f;
		velocity.AccelerationModifer = 0f;
		velocity.AirborneAccelerationFactorModifier = 0f;
	}
}
