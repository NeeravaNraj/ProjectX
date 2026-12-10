using Godot;

public partial class ReactiveObject : Reactive {
	private object _value;

	public object Value {
		get => _value;
		set {
			if (_value is Reactive oldReactive) oldReactive.Changed -= Propagate;
			_value = value;
			if (_value is Reactive newReactive) newReactive.Changed += Propagate;

			NotifyChanged();
		}
	}

	public ReactiveObject(): base() {}
	
	public ReactiveObject(Reactive owner): base(owner) {}

	public ReactiveObject(object initialValue, Reactive initialOwner = null) : base(initialOwner) {
		Value = initialValue;
	}
}
