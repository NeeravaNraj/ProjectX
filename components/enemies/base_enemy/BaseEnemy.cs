using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class BaseEnemy : CharacterBody3D {
	[Export]
	public EnemyStats Stats { get; set; }

	[Export]
	public bool Enabled { get; set; } = true;

	[Export]
	public bool Avoidance { get; set; }

	[Signal]
	public delegate void AlertEventHandler(Vector3 currentPosition, Vector3 playerPosition);

	public NavigationAgent3D NavigationAgent;
	public VelocityComponent VelocityComponent;
	public Player Player;
	public DamagePacket Packet;
	public Transform3D SpawnTransform;
	public float Speed;
	public Vector3? LastPlayerPosition;
	public Vector3? LastTargetPosition;
	public PhysicsDirectSpaceState3D SpaceState;
	public Rid NavMap;
	public bool NavMapReady;
	public CollisionShape3D Collider;
	public EnemyAvoidance AvoidanceComponent;
	public List<Type> PreferredAllies = [];

	public float GetVistionRadius() {
		return Stats.VisionDistance;
	}

	public float GetPlayerDistance() {
		if (Player == null) {
			return float.PositiveInfinity;
		}

		return GlobalPosition.DistanceTo(Player.GlobalPosition);
	}

	public Vector3 GetForward() {
		return Transform.Basis.Z.Normalized();
	}

	public Vector3 GetMovementDirection() {
		return Velocity.Normalized() * new Vector3(1.0f, 0f, 1.0f);
	}

	public Variant GetPositionNearAlly() {
		Vector3? best = null;
		float score = float.NegativeInfinity;

		foreach (Node allyNode in Utils.GetInRangeFromGroup(this, "enemy", Stats.PreferredAllyDistance)) {
			if (allyNode is not Node3D ally || !IsPreferredAlly(ally)) {
				continue;
			}

			float distance = GlobalPosition.DistanceTo(ally.GlobalPosition);
			float playerDistance = ally.GlobalPosition.DistanceTo(Player.GlobalPosition);
			float allyScore = -distance * 0.5f + -playerDistance;

			if (allyScore > score) {
				score = allyScore;
				Vector3 direction = GlobalPosition.DirectionTo(ally.GlobalPosition);
				best = direction * Mathf.Max(distance - Stats.MinDistanceFromTarget, 0.0f);
			}
		}

		return best ?? default;
	}

	public Vector3 PredictNextPlayerPosition(float t) {
		return Player.GlobalPosition + (Player.Velocity * t);
	}

	public bool CanAttackPlayer() {
		return GetPlayerDistance() < Stats.AttackRange;
	}

	public Player CanSeePlayer() {
		if (Player == null || GetPlayerDistance() > GetVistionRadius()) {
			return null;
		}

		var query = PhysicsRayQueryParameters3D.Create(GlobalPosition, Player.GlobalPosition);
		Dictionary result = SpaceState.IntersectRay(query);
		if (result.Count == 0) {
			return null;
		}

		return result["collider"].AsGodotObject() as Player;
	}

	public void SetNavigationTargetPosition(Vector3 target) {
		LastTargetPosition = target;
		NavigationAgent.TargetPosition = target;
	}

	public void SetNavigationTarget(Node3D node) {
		SetNavigationTargetPosition(node.GlobalPosition);
	}

	public void SetNavigationTargetToPlayer() {
		LastPlayerPosition = Player.Position;
		SetNavigationTarget(Player);
	}

	public bool MoveTowardsTarget() {
		if (NavigationAgent.IsNavigationFinished()) {
			return false;
		}

		Vector3 nextPathPosition = NavigationAgent.GetNextPathPosition();
		Vector3 direction = GlobalPosition.DirectionTo(nextPathPosition);
		direction.Y = 0.0f;

		VelocityComponent.SetVelocity(direction * Speed);
		return true;
	}

	public Tween LookAtTarget(Vector3 targetPos, float duration = 0.5f) {
		Tween tween = CreateTween();

		Vector3 origin = GlobalTransform.Origin;
		Vector3 dir = targetPos - origin;
		dir.Y = 0;

		if (dir.Length() == 0f) {
			return null;
		}

		dir = dir.Normalized();

		Quaternion from = GlobalTransform.Basis.GetRotationQuaternion();
		Basis targetBasis = Basis.LookingAt(dir, Vector3.Up);
		Quaternion to = targetBasis.GetRotationQuaternion();

		tween.TweenMethod(
			Callable.From<Quaternion>(q => {
				Transform3D gt = GlobalTransform;
				gt.Basis = new Basis(q);
				GlobalTransform = gt;
			}),
			from,
			to,
			duration
		);

		return tween;
	}

	public override void _PhysicsProcess(double delta) {
		if (Avoidance) {
			AvoidanceComponent.PerformAvoidance();
		}
	}

	public void Init() {
		SpawnTransform = Transform;
		SpaceState = GetWorld3D().DirectSpaceState;
		Packet = new DamagePacket(Stats.AttackDamage);
		NavigationAgent = GetNode<NavigationAgent3D>("NavigationAgent3D");
		VelocityComponent = GetNode<VelocityComponent>("VelocityComponent");
		NavigationAgent.TargetDesiredDistance = Stats.MinDistanceFromTarget;
		Player = GetTree().GetFirstNodeInGroup("player") as Player;
		AvoidanceComponent = new EnemyAvoidance(this);

		NavMap = GetWorld3D().NavigationMap;
		NavigationServer3D.MapChanged += OnNavReady;

		if (Avoidance) {
			AvoidanceComponent.InitAvoidance();
		}

		if (!Enabled) {
			ProcessMode = ProcessModeEnum.Disabled;
		}

		System.Diagnostics.Debug.Assert(Player != null, "Expected player to be in 'player' group.");
	}

	private void OnNavReady(Rid mapRid) {
		NavMapReady = true;
	}

	private bool IsPreferredAlly(Node3D node) {
		foreach (Type t in PreferredAllies) {
			if (t.IsInstanceOfType(node)) {
				return true;
			}
		}

		return false;
	}
}
