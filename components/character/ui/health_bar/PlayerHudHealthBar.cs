using System;
using Godot;

public partial class PlayerHudHealthBar : ProgressBar {
	public Label Label;
	public HudState State;

	public override void _Ready() {
		Label = GetNode<Label>("Label");
		State = GetNode<Hud>("../..").State;
		
		State.Health.Changed += OnHealthChanged;
		State.MaxHealth.Changed += OnMaxChanged;
		UpdateHealthText();
	}

	public void OnHealthChanged(Reactive r) {
		var health = ((ReactiveValue<float>)r).Value;
		Tween tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.TweenProperty(this, "value", health, 0.2);
		UpdateHealthText();
	}

	public void OnMaxChanged(Reactive r) {
		MaxValue = ((ReactiveValue<float>)r).Value;
		Value = State.Health.Value;
		UpdateHealthText();
	}
	
	private void UpdateHealthText() {
		var health = Mathf.Floor(State.Health.Value);
		var maxHealth = Mathf.Floor(State.MaxHealth.Value);
		Label.Text = $"{health}/{maxHealth}";
	}
}
