using Godot;

public partial class ReactiveValue<T> : Reactive {
	private T _value;

	public T Value {
		get => _value;
		set {
			_value = value;
			EmitSignal(SignalName.ReactiveChanged, this);
		}
	}

	public ReactiveValue() {
	}

	public ReactiveValue(T initialValue, Reactive initialOwner = null) : base(initialOwner) {
		Value = initialValue;
	}
}
