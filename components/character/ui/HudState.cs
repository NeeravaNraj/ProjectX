using Godot;

[GlobalClass]
public partial class HudState : Reactive {
 	public ReactiveValue<float> Health;
 	public ReactiveValue<float> MaxHealth;

 	public ReactiveValue<float> Energy;
 	public ReactiveValue<float> MaxEnergy;

 	public ReactiveValue<float> Momentum;
 	public ReactiveValue<float> MaxMomentum;

    public ReactiveValue<string> LookingAt;	
	
	public HudState() {
		Health = new ReactiveValue<float>(this);
		MaxHealth = new ReactiveValue<float>(this);

		Energy = new ReactiveValue<float>(this);
		MaxEnergy = new ReactiveValue<float>(this);

		Momentum = new ReactiveValue<float>(this);
		MaxMomentum = new ReactiveValue<float>(this);
		
		LookingAt = new ReactiveValue<string>(this);
	}
}