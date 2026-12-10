using Godot;
using System.Collections.Generic;

public enum Rarity {
	Common,
	Uncommon,
	Rare,
	Epic,
	Legendary,
}

public static class RarityUtils {
	public static readonly Dictionary<Rarity, float> RarityWeights = new() {
		{ Rarity.Common, 50.0f },
		{ Rarity.Uncommon, 30.0f },
		{ Rarity.Rare, 15.0f },
		{ Rarity.Epic, 4.0f },
		{ Rarity.Legendary, 1.0f },
	};
	
	public static string GetRarityTrText(Rarity rarity) {
		return TranslationServer.Translate($"RARITY_{rarity.ToString().ToUpper()}");
	}
	
	public static Color GetRarityColor(Rarity rarity) {
		return rarity switch {
			Rarity.Common => Colors.WhiteSmoke,
			Rarity.Uncommon => Colors.Green,
			Rarity.Rare => Colors.DodgerBlue,
			Rarity.Epic => Colors.MediumPurple,
			Rarity.Legendary => Colors.Orange,
		};
	}
}