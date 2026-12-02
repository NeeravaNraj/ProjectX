using Godot;
using System;

[GlobalClass]
public partial class BaseControl : Node {
	public const string DefaultActionUp = "move_up";
	public const string DefaultActionDown = "move_down";
	public const string DefaultActionLeft = "move_left";
	public const string DefaultActionRight = "move_right";
	public const string DefaultActionSprint = "sprint";

	public VelocityComponent VelocityComponent;

	public override void _Ready() {
		VelocityComponent = GetParent() as VelocityComponent;
		if (VelocityComponent == null) {
			throw new InvalidOperationException(
				$"Expected BaseControl to be child of VelocityComponent - {GetPath()}"
			);
		}
	}
}
