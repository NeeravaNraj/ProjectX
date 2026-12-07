using Godot;
using System;

using ItemSlot = Inventory.ItemSlot;

[GlobalClass]
public partial class ItemSlotUi : Panel {
	[Export]
	public Texture2D IconImageAlt;

	public ItemSlot Slot;
	public Label StackCounter;
	public TextureRect IconRect;

	public StyleBoxFlat Styles;
	
	private PackedScene TooltipScene;
	
	public override void _Ready() {
		Slot = null;
		StackCounter = GetNode<Label>("%StackCount");
		IconRect = GetNode<TextureRect>("%IconRect");
		Styles = (StyleBoxFlat)GetThemeStylebox("panel").Duplicate();
		TooltipScene = GD.Load<PackedScene>("res://components/character/ui/inventory/item_tooltip.tscn");
		
		AddThemeStyleboxOverride("panel", Styles);

		OnSlotChange();
	}
	
	public void AssignItem(ItemSlot slot) {
		Slot = slot;
		TooltipText = slot.Item.GetItemNameTrText();
		Slot.Quantity.Changed += OnStackUpdate;

		OnSlotChange();
	}

	public override Control _MakeCustomTooltip(string forText) {
		if (Slot == null) return null;
		var tooltipScene = TooltipScene.Instantiate<ItemTooltip>();
		tooltipScene.Item = Slot.Item;

		return tooltipScene;
	}
	
	private void OnStackUpdate(Reactive r) {
		var value = ((ReactiveValue<int>)r).Value;
		StackCounter.Text = $"x{value}";
	}
	
	private void OnSlotChange() {
		UpdateBorder();
		UpdateIcon();
		StackCounter.Visible = Slot != null;

		if (Slot != null) OnStackUpdate(Slot.Quantity);
	}
	
	private void UpdateIcon() {
		if (Slot == null) {
			IconRect.Texture = null;
			return;
		}
		
		if (Slot.Item.ItemIcon == null)
			IconRect.Texture = IconImageAlt;
		else
			IconRect.Texture = Slot.Item.ItemIcon;
	}
	
	private void UpdateBorder() {
		if (Slot == null) {
			Styles.BorderColor = Styles.BgColor;
			return;
		}
		Styles.BorderColor = RarityUtils.GetRarityColor(Slot.Item.Rarity);
	}
}
