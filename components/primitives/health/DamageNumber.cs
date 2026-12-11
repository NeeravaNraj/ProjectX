using Godot;
using System;

public partial class DamageNumber : Label3D {
	public Nullable<Color> TextColor = null;
	public Nullable<Color> OutlineColor = null;

	public override void _Ready() {
		if (TextColor != null) Modulate = TextColor.Value;
		if (OutlineColor != null) OutlineModulate = OutlineColor.Value;
		
		Animate();
	}
	
	private void Animate() {
		Vector3 target  = Position + new Vector3(
			(float)GD.RandRange(-2, 2),
			1f,
			(float)GD.RandRange(-2, 2)
		);

		var tween = CreateTween().SetParallel();
		
		tween.TweenProperty(this, "position", target, 0.7f)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);
		
		tween.TweenProperty(this, "modulate:a", 0f, 0.4f)
			.SetDelay(0.3f);

		tween.TweenProperty(this, "outline_modulate:a", 0f, 0.4f)
			.SetDelay(0.3f);
		
		tween.Chain().TweenCallback(Callable.From(QueueFree));
	}
}
