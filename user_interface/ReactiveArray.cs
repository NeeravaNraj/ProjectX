using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ReactiveArray : Reactive {
	private Array _value = [];

	public Array Value {
		get => _value;
		set {
			_value = value;
			EmitSignal(SignalName.ReactiveChanged, this);
		}
	}

	public ReactiveArray() {
		_value = [];
	}

	public ReactiveArray(Array initialValue) {
		Value = initialValue ?? [];
	}

	public Variant GetAt(int i) {
		return Value[i];
	}

	public void SetAt(int i, Variant v) {
		Value[i] = v;
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Append(Variant v) {
		Value.Add(v);
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void AppendArray(Array array) {
		Value.AddRange(array);
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Assign(Array array) {
		Value.Clear();
		Value.AddRange(array);
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Clear() {
		Value.Clear();
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Erase(Variant v) {
		Value.Remove(v);
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Insert(int position, Variant v) {
		Value.Insert(position, v);
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public Variant PopAt(int index) {
		Variant tmp = Value[index];
		Value.RemoveAt(index);
		EmitSignal(SignalName.ReactiveChanged, this);
		return tmp;
	}

	public Variant PopBack() {
		int index = Value.Count - 1;
		Variant tmp = Value[index];
		Value.RemoveAt(index);
		EmitSignal(SignalName.ReactiveChanged, this);
		return tmp;
	}

	public Variant PopFront() {
		Variant tmp = Value[0];
		Value.RemoveAt(0);
		EmitSignal(SignalName.ReactiveChanged, this);
		return tmp;
	}

	public void PushBack(Variant v) {
		Append(v);
	}

	public void RemoveAt(int index) {
		Value.RemoveAt(index);
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Shuffle() {
		Value.Shuffle();
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void Sort() {
		Value.Sort();
		EmitSignal(SignalName.ReactiveChanged, this);
	}

	public void SortCustom(Callable callable) {
		var items = new Variant[Value.Count];
		Value.CopyTo(items, 0);
		System.Array.Sort(items, (a, b) => callable.Call(a, b).AsBool() ? -1 : 1);
		Value.Clear();
		Value.AddRange(items);
		EmitSignal(SignalName.ReactiveChanged, this);
	}
}
