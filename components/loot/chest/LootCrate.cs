using Godot;

[GlobalClass]
public partial class LootCrate : StaticBody3D {
	private AnimationPlayer _animationPlayer;
	private PackedScene _itemScene;
	private bool _opened;

	public override void _Ready() {
		_animationPlayer = GetNode<AnimationPlayer>("Model/AnimationPlayer");
		_itemScene = GD.Load<PackedScene>("res://components/loot/items/item.tscn");
	}
	
	public void Open() {
		if (_opened) {
			return;
		}

		_opened = true;
		LaunchItem();
		_animationPlayer.Play("OpenChest");
	}

	public bool IsOpen() {
		return _opened;
	}

	private void LaunchItem() {
		var item = _itemScene.Instantiate<Item>();
		item.ItemDef = GetItem();
		item.CrateId = GetRid();
		AddChild(item);
		item.GlobalPosition = GlobalPosition + Vector3.Up * 0.5f;
		item.LinearVelocity = ItemLaunchVelocity();
	}

	private ItemDefinition GetItem() {
		var registry = GetNode<LootRegistry>("/root/LootRegistryScene");
		// return registry.Pool.Common[2];
		return registry.RollItem(LootRegistry.Rarity.Common);
	}

	private Vector3 ItemLaunchVelocity() {
		return PhysicsUtils.CalculateBallisticLaunchVelocity(
			ToGlobal(Vector3.Right * 2),
			GlobalPosition,
			1f
		);
	}
}
