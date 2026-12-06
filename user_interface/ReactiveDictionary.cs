using System.Collections.Generic;

public partial class ReactiveDictionary<K, V> : Reactive {
	private Dictionary<K, V> _value;
	
	public Dictionary<K, V> Value {
		get => _value;
		set {
			_value = value;
			NotifyChanged();
		}
	}

	public ReactiveDictionary(): base() {
		_value = new();
	}
	
	public ReactiveDictionary(Reactive owner): base(owner) {
		_value = new();
	}

	public ReactiveDictionary(Dictionary<K, V> initialValue, Reactive initialOwner = null) : base(initialOwner) {
		Value = initialValue;
	}
	
	public void Add(K key, V value) {
		Value.Add(key, value);
		NotifyChanged();
	}

	public void Remove(K key) {
		Value.Remove(key);
		NotifyChanged();
	}

	public void Clear() {
		Value.Clear();
		NotifyChanged();
	}
}