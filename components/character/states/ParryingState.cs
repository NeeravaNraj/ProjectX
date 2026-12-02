using Godot;
using Godot.Collections;

public partial class ParryingState : PlayerState {
	private const float ParrySpeed = -4.0f;

	public void OnParryingStateEntered() {
		var modifier = new StatModifier(
			this,
			StatsComponent.StatIdent.MoveSpeed,
			StatModifier.ModificationKind.Add,
			ParrySpeed
		);
		Player.Stats.AddModifiers(new Array<StatModifier> { modifier });
		Player.FpRig.Parry(true);
	}

	public void OnParryingStateExited() {
		Player.Stats.RemoveModifiersBySource(this);
		Player.FpRig.Parry(false);
	}
}
