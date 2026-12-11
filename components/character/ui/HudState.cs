using Godot;

[GlobalClass]
public partial class HudState : Reactive {
 	public ReactiveValue<float> Health;
 	public ReactiveValue<float> MaxHealth;

 	public ReactiveValue<float> Energy;
 	public ReactiveValue<float> MaxEnergy;

 	public ReactiveValue<float> Momentum;
 	public ReactiveValue<float> MaxMomentum;

 	public ReactiveValue<int> DashCharges;
 	public ReactiveValue<int> MaxDashCharges;

    public ReactiveValue<Node3D> Interactable;	
	
	public HudState() {
		Health = new ReactiveValue<float>(this);
		MaxHealth = new ReactiveValue<float>(this);

		Energy = new ReactiveValue<float>(this);
		MaxEnergy = new ReactiveValue<float>(this);

		Momentum = new ReactiveValue<float>(this);
		MaxMomentum = new ReactiveValue<float>(this);
		
		DashCharges = new ReactiveValue<int>(this);
		MaxDashCharges = new ReactiveValue<int>(this);
		
		Interactable = new ReactiveValue<Node3D>(this);
	}
}