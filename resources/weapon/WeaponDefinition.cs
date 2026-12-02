using Godot;

[GlobalClass]
public partial class WeaponDefinition : Resource {
	[Export]
	public StringName Name;

	[Export]
	public PackedScene ViewScene;

	[ExportCategory("Weapon stats")]
	[Export]
	public float AttackDamage = 10f;

	[Export]
	public float AttackSpeed = 0.05f;

	[Export]
	public Vector3 MeleeRange = new(5.5f, 1.5f, 3f);

	[Export]
	public float NearOffset = 1.35f;

	[Export]
	public float VerticalOffset = 0.3f;
}
