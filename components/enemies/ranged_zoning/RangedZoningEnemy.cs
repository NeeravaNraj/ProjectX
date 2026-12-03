using Godot;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class RangedZoningEnemy : BaseEnemy {
	private MeshInstance3D _gun;
	private GrenadeLauncher _grenadeLauncher;

	public override void _Ready() {
		Init();
		_gun = GetNode<MeshInstance3D>("ViewModel/Gun");
		_grenadeLauncher = GetNode<GrenadeLauncher>("GrenadeLaunchCtrl");
	}

	public void Aim() {
		var aimTime = Stats.GetBaseValue(StatIdent.AimPredictionTime);
		Vector3 target = PredictNextPlayerPosition(aimTime);
		float pitch = _grenadeLauncher.GetPitch(target);
		_gun.Rotation = new Vector3(-pitch, _gun.Rotation.Y, _gun.Rotation.Z);
	}

	public void Attack() {
		if (!Enabled) {
			return;
		}

		var aimTime = Stats.GetBaseValue(StatIdent.AimPredictionTime);
		Vector3 target = PredictNextPlayerPosition(aimTime);
		_grenadeLauncher.Launch(target);
	}

	public void OnHealthDeath() {
		QueueFree();
	}
}
