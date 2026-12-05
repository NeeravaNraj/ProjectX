using Godot;

public partial class ReactiveValue<T> : Reactive {
	private T _value;

	public T Value {
		get => _value;
		set {
			_value = value;
			EmitSignal(SignalName.Changed, this);
		}
	}

	public ReactiveValue() {
	}

	public ReactiveValue(Reactive owner) {
		Owner = owner;
	}

	public ReactiveValue(T initialValue, Reactive initialOwner = null) : base(initialOwner) {
		Value = initialValue;
	}
}
