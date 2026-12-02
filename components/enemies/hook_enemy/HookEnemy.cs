using Godot;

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
		Vector3 target = PredictNextPlayerPosition(Stats.AimPredictionTime);
		_hookLauncher.Shoot(target);
	}

	public void OnHealthDeath() {
		QueueFree();
	}
}
