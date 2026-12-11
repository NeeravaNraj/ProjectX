using System.Runtime.CompilerServices;
using Godot;

public partial class GrowingStatBarUi : ProgressBar {
	[Export]
	public NodePath Path;
	
	[Export]
	public StyleBox Fill;

	[Export]
	public StyleBox Background;

	[Export]
	public bool AutoHide = false;

	public Timer Timer;
	public GrowingStatComponent Stat;
	
	public override void _Ready() {
		Timer = GetNode<Timer>("Timer");
		Stat = GetNode<GrowingStatComponent>(Path);

		Value = Stat.Value;
		MaxValue = Stat.MaxValue;

		Timer.Timeout += OnTimeout;
		Stat.Changed += OnValueChanged;
		Stat.MaxChanged += OnMaxChanged;
		
		AddThemeStyleboxOverride("fill", Fill);
		AddThemeStyleboxOverride("background", Background);
		
		if (AutoHide) OnTimeout();
	}

	public void OnValueChanged(float value, float _) {
		Tween Tween = CreateTween();
		Tween.TweenProperty(this, "value", value, 0.25);

		if (AutoHide) {
			RestartTimer();
			ModulateTransparency(1.0f);
		}
	}
	
	public void OnMaxChanged(float value, float _) {
		MaxValue = value;
		Value = Stat.Value;
	}
	
	public void RestartTimer() {
		Timer.Stop();
		Timer.Start();
	}
	
	private void OnTimeout() {
		if (Value > 0) return;
		ModulateTransparency(0.0f);
	}
	
	private void ModulateTransparency(float dest) {
		float CurrentValue = Modulate.A;
		if (CurrentValue == dest) return;

		Tween Tween = CreateTween();
		Tween.TweenProperty(this, "modulate:a", dest, 0.3);
	}
}
