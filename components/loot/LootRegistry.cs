using Godot;
using Godot.Collections;

[GlobalClass]
public partial class LootRegistry : Node {
	public enum Rarity {
		Common,
		Uncommon,
		Rare,
		Epic,
		Legendary,
	}

	[Export]
	public LootPool Pool;

	public static readonly System.Collections.Generic.Dictionary<Rarity, float> RarityWeights = new() {
		{ Rarity.Common, 50.0f },
		{ Rarity.Uncommon, 30.0f },
		{ Rarity.Rare, 15.0f },
		{ Rarity.Epic, 4.0f },
		{ Rarity.Legendary, 1.0f },
	};

	private readonly System.Collections.Generic.Dictionary<Rarity, Array<ItemDefinition>> _pool = new();
	private readonly RandomNumberGenerator _rng = new();

	public override void _Ready() {
		if (Pool == null) {
			GD.PushError("Loot registry cannot function without a loot pool!");
			return;
		}

		_pool[Rarity.Common] = Pool.Common;
		_pool[Rarity.Uncommon] = Pool.Uncommon;
		_pool[Rarity.Rare] = Pool.Rare;
		_pool[Rarity.Epic] = Pool.Epic;
		_pool[Rarity.Legendary] = Pool.Legendary;
	}

	public Rarity PickRarity(Rarity minRarity = Rarity.Common, Rarity maxRarity = Rarity.Legendary) {
		System.Diagnostics.Debug.Assert(minRarity <= maxRarity);
		if (minRarity == maxRarity) {
			return minRarity;
		}

		var weights = new System.Collections.Generic.List<float>();
		for (int rarity = (int)minRarity; rarity <= (int)maxRarity; rarity++) {
			weights.Add(rarity);
		}

		return (Rarity)((int)minRarity + _rng.RandWeighted(weights.ToArray()));
	}

	public ItemDefinition RollItem(Rarity rarity) {
		Array<ItemDefinition> items = _pool[rarity];
		if (items == null || items.Count == 0) {
			return null;
		}

		return items.PickRandom();
	}
}
