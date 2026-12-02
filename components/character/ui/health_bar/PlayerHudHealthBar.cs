using System;
using Godot;

public partial class PlayerHudHealthBar : ProgressBar {
	public HealthComponent HealthComponent;

	public override void _Ready() {
		if (HealthComponent == null) {
			throw new InvalidOperationException("HealthComponent is needed for Player health bar.");
		}

		MaxValue = HealthComponent.MaxHealth;
		Value = HealthComponent.Health;

		HealthComponent.Changed += OnHealthChanged;
		HealthComponent.MaxChanged += OnMaxChanged;
	}

	public void OnHealthChanged(int health) {
		Tween tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.TweenProperty(this, "value", health, 0.2);
	}

	public void OnMaxChanged(int max) {
		MaxValue = max;
	}
}
