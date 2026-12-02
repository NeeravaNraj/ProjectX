using Godot;
using System;
using Godot.Collections;

[GlobalClass]
public partial class Inventory : Node {
	public partial class ItemSlot : RefCounted {
		public Variant Item;
		public int Quantity = 1;

		public ItemSlot() {
		}

		public ItemSlot(Variant item, int quantity = 1) {
			Item = item;
			Quantity = quantity;
		}
	}

	[Export]
	public CharacterBody3D Player;

	[Export]
	public StatsComponent Stats;

	[Signal]
	public delegate void ItemAddedEventHandler(ItemSlot item);

	[Signal]
	public delegate void ItemUpdatedEventHandler(ItemSlot item);

	[Signal]
	public delegate void ItemRemovedEventHandler(ItemSlot item);

	private readonly System.Collections.Generic.Dictionary<StringName, ItemSlot> _inventory = new();

	public override void _Ready() {
		if (Player == null) {
			throw new InvalidOperationException("Inventory needs access Player.");
		}

		if (Stats == null) {
			throw new InvalidOperationException("Inventory needs access StatsComponent.");
		}
	}

	public bool Pickup(Resource item) {
		if (item is not ItemDefinition itemDef) {
			return false;
		}

		bool added = true;
		StringName id = itemDef.Id;

		if (_inventory.TryGetValue(id, out ItemSlot existing)) {
			if (existing.Quantity < short.MaxValue) {
				existing.Quantity += 1;
				UpdateStacks(existing.Item.AsGodotObject() as ItemDefinition);
			} else {
				added = false;
			}
		} else {
			_inventory[id] = new ItemSlot(itemDef);
			AddModifiers(itemDef);
			GD.Print("PICKED UP ITEM ", itemDef);
		}

		return added;
	}

	public void Drop(StringName itemId, int quantity = 1) {
		if (!_inventory.TryGetValue(itemId, out ItemSlot slot)) {
			return;
		}

		if (slot.Quantity - quantity <= 0) {
			_inventory.Remove(itemId);
			Stats.RemoveModifiersBySource(slot.Item.AsGodotObject());
		} else {
			slot.Quantity -= quantity;
			UpdateStacks(slot.Item.AsGodotObject() as ItemDefinition, -1);
		}
	}

	private void AddModifiers(ItemDefinition itemDef) {
		var modifiers = new Array<StatModifier>();

		foreach (ItemStat stat in itemDef.Stats) {
			var mod = new StatModifier(
				itemDef,
				stat.StatId,
				stat.Operation,
				stat.Value
			);
			modifiers.Add(mod);
		}

		Stats.AddModifiers(modifiers);
	}

	private void UpdateStacks(ItemDefinition itemDef, int value = 1) {
		if (itemDef == null) {
			return;
		}

		Array<StatModifier> mods = Stats.GetModifiersBySource(itemDef);

		foreach (StatModifier mod in mods) {
			mod.Stacks += value;
		}
	}
}
