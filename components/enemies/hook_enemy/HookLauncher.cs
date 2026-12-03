using Godot;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class HookLauncher : Node3D {
	private HookEnemy _hookEnemy;
	private HurtBox _hurtBox;
	private Hook _hook;
	private Line3D _chain;
	private Timer _reelInTimer;

	private Vector3 _targetLocation;
	public Vector3 TargetLocation {
		get => _targetLocation;
		set {
			_t = 0.0f;
			_targetLocation = value;
		}
	}

	public float TargetDistance;
	public float DistanceToTarget;
	public float HookSpeed = 0.5f;
	public bool CanReset = true;

	private float _t;
	private Vector3 _originalRotation;
	private Vector3 _lookAtDirection;

	public override void _Ready() {
		_hookEnemy = GetParent<HookEnemy>();
		_hurtBox = GetNode<HurtBox>("../HurtBox");
		_hook = GetNode<Hook>("Hook");
		_chain = GetNode<Line3D>("Chain");
		_reelInTimer = GetNode<Timer>("ReelInTimer");

		TargetLocation = GlobalPosition;
		_originalRotation = _hook.Rotation;

		_hook.HitBox.Exclude.Add(_hurtBox);
		CallDeferred(MethodName.SetupFromStats);
	}

	private void SetupFromStats() {
		_hook.SetupHitbox(_hookEnemy.Stats.GetBaseValue(StatIdent.AttackDamage));
	}

	public void Shoot(Vector3 target) {
		TargetLocation = target;
		_hookEnemy.CanMove = false;
		_hookEnemy.VelocityComponent.SetSpeed(0);
		TargetDistance = GetDistanceToTarget();
		_lookAtDirection = (GlobalPosition - TargetLocation).Normalized();
	}

	public void ReelIn() {
		CanReset = true;
		TargetLocation = _hookEnemy.GlobalPosition;
	}

	public override void _PhysicsProcess(double delta) {
		ExtendChain();
		MoveTowardsTarget((float)delta);
		DoReelIn();

		if (CanReset) {
			Release();
			Reset();
		}
	}

	private float GetDistanceToTarget() {
		return Mathf.Min(
			(GlobalPosition - TargetLocation).Length(),
			_hookEnemy.Stats.GetBaseValue(StatIdent.AttackRange)
		);
	}

	private void MoveTowardsTarget(float delta) {
		_t += delta * HookSpeed;
		_t = Mathf.Clamp(_t, 0f, 1f);

		float easedT = Mathf.Ease(_t, 0.75f);

		if (TargetLocation != GlobalPosition && DistanceToTarget > 1.0f) {
			_hook.LookAt(_hook.GlobalPosition + _lookAtDirection, Vector3.Up);
		}

		if (_hookEnemy.CanMove) {
			TargetLocation = GlobalPosition;
		}

		_hook.Origin = GlobalPosition;
		_hook.GlobalPosition = _hook.GlobalPosition.Lerp(TargetLocation, easedT);
		DistanceToTarget = _hook.GlobalPosition.DistanceTo(TargetLocation);
	}

	private void DoReelIn() {
		if (DistanceToTarget < 1.0f) {
			if (_reelInTimer.IsStopped()) {
				_reelInTimer.Start();
			}
		} else if (!_reelInTimer.IsStopped()) {
			_reelInTimer.Stop();
		}
	}

	private void Release() {
		if (DistanceToTarget < _hookEnemy.Stats.GetBaseValue(StatIdent.MinDistanceFromTarget)) {
			_hook.Release();
		}
	}

	private void Reset() {
		if (DistanceToTarget > 1f) {
			return;
		}

		_t = 0;
		CanReset = false;
		_chain.Visible = false;
		_hookEnemy.CanMove = true;
		_hook.Position = Vector3.Zero;
		_hook.Rotation = _originalRotation;
		_chain.Endpoint = ToLocal(Vector3.Zero);
	}

	public void OnReelInTimerTimeout() {
		ReelIn();
	}

	private void ExtendChain() {
		if (DistanceToTarget < 0.1f) {
			return;
		}

		_chain.Visible = true;
		_chain.Endpoint = ToLocal(_hook.GlobalPosition);
	}
}
