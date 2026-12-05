using System;
using Godot;

[GlobalClass]
public partial class HealthBar : Node3D {
	[Export]
	public HealthComponent HealthComponent;

	private TextureProgressBar _progressBar;

	public override void _Ready() {
		_progressBar = GetNode<TextureProgressBar>("SubViewport/TextureProgressBar");

		if (HealthComponent == null) {
			throw new InvalidOperationException(
				$"HealthComponent required for Healthbar - [{GetPath()}]"
			);
		}

		_progressBar.Value = HealthComponent.Health;
		HealthComponent.Changed += OnHealthChange;
	}

	public void OnHealthChange(float health) {
		_progressBar.Value = Mathf.Floor(health);
	}
}