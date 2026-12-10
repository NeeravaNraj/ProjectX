using Godot;
using System.Collections.Generic;

public partial class ReactiveArray<T> : Reactive {
	private List<T> _value;

	public List<T> Value {
		get => _value;
		set {
			_value = value;
			NotifyChanged();
		}
	}

	public ReactiveArray(): base() {
		_value = [];
	}
	
	public ReactiveArray(Reactive owner): base(owner) {
		_value = [];
	}

	public ReactiveArray(List<T> initialValue, Reactive owner = null): base(owner) {
		Value = initialValue ?? [];
	}

	public T GetAt(int i) {
		return Value[i];
	}

	public void SetAt(int i, T v) {
		Value[i] = v;
		NotifyChanged();
	}

	public void Append(T v) {
		Value.Add(v);
		NotifyChanged();
	}

	public void AppendArray(List<T> array) {
		Value.AddRange(array);
		NotifyChanged();
	}

	public void Clear() {
		Value.Clear();
		NotifyChanged();
	}

	public void Remove(T v) {
		Value.Remove(v);
		NotifyChanged();
	}

	public void Insert(int position, T v) {
		Value.Insert(position, v);
		NotifyChanged();
	}

	public T PopAt(int index) {
		T tmp = Value[index];
		Value.RemoveAt(index);
		NotifyChanged();
		return tmp;
	}

	public T PopFront() {
		T tmp = Value[0];
		Value.RemoveAt(0);
		NotifyChanged();
		return tmp;
	}

	public T PopBack() {
		int index = Value.Count - 1;
		T tmp = Value[index];
		Value.RemoveAt(index);
		NotifyChanged();
		return tmp;
	}

	public void RemoveAt(int index) {
		Value.RemoveAt(index);
		NotifyChanged();
	}
}
