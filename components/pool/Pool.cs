using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Pool : Node {
	[Export]
	public PackedScene Scene;

	[Export]
	public int Capacity = 8;

	public Array Objects = [];

	public override void _Ready() {
		AddObjects();
	}

	public Variant GetObject() {
		if (Objects.Count == 0) {
			AddObjects();
		}
		Variant obj = Objects[0];
		Objects.RemoveAt(0);
		return obj;
	}

	public void ReturnObject(Variant obj) {
		var node = obj.AsGodotObject() as Node;
		node?.Set("visible", false);
		Objects.Add(obj);
	}

	private void AddObjects() {
		for (int i = 0; i < Capacity; i++) {
			var instance = Scene.Instantiate();
			instance.Set("visible", false);
			Objects.Add(instance);
		}
	}
}
