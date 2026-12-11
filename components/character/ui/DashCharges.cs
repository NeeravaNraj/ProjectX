using Godot;
using System;
using System.Linq;
using System.Reflection;

public partial class DashCharges : HBoxContainer {
	[Export]
	public StyleBoxFlat ChargeStyle;
	
	public HudState State;

	private int _maxCharges = 0;
	private int _currentAvailable = 0;
	
	public override void _Ready() {
		State = GetNode<Hud>("../../..").State;
		_maxCharges = State.MaxDashCharges.Value;
		_currentAvailable = State.MaxDashCharges.Value;

		State.DashCharges.Changed += OnValueChange;
		PopulateCharges();
	}
	
	public void OnValueChange(Reactive r) {
		int value = ((ReactiveValue<int>)r).Value;
		int delta = value - _currentAvailable;
		var children = GetChildren();

		var elements = children.Slice(
			Math.Min(value, _currentAvailable),
			Math.Max(value, _currentAvailable)
		);

		foreach (Panel element in elements)
			element.Visible = delta > 0;

		_currentAvailable += delta;
	}

	public void OnMaxValueChange(Reactive r) {
		_maxCharges = ((ReactiveValue<int>)r).Value;
		PopulateCharges();
	}
	
	private void PopulateCharges() {
		var children = GetChildren();
		var delta = children.Count == 0 ? _maxCharges : children.Count - _maxCharges;
		if (delta == 0) return;
		
		if (delta > 0) {
			for (int i = 0; i < delta; ++i) {
				var panel = new Panel() {
					CustomMinimumSize = new Vector2(15f, 15f),
					CustomMaximumSize = new Vector2(15f, 15f)
				};
				panel.AddThemeStyleboxOverride("panel", ChargeStyle);
				AddChild(panel);
			}
		} else if (delta < 0) {
			for (int i = 0; i < -delta; ++i) {
				children.RemoveAt(i);
			}
		}
	}
}
