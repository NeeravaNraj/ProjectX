using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class Item : RigidBody3D {
	[Export]
	public float FloatHeight = 0.1f;

	[Export]
	public float FloatSpeed = 2.0f;

	[Export]
	public float SpinSpeed = 90.0f;

	public ItemDefinition ItemDef;
	public Rid CrateId;

	private static readonly Dictionary<LootRegistry.Rarity, Color> RarityColor = new() {
		{ LootRegistry.Rarity.Common, Colors.WhiteSmoke },
		{ LootRegistry.Rarity.Uncommon, Colors.Green },
		{ LootRegistry.Rarity.Rare, Colors.Blue },
		{ LootRegistry.Rarity.Epic, Colors.Purple },
		{ LootRegistry.Rarity.Legendary, Colors.Orange },
	};

	private MeshInstance3D _halo;
	private RayCast3D _groundDetector;
	private float _baseY;
	private float _time;
	private bool _floating;

	public override void _Ready() {
		System.Diagnostics.Debug.Assert(ItemDef != null, "item_def cannot be null");

		_halo = GetNode<MeshInstance3D>("Halo");
		_groundDetector = GetNode<RayCast3D>("GroundDetector");
		_baseY = Position.Y;

		_groundDetector.AddExceptionRid(CrateId);
		var material = (ShaderMaterial)_halo.MaterialOverride.Duplicate();
		_halo.MaterialOverride = material;
		var color = RarityColor[ItemDef.Rarity];
		color.A = 0.5f;

		material.SetShaderParameter("intensity", 1.0f);
		material.SetShaderParameter("glow_color", color);

		Node scene = ItemDef.ViewScene.Instantiate();
		AddChild(scene);
	}

	public override void _Process(double delta) {
		if (!_floating) return;

		_time += (float)delta;
		GlobalPosition = new Vector3(
			GlobalPosition.X,
			_baseY + Mathf.Sin(_time * FloatSpeed) * FloatHeight,
			GlobalPosition.Z
		);
		RotateY(-Mathf.DegToRad(SpinSpeed) * (float)delta);
	}

	public override void _PhysicsProcess(double delta) {
		if (_floating) {
			return;
		}

		Vector3 point = _groundDetector.GetCollisionPoint();
		if (_groundDetector.IsColliding()) {
			_floating = true;
			Freeze = true;
			_baseY = point.Y + 0.75f;
		}
	}
	
	public void Despawn() {
		
	}
}
