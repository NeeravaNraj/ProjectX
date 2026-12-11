using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class Player : CharacterBody3D {
	[Export]
	public PlayerStats PlayerStats;

	[ExportGroup("Camera")] [Export(PropertyHint.Range, "0.0,1.0")]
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
	public InteractionDetector InteractionDetector;
	public DashCtrl DashCtrl;
	
	public ShapeCast3D WallCheckF;
	public RayCast3D WallCheckR;
	public RayCast3D WallCheckL;

	public Vector3 SpawnPoint = Vector3.Zero;
	public PhysicsDirectSpaceState3D SpaceState;

	private uint _interactableMask;

	public bool BoostEnabled = false;
	private bool _RightClickHeld = false;

	[Signal]
	public delegate void GrappledEventHandler();

	[Signal]
	public delegate void AttackEventHandler();

	[Signal]
	public delegate void DashedEventHandler();

	[Signal]
	public delegate void DashCountChangedEventHandler(int current, int delta);
	
	public void Sprint() {
		float value = Stats.GetComputedStat(StatIdent.MoveSpeed);
		VelocityComponent.SetSpeed(value);
	}

	public void Jump() {
		float value = Stats.GetComputedStat(StatIdent.JumpVelocity);
		VelocityComponent.AddImpulse(Vector3.Up, value);
	}

	public void Grapple(Vector3 direction, float speed) {
		Velocity = Vector3.Zero;
		VelocityComponent.AddImpulse(direction, speed);
	}

	public void Dash() {
		var canDash = DashCtrl.ReloadMaxDashes();
		if (!canDash) return;

		DashCtrl.Dash();
		
		EmitSignal(SignalName.Dashed);
		StateChart.SendEvent("onDashing");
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

		InteractionDetector = GetNode<InteractionDetector>("%InteractionDetector");
		WallCheckF = GetNode<ShapeCast3D>("Rays/WallCheckF");
		WallCheckR = GetNode<RayCast3D>("Rays/WallCheckR");
		WallCheckL = GetNode<RayCast3D>("Rays/WallCheckL");

		DashCtrl = GetNode<DashCtrl>("DashCtrl");
		SpaceState = GetWorld3D().DirectSpaceState;
		SpawnPoint = GlobalPosition;
		VelocityComponent.Speed = Stats.GetComputedStat(StatIdent.MoveSpeed);

		Health.Death += OnHealthDeath;
		StatMomentum.ReachedMin += OnMomentumReachedMin;
	}

	public override void _PhysicsProcess(double delta) {
		DebugTracker debugTracker = PlayerHudUi.DebugTracker;
		var egr = Stats.GetComputedStat(StatIdent.EnergyGrowthRate);
		var mgr = Stats.GetComputedStat(StatIdent.MomentumGrowthRate);
		debugTracker.Track("Energy", StatEnergy.Value);
		debugTracker.Track("Latent momentum", StatMomentum.Value);
		debugTracker.Track("EnergyGrowthRate", egr);
		debugTracker.Track("MomentumGrowthRate", mgr);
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
		}

		if (Input.IsActionPressed("right_click")) {
			_RightClickHeld = true;
			StateChart.SendEvent("onParry");
		}

		if (_RightClickHeld && Input.IsActionJustReleased("right_click")) {
			_RightClickHeld = false;
			StateChart.SendEvent("onCombatNormal");
		}
	}

	private void Interact() {
		Node3D target = InteractionDetector.GetNearestInteractable();

		if (target is LootCrate lootCrate) {
			lootCrate.Open();
			return;
		} else if (target is Item item) {
			Inventory.Pickup(item.ItemDef);
			item.QueueFree();
			return;
		}

		TryGrapple();
	}

	private async void TryGrapple() {
		float overrideMax = 50f;
		float overrideMin = 0f;

		Variant data = ShurikenCtrl.GetGrappleLocation();

		if (data.VariantType == Variant.Type.Nil) {
			data = GrappleDetector.GetClosestGrapplePoint();
			overrideMax = Stats.GetBaseValue(StatIdent.MaxGrappleSpeed);
			overrideMin = Stats.GetBaseValue(StatIdent.MinGrappleSpeed);
		}

		if (data.VariantType == Variant.Type.Nil) {
			return;
		}

		Godot.Collections.Array arr = data.AsGodotArray();
		Vector3 direction = arr[0].AsVector3();
		float distance = arr[1].AsSingle();
		float speed = Mathf.Clamp(
			distance / Stats.GetBaseValue(StatIdent.GrappleTime),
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
		if (BoostEnabled) return;
		var growthFactor = Stats.GetComputedStat(StatIdent.AttackMomentumGrowthFactor);
		var growthDuration = duration ?? Stats.GetComputedStat(StatIdent.MomentumGrowthTime);

		StatModifier momentumGrowthRate = StatModifier.Flat("build_momentum", StatIdent.MomentumGrowthRate, growthFactor);
		Stats.AddModifier(momentumGrowthRate);

		StatMomentum.EnableGrowthForDuration(growthDuration);
		StatMomentum._autoGrowTimer.Timeout += () => Stats.RemoveModifiersBySource("build_momentum");
	}

	public void EnterBoost() {
		if (BoostEnabled || StatMomentum.AtMinimum() || StatEnergy.AtMaximum()) return;
		float boostEnergyGrowthFactor = Stats.GetComputedStat(StatIdent.BoostEnergyGrowthFactor);
		float boostMomentumGrowthFactor = Stats.GetComputedStat(StatIdent.BoostMomentumGrowthFactor);

		List<StatModifier> modifiers = [
			StatModifier.Flat("boost", StatIdent.EnergyGrowthRate, StatEnergy.MaxValue * boostEnergyGrowthFactor),
			StatModifier.Override("boost", StatIdent.MomentumGrowthRate, StatMomentum.MaxValue * boostMomentumGrowthFactor),
		];
		Stats.AddModifiers(modifiers);
		StatMomentum.AllowGrowth = true;
		BoostEnabled = true;
	}

	public void OnMomentumReachedMin(float _) {
		Stats.RemoveModifiersBySource("boost");
		StatMomentum.AllowGrowth = false;
		BoostEnabled = false;
	}

	public void OnHealthDeath() {
		GlobalPosition = SpawnPoint;
		Health.Reset();
		GD.Print("YOU DIED!");
	}

	public bool HasSolidWallContact() {
		return (
			(WallCheckL.IsColliding() || WallCheckR.IsColliding()) &&
			!WallCheckF.IsColliding() && 
			IsOnWall()
		);
	}
}