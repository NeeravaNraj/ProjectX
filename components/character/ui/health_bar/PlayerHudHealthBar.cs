using System;
using Godot;

public partial class PlayerHudHealthBar : ProgressBar {
	public HealthComponent HealthComponent;
	public Label Label;

	public override void _Ready() {
		if (HealthComponent == null) {
			throw new InvalidOperationException("HealthComponent is needed for Player health bar.");
		}
		Label = GetNode<Label>("Label");
		Value = HealthComponent.Health;
		MaxValue = HealthComponent.MaxHealth;

		HealthComponent.Changed += OnHealthChanged;
		HealthComponent.MaxChanged += OnMaxChanged;
		UpdateHealthText();
	}

	public void OnHealthChanged(int health) {
		Tween tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.TweenProperty(this, "value", health, 0.2);
		UpdateHealthText();
	}

	public void OnMaxChanged(int max) {
		MaxValue = max;
		Value = HealthComponent.Health;
		UpdateHealthText();
	}
	
	private void UpdateHealthText() {
		var health = Mathf.Floor(HealthComponent.Health);
		var maxHealth = Mathf.Floor(HealthComponent.MaxHealth);
		Label.Text = $"{health}/{maxHealth}";
	}
}
