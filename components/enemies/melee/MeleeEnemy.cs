using Godot;

[GlobalClass]
public partial class MeleeEnemy : BaseEnemy {
	private MeleeEnemySkin _enemySkin;
	private HurtBox _hurtbox;
	private HitBox _hitBox;

	public bool CanAttack = true;
	public Vector3 HitDirection = Vector3.Zero;

	public override void _Ready() {
		Init();
		_enemySkin = GetNode<MeleeEnemySkin>("MeleeEnemySkin");
		_hurtbox = GetNode<HurtBox>("Areas/HurtBox");
		_hitBox = GetNode<HitBox>("MeleeEnemySkin/Armature/Skeleton3D/BoneAttachment3D/MeshInstance3D/HitBox");
	}

	public void Lookat(Vector3 dir) {
		dir.Y = 0;
		LookAt(GlobalPosition + dir, Vector3.Up);
	}

	public void LookatPlayer() {
		if (Player == null) {
			return;
		}

		Lookat(Player.GlobalPosition - GlobalPosition);
	}

	public void Attack() {
		VelocityComponent.SetVelocity(Vector3.Zero);
		CanAttack = true;
	}

	public bool Running() {
		SetSpeed(StatOverrides.MoveSpeed);
		Lookat(GetMovementDirection());
		return MoveTowardsTarget();
	}

	public void OnHurtBoxHit(DamagePacket packet) {
		HitDirection = packet.AttackDirection * packet.KnockbackModifier;
		HitDirection = new Vector3(
			HitDirection.X,
			HitDirection.Y + 0.5f * packet.KnockbackModifier,
			HitDirection.Z
		);
		_enemySkin.Stagger();
	}

	public void OnHitBoxAreaEntered(Area3D area) {
		if (!CanAttack) {
			return;
		}

		var packet = GetPacket();
		_hitBox.Attack(packet);
		CanAttack = false;
	}

	public void OnHealthDeath() {
		QueueFree();
	}
}
