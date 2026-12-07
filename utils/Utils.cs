using System;
using System.Linq;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Utils : Node {
	public static Variant GetCollitionLayerByName(string name) {
		for (int i = 1; i <= 32; i++) {
			var layerName = ProjectSettings.GetSetting($"layer_names/3d_physics/layer_{i}").AsString();
			if (string.Equals(layerName, name, StringComparison.OrdinalIgnoreCase)) {
				return 1 << (i - 1);
			}
		}

		return default;
	}

	public static bool InRange(Variant value, Variant min, Variant max) {
		double v = value.AsDouble();
		return v >= min.AsDouble() && v <= max.AsDouble();
	}

	public static Variant EvaluateBasicExpression(
		string context,
		string expression,
		Variant defaultValue,
		Dictionary vars
	) {
		vars ??= new Dictionary();
		var expr = new Expression();
		var names = new string[vars.Count];
		var values = new Godot.Collections.Array();
		int index = 0;

		foreach (var key in vars.Keys) {
			names[index++] = key.AsString();
			values.Add(vars[key]);
		}

		Error parseResult = expr.Parse(expression, names);
		if (parseResult != Error.Ok) {
			GD.PushError(
				"(" + context + ") Expression parse error. Tried to parse expression: '"
				+ expression
				+ "' but got error: '" + expr.GetErrorText() + "'"
			);
			return defaultValue;
		}

		Variant result = expr.Execute(values, null, false);
		if (expr.HasExecuteFailed()) {
			GD.PushError(
				"(" + context + ") Expression execute error. Tried to run expression: '"
				+ expression
				+ "' but got error: '" + expr.GetErrorText() + "'"
			);
			return defaultValue;
		}

		return result;
	}

	public static string PathOf(Node node) {
		if (node == null) {
			return "";
		}

		if (!node.IsInsideTree()) {
			return node.Name + " (not in tree)";
		}

		return node.GetPath().ToString();
	}

	public static bool SafeEquals(Variant a, Variant b) {
		if (a.VariantType == Variant.Type.Object && b.VariantType == Variant.Type.Object) {
			var objA = a.AsGodotObject();
			var objB = b.AsGodotObject();
			if (!GodotObject.IsInstanceValid(objA) || !GodotObject.IsInstanceValid(objB)) {
				return false;
			}
		}

		return a.VariantType == b.VariantType && a.Equals(b);
	}

	public static float Normalizef(float v, float min, float max) {
		return (v - min) / (max - min);
	}

	public static float GetGravity() {
		return ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	}

	public static Vector3 GetGravityVector() {
		return ProjectSettings.GetSetting("physics/3d/default_gravity_vector").AsVector3()
			* ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	}

	public static Array<Node> GetInRangeFromGroup(Node origin, string group, float radius) {
		var inRange = new Array<Node>();
		float closestDistSq = radius * radius;
		var origin3D = (Node3D)origin;
		Vector3 originPos = origin3D.GlobalPosition;

		foreach (Node node in origin.GetTree().GetNodesInGroup(group)) {
			if (node == origin) {
				continue;
			}

			if (node is not Node3D node3D) {
				continue;
			}

			float distSq = originPos.DistanceSquaredTo(node3D.GlobalPosition);
			if (distSq < closestDistSq) {
				inRange.Add(node);
			}
		}

		return inRange;
	}

	public static Vector3 GetSeparationDirection(Vector3 origin, Array<Vector3> neighbors, float desiredDistance) {
		var result = Vector3.Zero;
		float desiredSq = desiredDistance * desiredDistance;

		foreach (Vector3 n in neighbors) {
			Vector3 offset = origin - n;
			float distSq = offset.LengthSquared();

			if (distSq == 0f || distSq > desiredSq) {
				continue;
			}

			result += offset.Normalized() / distSq;
		}

		return result;
	}

	public static bool Around(float x, float y, float tolerance) {
		return InRange(x, y - tolerance, y + tolerance);
	}
	
	public static string GetActionAsText(string action) {
		return InputMap.ActionGetEvents(action).First()?.AsText();
	}
}
