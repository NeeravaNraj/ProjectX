using Godot;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class HookEnemy : BaseEnemy {
	private HookLauncher _hookLauncher;

	public bool CanMove = true;

	public override void _Ready() {
		Init();
		_hookLauncher = GetNode<HookLauncher>("HookLauncher");
		PreferredAllies.Add(typeof(MeleeEnemy));
	}

	public void Attack() {
		var aimPredictionTime = Stats.GetBaseValue(StatIdent.AimPredictionTime);
		Vector3 target = PredictNextPlayerPosition(aimPredictionTime);
		_hookLauncher.Shoot(target);
	}

	public void OnHealthDeath() {
		QueueFree();
	}
}
