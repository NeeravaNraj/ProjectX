using System;
using Godot;

[GlobalClass]
public partial class Hud : Control {
	public HudState State;
	public Player Player;
	
	private InventoryUi Inventory;

	public override void _EnterTree() {
		State = new HudState();
	}

	public override void _Ready() {
		if (Player == null) {
			throw new InvalidOperationException("Player is required for HUD.");
		}
		InitHudState();
		
		Inventory = GetNode<InventoryUi>("Inventory");
	}

	public override void _UnhandledInput(InputEvent @event) {
		if (@event.IsActionPressed("inventory")) {
			Inventory.Visible = !Inventory.Visible;
			
			if (Inventory.Visible) 
				Input.MouseMode = Input.MouseModeEnum.Visible;
			else
				Input.MouseMode = Input.MouseModeEnum.Captured;
		}
	}
	
	private void InitHudState() {
		var health = Player.GetNode<HealthComponent>("Stats/Health");
		var energy = Player.GetNode<GrowingStatComponent>("Stats/Energy");
		var momentum = Player.GetNode<GrowingStatComponent>("Stats/Momentum");
		var interactionDetector = Player.GetNode<InteractionDetector>("%InteractionDetector");
		
		State.Health.Value = health.Health;
		State.MaxHealth.Value = health.MaxHealth;

		State.Energy.Value = energy.Value;
		State.MaxEnergy.Value = energy.MaxValue;

		State.Momentum.Value = momentum.Value;
		State.MaxMomentum.Value = momentum.MaxValue;
		
		State.Interactable.Value = null;
		
		health.Changed += (v) => State.Health.Value = v;
		health.MaxChanged += (v) => State.MaxHealth.Value = v;

		energy.Changed += (v, _) => State.Energy.Value = v;
		energy.MaxChanged += (v, _) => State.MaxEnergy.Value = v;

		momentum.Changed += (v, _) => State.Momentum.Value = v;
		momentum.MaxChanged += (v, _) => State.MaxMomentum.Value = v;
		interactionDetector.CanInteract += (v) => State.Interactable.Value = v;
	}
}
