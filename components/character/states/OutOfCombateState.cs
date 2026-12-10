using Godot;
using System;

public partial class OutOfCombateState : PlayerState {

	public void OnStateEntered() {
		Player.Attack += OnAttacked;
		Player.Health.Damaged += OnDamaged;
		Player.Health.StartRegeneration();
	}

	public void OnStateExited() {
		Player.Attack -= OnAttacked;
		Player.Health.Damaged -= OnDamaged;
		Player.Health.StopRegeneration();
	}
	
	private void OnAttacked() {
		Player.StateChart.SendEvent("onCombatEnter");
	}

	private void OnDamaged(float _) {
		Player.StateChart.SendEvent("onCombatEnter");
	}
}
