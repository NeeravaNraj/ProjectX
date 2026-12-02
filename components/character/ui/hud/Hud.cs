using System;
using Godot;

[GlobalClass]
public partial class Hud : Control {
	public Player Player;

	public override void _EnterTree() {
		GetNode<PlayerHudHealthBar>("BottomHalf/HealthBar").HealthComponent =
			Player.GetNode<HealthComponent>("Stats/Health");
	}

	public override void _Ready() {
		if (Player == null) {
			throw new InvalidOperationException("Player is required for HUD.");
		}
	}
}
