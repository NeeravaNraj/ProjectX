using Godot;

public partial class InCombatState : PlayerState {
	public Timer CombatTimer;

	public override void _Ready() {
		base._Ready();
		CombatTimer = GetNode<Timer>("CombatTimer");
		CombatTimer.Timeout += OnTimeout;
	}
	
	public void OnStateEntered() {
		Player.Attack += OnAttacked;
		Player.Health.Damaged += OnDamaged;
		RestartTimer();
	}
	
	public void OnStateExited() {
		Player.Attack -= OnAttacked;
		Player.Health.Damaged -= OnDamaged;
	}

	private void OnAttacked() {
		RestartTimer();
	}

	private void OnDamaged(float _) {
		RestartTimer();
	}
	
	private void RestartTimer()	{
		CombatTimer.Stop();
		CombatTimer.Start();
	}
	
	private void OnTimeout() {
		GD.Print("Exit combat!");
		Player.StateChart.SendEvent("onCombatExit");
	}
}
