using Godot;

namespace Godot;

// Hand-written stubs so C# scripts can extend LimboAI GDExtension task types.
// Lifecycle virtuals must stay snake_case (_tick, _enter, ...) so GDExtension
// virtual dispatch can find them (stock GodotSharp has no LimboAI bindings).

public partial class BT : Resource {
}

public partial class BTTask : BT {
	// Matches LimboAI BTTask.Status: RUNNING=1, FAILURE=2, SUCCESS=3.
	public enum Status {
		Running = 1,
		Failure = 2,
		Success = 3,
	}

	public Node Agent {
		get => Get("agent").As<Node>();
		set => Set("agent", value);
	}

	public BlackboardAccess Blackboard => new(Get("blackboard").AsGodotObject());

	public virtual void _setup() {
	}

	public virtual void _enter() {
	}

	public virtual void _exit() {
	}

	public virtual Status _tick(double delta) {
		return Status.Failure;
	}

	public virtual string _generate_name() {
		return GetType().Name;
	}

	public double GetElapsedTime() {
		return Call("get_elapsed_time").AsDouble();
	}

	public int GetChildCount() {
		return Call("get_child_count").AsInt32();
	}

	public GodotObject GetTaskChild(int idx) {
		return Call("get_child", idx).AsGodotObject();
	}

	public Status Execute(double delta) {
		return (Status)(int)Call("execute", delta);
	}

	public Status ExecuteChild(int idx, double delta) {
		return (Status)(int)GetTaskChild(idx).Call("execute", delta);
	}
}

public partial class BTAction : BTTask {
}

public partial class BTCondition : BTTask {
}

public partial class BTDecorator : BTTask {
}
