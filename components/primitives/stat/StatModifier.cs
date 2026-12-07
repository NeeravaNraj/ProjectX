using Godot;

[GlobalClass]
public partial class StatModifier : RefCounted {
	public object Source;
	public StatIdent Target;
	public ModificationKind Kind;
	public float Value;
	public float Stacks = 1f;

	public StatModifier() {
	}

	public StatModifier(
		object src,
		StatIdent target,
		ModificationKind kind,
		float value
	) {
		Source = src;
		Target = target;
		Kind = kind;
		Value = value;
	}

	public static StatModifier Flat(
		object src,
		StatIdent target,
		float value
	) {
		return new StatModifier(src, target, ModificationKind.Add, value);
	}

	public static StatModifier FlatPercent(
		object src,
		StatIdent target,
		float value
	) {
		return new StatModifier(src, target, ModificationKind.AdditivePercentage, value);
	}

	public static StatModifier MultPercent(
		object src,
		StatIdent target,
		float value
	) {
		return new StatModifier(src, target, ModificationKind.MultiplicativePercentage, value);
	}

	public static StatModifier MinClamp(
		object src,
		StatIdent target,
		float value
	) {
		return new StatModifier(src, target, ModificationKind.MinClamp, value);
	}

	public static StatModifier MaxClamp(
		object src,
		StatIdent target,
		float value
	) {
		return new StatModifier(src, target, ModificationKind.MaxClamp, value);
	}

	public static StatModifier Override(
		object src,
		StatIdent target,
		float value
	) {
		return new StatModifier(src, target, ModificationKind.Override, value);
	}
}
