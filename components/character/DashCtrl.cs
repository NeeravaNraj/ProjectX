using Godot;
using System;

[GlobalClass]
public partial class DashCtrl : Node {
	public Player Player;	
	public StatsComponent Stats;
	public VelocityComponent Velocity;

	public int MaxDashes;
	public int CurrentDash;

	private int _pendingAirDashes;
	private bool _isRechargingDash = false;
	
	public override void _Ready() {
		Player = GetParent<Player>();
		Velocity = Player.GetNode<VelocityComponent>("Velocity");
		Stats = Player.GetNode<StatsComponent>("Stats/StatsComponent");

		MaxDashes = (int)Stats.GetBaseValue(StatIdent.MaxDashCharges);
		CurrentDash = MaxDashes;
		_pendingAirDashes = 0;
		
		
	}
	
	public void Dash() {
		ApplyDashVelocity();
		
		CurrentDash -= 1;
		Player.EmitSignal(Player.SignalName.DashCountChanged, CurrentDash, -1);

		if (Player.IsOnFloor()) {
			StartDashRecharge();
		} else {
			_pendingAirDashes += 1;
		}
	}
	
	public void ApplyDashVelocity() {
		float value = Stats.GetComputedStat(StatIdent.DashMoveSpeed);
		Vector2 rawDirection = Velocity.RawDirection;
		float pitch = Player.CameraPivot.CurrentRotation.X / 1.6f;
		pitch = Mathf.Clamp(pitch, -0.2f, 0.2f);
		Vector3 direction = Player.Transform.Basis * new Vector3(rawDirection.X, pitch, rawDirection.Y);
		
		
		if (Player.IsOnFloor()) {
			Vector3 floorNormal = Player.GetFloorNormal();
			direction = direction.Slide(floorNormal).Normalized();
		}

		Velocity.SetVelocity(direction * value);
	}
	
	public bool ReloadMaxDashes() {
		int maxDashes = (int)Stats.GetBaseValue(StatIdent.MaxDashCharges);
		int maxDashDelta = maxDashes - MaxDashes;
		
		if (maxDashDelta > 0) {
			MaxDashes += maxDashDelta;
			CurrentDash += maxDashDelta;
			Player.EmitSignal(Player.SignalName.DashCountChanged, CurrentDash, maxDashDelta);
		}
		
		return CurrentDash > 0;
	}
	
	public void OnLanded() {
		if (_pendingAirDashes <= 0) return;
		
		_pendingAirDashes = 0;
		CurrentDash = MaxDashes;
		Player.EmitSignal(Player.SignalName.DashCountChanged, CurrentDash, MaxDashes);
	}

	private async void StartDashRecharge() {
		if (_isRechargingDash) return;
		_isRechargingDash = true;

		float cooldown = Stats.GetComputedStat(StatIdent.DashCooldown);

		while (CurrentDash < MaxDashes - _pendingAirDashes) {
			await Player.ToSignal(Player.GetTree().CreateTimer(cooldown), SceneTreeTimer.SignalName.Timeout);
			var previous = CurrentDash;
			CurrentDash = Math.Min(CurrentDash + 1, MaxDashes - _pendingAirDashes);
			Player.EmitSignal(Player.SignalName.DashCountChanged, CurrentDash, CurrentDash - previous);
		}

		_isRechargingDash = false;
	}
}