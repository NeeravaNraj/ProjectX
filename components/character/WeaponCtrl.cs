using Godot;
using Godot.Collections;

[GlobalClass]
public partial class WeaponCtrl : Node3D {
	private const float AttackCost = 5f;

	[Export]
	public WeaponDefinition Weapon;

	public Vector3 AttackDirection = Vector3.Zero;

	private Player _player;
	private StatsComponent _stats;
	private Node3D _cameraPivot;
	private PlayerFirstPersonRig _fpRig;

	private bool _canAttack = true;
	private StatModifier _energyDamageMultiplier;

	public override void _Ready() {
		_player = GetParent<Player>();
		_stats = GetNode<StatsComponent>("%StatsComponent");
		_cameraPivot = GetNode<Node3D>("../CameraPivot");
		_fpRig = GetNode<PlayerFirstPersonRig>("../CameraPivot/Camera/FirstPersonRig");

		_energyDamageMultiplier = StatModifier.MultPercent(
			this,
			StatsComponent.StatIdent.AttackDamage,
			-1f
		);
		EquipWeapon();
	}

	public void SwapWeapon(WeaponDefinition weapon) {
		Weapon = weapon;
		EquipWeapon();
	}

	public void Attack() {
		if (!_canAttack) {
			return;
		}

		float damage = _stats.GetComputedStat(StatsComponent.StatIdent.AttackDamage).AsSingle();
		var packet = new DamagePacket(damage, 0.0f, -_player.GetForward());

		var center = new Vector3(
			0.0f,
			Weapon.VerticalOffset,
			-(Weapon.NearOffset + Weapon.MeleeRange.Z * 0.5f)
		);
		Transform3D queryTransform = _cameraPivot.GlobalTransform.TranslatedLocal(center);

		Array<HurtBox> targets = HitQuery3D.QueryBox(_player.SpaceState, queryTransform, Weapon.MeleeRange);

		foreach (HurtBox target in targets) {
			target.Damage(packet);
			OnHit(target, packet);
		}

		StartTimer();
	}

	public override void _PhysicsProcess(double delta) {
		GlobalPosition = _player.GetGlobalTransformInterpolated().Origin;
		_energyDamageMultiplier.Value = _player.StatEnergy.Value - 1f;
	}

	private void EquipWeapon() {
		if (Weapon == null) {
			return;
		}

		var mods = new Array<StatModifier> {
			_energyDamageMultiplier,
			StatModifier.Flat(this, StatsComponent.StatIdent.AttackDamage, Weapon.AttackDamage),
			StatModifier.Flat(this, StatsComponent.StatIdent.AttackSpeed, Weapon.AttackSpeed),
		};
		_stats.AddModifiers(mods);

		var weaponView = Weapon.ViewScene.Instantiate<Node3D>();
		_fpRig.AttachWeapon(weaponView);
	}

	private void OnHit(HurtBox _hurtbox, DamagePacket _packet) {
		_player.StatEnergy.UpdateValue(-AttackCost);
		BuildMomentum();
	}

	private async void BuildMomentum() {
		float attackMomentumGrowthFactor = _stats
			.GetComputedStat(StatsComponent.StatIdent.AttackMomentumGrowthFactor)
			.AsSingle();
		GrowingStatComponent statMomentum = _player.StatMomentum;
		if (statMomentum == null) {
			return;
		}

		statMomentum.GrowthRate = attackMomentumGrowthFactor;
		statMomentum.AllowGrowth = true;
		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		statMomentum.AllowGrowth = false;
	}

	private async void StartTimer() {
		float attackSpeed = _stats.GetComputedStat(StatsComponent.StatIdent.AttackSpeed).AsSingle();
		_canAttack = false;
		await ToSignal(GetTree().CreateTimer(attackSpeed), SceneTreeTimer.SignalName.Timeout);
		_canAttack = true;
	}
}
