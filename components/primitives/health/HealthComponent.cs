using Godot;

[GlobalClass]
public partial class HealthComponent : Node {
	[Export(PropertyHint.Range, "0,100,1,or_greater,hide_control")]
	public int MaxHealth = 100;

	private int _health = 100;

	public int Health {
		get => _health;
		set => _health = (int)Mathf.Clamp(value, 0.0f, MaxHealth);
	}

	[Signal]
	public delegate void MaxChangedEventHandler(int max);

	[Signal]
	public delegate void ChangedEventHandler(int health);

	[Signal]
	public delegate void HealedEventHandler(int amount);

	[Signal]
	public delegate void DamagedEventHandler(int amount);

	[Signal]
	public delegate void DeathEventHandler();

	public void Heal(int amount) {
		if (IsDead()) {
			return;
		}

		int oldHealth = Health;
		Health += amount;

		EmitSignal(SignalName.Healed, Health - oldHealth);
		EmitSignal(SignalName.Changed, Health);
	}

	public void Damage(int amount) {
		if (IsDead()) {
			return;
		}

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

	private bool IsDead() {
		return Health <= 0;
	}
}
