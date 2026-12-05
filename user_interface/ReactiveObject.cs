using Godot;

[GlobalClass]
public partial class ReactiveObject : Reactive {
	private GodotObject _value;

	public GodotObject Value {
		get => _value;
		set {
			if (_value is Reactive oldReactive) {
				oldReactive.Changed -= Propagate;
			}
			_value = value;
			if (_value is Reactive newReactive) {
				newReactive.Changed += Propagate;
			}
			EmitSignal(SignalName.Changed, this);
		}
	}

	public ReactiveObject() {
	}

	public ReactiveObject(GodotObject initialValue, Reactive initialOwner = null) : base(initialOwner) {
		Value = initialValue;
	}
}
