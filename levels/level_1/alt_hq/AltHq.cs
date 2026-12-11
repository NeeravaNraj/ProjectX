using Godot;
using System;
using System.Collections.Generic;

[Tool]
public partial class AltHq : BaseLevel {
	[Export]
	public Material Walls;

	[Export]
	public Material Paths;

	[Export]
	public Material Ramps;

	[Export]
	public Material Platforms;

	[Export]
	public Material Obstacles;

	[Export]
	public Material WallRunSpots;
	
	[Export]
	public PackedScene GrapplePoint;

	[Export]
	public PackedScene LootCrate;
	
	public Node3D Model;
	
	public override void _Ready() {
		Model = GetNode<Node3D>("LevelNavigationRegion/AltHq");
		ApplyMaterials();
	}
	
	private void ApplyMaterials(Node3D startNode = null) {
		Node3D Start = startNode ?? Model;

		foreach (Node3D Node in Start.GetChildren()) {
			switch (Node.Name) {
				case "Paths":
					ApplyMaterialToChildren(Node, Paths);
					break;
				case "Obstacles":
					ApplyMaterialToChildren(Node, Obstacles);
					break;
				case "Ramps":
					ApplyMaterialToChildren(Node, Ramps);
					break;
				case "Platforms":
					ApplyMaterialToChildren(Node, Platforms);
					break;
				case "Pois":
					ApplyMaterialToChildren(Node, Walls);
					break;
				case "Floors":
					ApplyMaterialToChildren(Node, Walls);
					break;
				case "WallRunSpots":
					ApplyMaterialToChildren(Node, WallRunSpots);
					break;
				case "Chests":
					AttachSceneToNodes(Node, LootCrate);
					break;
				case "GrapplePoints":
					AttachSceneToNodes(Node, GrapplePoint);
					break;
				case string _ when Node.Name.ToString().StartsWith("Walls"):
					ApplyMaterialToChildren(Node, Walls);
					break;
				case string _ when Node.Name.ToString().StartsWith("Room"):
					ApplyMaterials(Node);
					break;
			}
		}
	}
	
	private void ApplyMaterialToChildren(Node3D node, Material material) {
		if (material == null) return;
		foreach (Node3D Node in node.GetChildren()) {
			if (Node is MeshInstance3D Mesh) {
				Mesh.MaterialOverride = material;
			}
		}
	}
}
