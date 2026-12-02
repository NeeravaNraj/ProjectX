using Godot;

[GlobalClass]
public partial class Reactive : Resource {
	[Signal]
	public delegate void ReactiveChangedEventHandler(Reactive reactive);

	private Reactive _owner;

	public Reactive Owner {
		get => _owner;
		set {
			if (_owner != null) {
				ReactiveChanged -= _owner.Propagate;
			}
			_owner = value;
			if (_owner != null) {
				ReactiveChanged += _owner.Propagate;
			}
		}
	}

	public Reactive() {
	}

	public Reactive(Reactive initialOwner) {
		Owner = initialOwner;
	}

	public void Propagate(Reactive _reactive = null) {
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void ManuallyEmit() {
		EmitSignal(SignalName.ReactiveChanged, this);
	}
}
