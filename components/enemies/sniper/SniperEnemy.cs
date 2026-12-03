using Godot;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class SniperEnemy : BaseEnemy {
	private Node3D _aimPointer;
	private Sniper _sniper;

	public override void _Ready() {
		Init();
		_aimPointer = GetNode<Node3D>("AimPointer");
		_sniper = GetNode<Sniper>("AimPointer/Sniper");
	}

	public void BeginAiming() {
		if (!Enabled) {
			return;
		}

		_sniper.BeginAiming();
	}

	public void StopAiming() {
		if (!Enabled) {
			return;
		}

		_sniper.StopAiming();
	}

	public void Aim() {
		if (!Enabled) {
			return;
		}

		var aimTime = Stats.GetBaseValue(StatIdent.AimPredictionTime);
		Vector3 target = PredictNextPlayerPosition(aimTime);
		Vector3 oldRot = _aimPointer.Rotation;
		_aimPointer.LookAt(target);
		Vector3 newRot = _aimPointer.Rotation;
		Vector3 slerped = oldRot.Slerp(newRot, 1.0f);
		_aimPointer.Rotation = slerped;
	}

	public void Attack() {
		if (!Enabled) {
			return;
		}

		HurtBox collider = _sniper.Shoot();
		var packet = GetPacket();
		collider?.Damage(packet);
	}

	public void OnHealthDeath() {
		QueueFree();
	}
}
