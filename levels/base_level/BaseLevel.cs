using Godot;

[Tool]
[GlobalClass]
public partial class BaseLevel : Node3D {
	public void PopulateGrapplePoints() {
		
	}

	public void AttachSceneToNodes(Node3D baseNode, PackedScene scene) {
		foreach (Node child in baseNode.GetChildren()) {
			Node instance = scene.Instantiate();
			child.AddChild(instance);
		}
	}
}
