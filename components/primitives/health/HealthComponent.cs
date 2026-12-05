using Godot;
using StatIdent = StatsComponent.StatIdent;

[GlobalClass]
public partial class HealthComponent : Node {
	[Export]
	public StatsComponent Stats = null;
	public float MaxHealth = 100;

	public float Health {
		get => _health;
		set => _health = (int)Mathf.Clamp(value, 0.0f, MaxHealth);
	}

	private Timer _timer;
	private float _health = 100;
	private float _healTick = 0.35f;

	[Signal]
	public delegate void MaxChangedEventHandler(float max);

	[Signal]
	public delegate void ChangedEventHandler(float health);

	[Signal]
	public delegate void HealedEventHandler(float amount);

	[Signal]
	public delegate void DamagedEventHandler(float amount);

	[Signal]
	public delegate void DeathEventHandler();
	
	public override void _Ready() {
		if (Stats == null) return;

		MaxHealth = (int)Stats.GetComputedStat(StatIdent.MaxHealth);
		Stats.StatChanged += OnStatChanged;

		InitTimer();
	}

	public void Heal(float amount) {
		if (IsDead()) return;

		float oldHealth = Health;
		Health += amount;

		EmitSignal(SignalName.Healed, Health - oldHealth);
		EmitSignal(SignalName.Changed, Health);
	}

	public void Damage(float amount) {
		if (IsDead()) return;

		if (Health - amount <= 0) {
			EmitSignal(SignalName.Death);
		} else {
			EmitSignal(SignalName.Damaged, amount);
		}

		Health -= amount;
		EmitSignal(SignalName.Changed, Health);
	}

	public void Reset() {
		Health = MaxHealth;
	}
	
	public void StartTicking() {
		_timer.Start();
	}
	
	public void StopTicking() {
		_timer.Stop();
	}
	
	private bool IsDead() {
		return Health <= 0;
	}
	
	private void InitTimer() {
		_timer = new Timer();
		_timer.WaitTime = _healTick;
		AddChild(_timer);
		_timer.Timeout += OnTick;
		
	}
	
	private void OnTick() {
		var amount = Stats.GetComputedStat(StatIdent.HealthRegeneration);
		Heal(amount);
	}
	
	private void OnStatChanged(StatIdent statId) {
		if (statId != StatIdent.MaxHealth) return;
		MaxHealth = (int)Stats.GetComputedStat(StatIdent.MaxHealth);
		EmitSignal(SignalName.MaxChanged, MaxHealth);
	}
}