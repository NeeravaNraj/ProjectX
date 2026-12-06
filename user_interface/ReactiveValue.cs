public partial class ReactiveValue<T> : Reactive {
	private T _value;

	public T Value {
		get => _value;
		set {
			_value = value;
			NotifyChanged();
		}
	}

	public ReactiveValue(): base() {}

	public ReactiveValue(Reactive owner): base(owner) {}

	public ReactiveValue(T initialValue, Reactive initialOwner = null) : base(initialOwner) {
		Value = initialValue;
	}
}
