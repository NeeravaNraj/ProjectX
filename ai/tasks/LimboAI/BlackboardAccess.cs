using Godot;
using Godot.Collections;

namespace Godot;

// Access helper for LimboAI's GDExtension Blackboard (RefCounted).
public readonly struct BlackboardAccess {
	private readonly GodotObject _bb;

	public BlackboardAccess(GodotObject blackboard) {
		_bb = blackboard;
	}

	public bool IsValid => GodotObject.IsInstanceValid(_bb);

	public Variant GetVar(StringName name, Variant defaultValue = default, bool complain = true) {
		return _bb.Call("get_var", name, defaultValue, complain);
	}

	public void SetVar(StringName name, Variant value) {
		_bb.Call("set_var", name, value);
	}

	public bool HasVar(StringName name) {
		return _bb.Call("has_var", name).AsBool();
	}

	public Dictionary GetVarsAsDict() {
		return _bb.Call("get_vars_as_dict").AsGodotDictionary();
	}
}
