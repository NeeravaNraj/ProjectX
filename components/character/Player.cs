using System;
using Godot;
using Godot.Collections;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class Player : CharacterBody3D {
	[Export]
	public PlayerStats PlayerStats;

	[ExportGroup("Camera")]
	[Export(PropertyHint.Range, "0.0,1.0")]
	public float MouseSens = 0.0025f;

	public Camera3D Camera;
	public CameraPivot CameraPivot;
	public GrappleDetector GrappleDetector;
	public Node3D CameraAnchor;
	public PlayerFirstPersonRig FpRig;
	public GodotStateCharts.StateChart StateChart { get; private set; }
	public ShurikenCtrl ShurikenCtrl;
	public GrowingStatComponent StatEnergy;
	public GrowingStatComponent StatMomentum;
	public HurtBox HurtBox;
	public WeaponCtrl WeaponCtrl;
	public Inventory Inventory;
	public PlayerUiHud PlayerHudUi;
	public HealthComponent Health;
	public StatsComponent Stats;
	public VelocityComponent VelocityComponent;

	public Vector3 SpawnPoint = Vector3.Zero;
	public PhysicsDirectSpaceState3D SpaceState;

	private uint _interactableMask;

	[Signal]
	public delegate void GrappledEventHandler();

	public void Sprint() {
		float value = Stats.GetComputedStat(StatsComponent.StatIdent.MoveSpeed);
		VelocityComponent.SetSpeed(value);
	}

	public void Dash() {
		Vector2 rawDirection = VelocityComponent.RawDirection;
		float pitch = CameraPivot.CurrentRotation.X / 1.6f;
		pitch = Mathf.Clamp(pitch, -0.2f, 0.2f);
		Vector3 direction = Transform.Basis * new Vector3(rawDirection.X, pitch, rawDirection.Y);

		if (IsOnFloor()) {
			Vector3 floorNormal = GetFloorNormal();
			direction = direction.Slide(floorNormal).Normalized();
		}

		float value = Stats.GetComputedStat(StatsComponent.StatIdent.DashMoveSpeed);
		VelocityComponent.SetVelocity(direction * value);
	}

	public void Jump() {
		float value = Stats.GetComputedStat(StatsComponent.StatIdent.JumpVelocity);
		VelocityComponent.AddImpulse(Vector3.Up, value);
	}

	public void Grapple(Vector3 direction, float speed) {
		Velocity = Vector3.Zero;
		VelocityComponent.AddImpulse(direction, speed);
	}

	public Vector3 GetForward() {
		return Camera.GlobalTransform.Basis.Z.Normalized();
	}

	public float GetHeight() {
		var shape = GetNode<CollisionShape3D>("Shape").Shape as CapsuleShape3D;
		return shape.Height + shape.Radius * 2.0f;
	}

	public void AddItem(Node3D node) {
		ShurikenCtrl.PickupShuriken(node);
	}

	public override void _Ready() {
		if (PlayerStats == null) {
			throw new InvalidOperationException("Cannot instantiate Player without PlayerStats resource.");
		}

		Camera = GetNode<Camera3D>("%Camera");
		CameraPivot = GetNode<CameraPivot>("%CameraPivot");
		CameraAnchor = GetNode<Node3D>("CameraControlAnchor");
		FpRig = GetNode<PlayerFirstPersonRig>("CameraPivot/Camera/FirstPersonRig");

		StateChart = GodotStateCharts.StateChart.Of(GetNode("%StateChart"));

		ShurikenCtrl = GetNode<ShurikenCtrl>("ShurikenCtrl");
		GrappleDetector = GetNode<GrappleDetector>("%GrappleDetector");

		StatEnergy = GetNode<GrowingStatComponent>("Stats/Energy");
		StatMomentum = GetNode<GrowingStatComponent>("Stats/Momentum");

		HurtBox = GetNode<HurtBox>("Areas/HurtBox");
		Health = GetNode<HealthComponent>("Stats/Health");
		Inventory = GetNode<Inventory>("Stats/Inventory");
		Stats = GetNode<StatsComponent>("%StatsComponent");
		VelocityComponent = GetNode<VelocityComponent>("%Velocity");

		WeaponCtrl = GetNode<WeaponCtrl>("WeaponCtrl");
		PlayerHudUi = GetNode<PlayerUiHud>("PlayerHudUI");

		_interactableMask = (uint)Utils.GetCollitionLayerByName("Interactable").AsInt64();

		SpaceState = GetWorld3D().DirectSpaceState;
		SpawnPoint = GlobalPosition;
		VelocityComponent.Speed = Stats.GetComputedStat(StatsComponent.StatIdent.MoveSpeed);

		Health.Death += OnHealthDeath;
		StatMomentum.ReachedMin += OnMomentumReachedMin;
	}

	public override void _PhysicsProcess(double delta) {
		DebugTracker debugTracker = PlayerHudUi.DebugTracker;
		debugTracker.Track("Energy", StatEnergy.Value);
		debugTracker.Track("Latent momentum", StatMomentum.Value);
		debugTracker.Track("Velocity", Velocity);
		debugTracker.Track("Deceleration", VelocityComponent.DecelerationCoef);

		VelocityComponent.SetSpeedModifier(StatEnergy.Value * 0.5f);
		VelocityComponent.DecelerationCoef = VelocityComponent.GetSpeed() * 2f;
	}

	public override void _UnhandledInput(InputEvent @event) {
		if (@event.IsActionPressed("left_click")) {
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}

		if (@event.IsActionPressed("ui_cancel")) {
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}

		if (@event.IsActionPressed("shuriken")) {
			ShurikenCtrl.ThrowShuriken();
		}

		if (@event.IsActionPressed("interact")) {
			Interact();
		}

		if (@event.IsActionPressed("boost")) {
			EnterBoost();
		}

		if (@event.IsActionPressed("left_click")) {
			WeaponCtrl.Attack();
		}

		if (@event.IsActionPressed("dash")) {
			Dash();
			StateChart.SendEvent("onDashing");
		}
	}

	private void Interact() {
		var size = new Vector3(2.0f, 1f, 2.0f);
		var center = new Vector3(0.0f, 0.3f, -(1.3f + size.Z * 0.5f));
		Transform3D queryTransform = CameraPivot.GlobalTransform.TranslatedLocal(center);
		Array<Node3D> targets = PhysicsUtils.QueryBoxCollision(
			SpaceState,
			queryTransform,
			size,
			_interactableMask,
			[],
			32
		);

		foreach (Node3D target in targets) {
			if (target is LootCrate lootCrate) {
				lootCrate.Open();
				return;
			}

			if (target is Item item) {
				GD.Print("PICKUP TRY");
				Inventory.Pickup(item.ItemDef);
				item.QueueFree();
				return;
			}
		}

		TryGrapple();
	}

	private async void TryGrapple() {
		float overrideMax = 50f;
		float overrideMin = 0f;

		Variant data = ShurikenCtrl.GetGrappleLocation();

		if (data.VariantType == Variant.Type.Nil) {
			data = GrappleDetector.GetClosestGrapplePoint();
			overrideMax = Stats.GetBaseValue(StatsComponent.StatIdent.MaxGrappleSpeed);
			overrideMin = Stats.GetBaseValue(StatsComponent.StatIdent.MinGrappleSpeed);
		}

		if (data.VariantType == Variant.Type.Nil) {
			return;
		}

		Godot.Collections.Array arr = data.AsGodotArray();
		Vector3 direction = arr[0].AsVector3();
		float distance = arr[1].AsSingle();
		float speed = Mathf.Clamp(
			distance / Stats.GetBaseValue(StatsComponent.StatIdent.GrappleTime),
			overrideMin,
			overrideMax
		);

		if (direction != Vector3.Zero && distance >= 5f) {
			Grapple(direction, speed);
			await ToSignal(GetTree().CreateTimer(0.015), SceneTreeTimer.SignalName.Timeout);
			EmitSignal(SignalName.Grappled);
			StateChart.CallDeferred(
				GodotStateCharts.StateChart.MethodName.SendEvent,
				"onGrapple"
			);
		}
	}

	public void BuildMomentum(Nullable<float> duration = null) {
		var growthFactor = Stats.GetComputedStat(StatIdent.AttackMomentumGrowthFactor);
		var growthDuration = duration ?? Stats.GetComputedStat(StatIdent.MomentumGrowthTime);

		StatMomentum.GrowthRate = growthFactor;
		StatMomentum.EnableGrowthForDuration(growthDuration);
	}

	public void EnterBoost() {
		float boostEnergyGrowthFactor = Stats.GetComputedStat(StatsComponent.StatIdent.BoostEnergyGrowthFactor);
		float boostMomentumGrowthFactor = Stats.GetComputedStat(StatsComponent.StatIdent.BoostMomentumGrowthFactor);

		StatEnergy.GrowthRateModifier = StatEnergy.MaxValue * boostEnergyGrowthFactor;
		StatMomentum.GrowthRate = StatMomentum.MaxValue * boostMomentumGrowthFactor;
		StatMomentum.AllowGrowth = true;
	}

	public void ExitBoost() {
		StatEnergy.GrowthRateModifier = 0.0f;
		StatMomentum.AllowGrowth = false;
	}

	public void OnMomentumReachedMin(float value) {
		ExitBoost();
	}

	public void OnHealthDeath() {
		GlobalPosition = SpawnPoint;
		Health.Reset();
		GD.Print("YOU DIED!");
	}
}
