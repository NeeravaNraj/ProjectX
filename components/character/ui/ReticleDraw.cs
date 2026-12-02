using Godot;

public partial class ReticleDraw : Control {
	[Export]
	public float Radius = 0.1f;

	[Export]
	public float Thickness = 1.0f;

	[Export]
	public Color Color = Colors.White;

	[Export]
	public int Segments = 32;

	public override void _Draw() {
		DrawCircleCrosshair();
	}

	public void DrawCircleCrosshair() {
		float[][] arcSegments = [
			[0f, Mathf.Pi / 2f],
			[Mathf.Pi / 2f, Mathf.Pi],
			[Mathf.Pi, 3f * Mathf.Pi / 2f],
			[3f * Mathf.Pi / 2f, 2f * Mathf.Pi]
		];

		foreach (float[] arc in arcSegments) {
			float startAngle = arc[0];
			float endAngle = arc[1];

			var points = new Vector2[Segments + 1];
			float stepSize = (endAngle - startAngle) / Segments;

			for (int i = 0; i <= Segments; i++) {
				float angle = startAngle + i * stepSize;
				points[i] = new Vector2(Radius * Mathf.Cos(angle), Radius * Mathf.Sin(angle));
			}

			if (points.Length > 1) {
				DrawPolyline(points, Color, Thickness, true);
			}
		}
	}
}
