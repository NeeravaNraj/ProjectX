using Godot;
using ItemSlot = Inventory.ItemSlot;


public partial class InventoryUi : Panel {
	[Export]
	public PackedScene ItemSlotScene;

	[Export]
	public int Rows = 8;

	public Hud Hud;
	public GridContainer Grid;
	
	private Player Player;
	private ReactiveDictionary<StringName, ItemSlot> Inventory;
	
	public override void _Ready() {
		Hud = GetNode<Hud>("..");
		Grid = GetNode<GridContainer>("%GridContainer");

		Player = Hud.Player;
		Inventory InventoryComponent = Player.GetNode<Inventory>("Stats/Inventory");
		Inventory = InventoryComponent.Store;
		
		InventoryComponent.ItemAdded += OnItemAdded;
		PopulateSlots();
	}
	
	private void OnItemAdded(ItemSlot item) {
		var freeSlot = FindFreeItemSlot();
		freeSlot.AssignItem(item);
		GD.Print("Assigned!");
	}

	private void OnItemRemoved() {}

	private void PopulateSlots() {
		var slots = Grid.Columns * Rows;
		
		for (int i = 0; i < slots; ++i) {
			var slot = ItemSlotScene.Instantiate();
			Grid.AddChild(slot);
		}
	}
	
	private ItemSlotUi FindFreeItemSlot() {
		foreach (ItemSlotUi itemSlot in Grid.GetChildren()) {
			if (itemSlot.Slot == null) return itemSlot;
		}
		
		return null;
	}
}
