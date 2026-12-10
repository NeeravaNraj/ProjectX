using System;
using System.Collections.Generic;
using Godot;

public partial class Reactive : RefCounted {
	[Signal]
	public delegate void ChangedEventHandler(Reactive reactive);

	[Signal]
	public delegate void _PropagateEventHandler(Reactive reactive);
	
	public int depth = 0;
	public bool propgateChange = true;
	
	private Reactive _owner;
	
	// Batch updates
	private bool _updating;
	private HashSet<Reactive> _pendingUpdates;

	public Reactive Owner {
		get => _owner;
		set {
			if (_owner != null)
				_Propagate -= _owner.Propagate;

			_owner = value;

			if (_owner != null)
				_Propagate += _owner.Propagate;
		}
	}

	public Reactive() {
		Changed += OnChange;
	}

	public Reactive(Reactive initialOwner): this() {
		Owner = initialOwner;
		depth = initialOwner != null ? initialOwner.depth + 1 : 0;
	}

	public void Propagate(Reactive _reactive = null) {
		EmitSignal(SignalName.Changed, this);
	}

	public void ManuallyEmit() {
		EmitSignal(SignalName.Changed, this);
	}
	
	public IDisposable StopPropgation() {
		return new StopPropagation(this);
	}
	
	protected void NotifyChanged() {
		var root = FindBatchScope();
		
		if (root != null) {
			root._pendingUpdates.Add(this);
			return;
		}
		
		ManuallyEmit();
	}
	
	public IDisposable BatchUpdate() {
		if (_updating)
			throw new InvalidOperationException("Cannot nest BatchUpdate's on the same Reactive.");
		_updating = true;
		_pendingUpdates = new();
		return new UpdateContext(this);
	}
	
	void EndBatchUpdate() {
		if (!_updating) return;
		var pendingSet = _pendingUpdates;
		var pending = new List<Reactive>(pendingSet);
		pending.Sort((a, b) => b.depth.CompareTo(a.depth));

		_updating = false;
		_pendingUpdates = null;
		
		foreach (Reactive r in pending) {
			if (pendingSet.Contains(r.Owner)) {
				using (r.StopPropgation()) r.ManuallyEmit();
				continue;
			} 

			r.ManuallyEmit();
		}
	}
	
	private void OnChange(Reactive reactive) {
		if (!propgateChange) return;
		EmitSignal(SignalName._Propagate, reactive);
	}
	
	private Reactive FindBatchScope() {
		Reactive current = this;
		while (current != null) {
			if (current._updating) {
				return current;
			}
			
			current = current.Owner;
		}
		
		return null;
	}

	sealed class UpdateContext : IDisposable {
		readonly Reactive _r;
		public UpdateContext(Reactive r) => _r = r;
		public void Dispose() => _r.EndBatchUpdate();
	}
	
	sealed class StopPropagation : IDisposable {
		readonly Reactive _r;
		public StopPropagation(Reactive r) {
			_r = r;
			r.propgateChange = false;
		}
		public void Dispose() => _r.propgateChange = true;
	}
}
