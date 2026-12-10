using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class Inventory : Node {
	public partial class ItemSlot : Reactive {
		public ItemDefinition Item;
		public ReactiveValue<int> Quantity;

		public ItemSlot(ItemDefinition item, Reactive owner, int quantity = 1): base(owner) {
			Item = item;
			Quantity = new(quantity, this);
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

	public readonly ReactiveDictionary<StringName, ItemSlot> Store = new();
	
	private Dictionary<StringName, ItemSlot> _inventory { get => Store.Value; }

	public override void _Ready() {
		if (Player == null) {
			throw new InvalidOperationException("Inventory needs access Player.");
		}

		if (Stats == null) {
			throw new InvalidOperationException("Inventory needs access StatsComponent.");
		}
	}

	public bool Pickup(Resource item) {
		if (item is not ItemDefinition itemDef) return false;

		bool added = true;
		StringName id = itemDef.Id;

		if (_inventory.TryGetValue(id, out ItemSlot existing)) {
			if (existing.Quantity.Value < short.MaxValue) {
				existing.Quantity.Value += 1;
				Stats.UpdateStacksBySource(existing.Item);
				EmitSignal(SignalName.ItemUpdated, existing);
			} else {
				added = false;
			}
		} else {
			_inventory[id] = new ItemSlot(itemDef, Store);
			AddModifiers(itemDef);
			EmitSignal(SignalName.ItemAdded, _inventory[id]);
			GD.Print("Picked up item: ", itemDef);
		}

		return added;
	}

	public void Drop(StringName itemId, int quantity = 1) {
		if (!_inventory.TryGetValue(itemId, out ItemSlot slot)) return;

		if (slot.Quantity.Value - quantity <= 0) {
			_inventory.Remove(itemId);
			Stats.RemoveModifiersBySource(slot.Item);
			EmitSignal(SignalName.ItemRemoved, slot);
		} else {
			slot.Quantity.Value -= quantity;
			Stats.UpdateStacksBySource(slot.Item, -1);
			EmitSignal(SignalName.ItemUpdated, slot);
		}
	}

	private void AddModifiers(ItemDefinition itemDef) {
		List<StatModifier> modifiers = [];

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
}
