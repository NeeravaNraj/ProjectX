using Godot;

[Tool]
[GlobalClass]
public partial class BaseLevel : Node3D {
	public void ReplaceNodesWithScene(Node3D node, PackedScene scene) {
		foreach (Node child in node.GetChildren()) {
			Node instance = scene.Instantiate();
			child.AddChild(instance);
		}
	}
}
