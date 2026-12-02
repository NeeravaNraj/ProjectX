using System.Linq;
using Godot;
using Godot.Collections;

[Tool]
public partial class CallAgentMethodWithBlackboardVar : BTAction {
	[Export]
	public StringName CallableMethod;

	[Export]
	public Array<StringName> BlackboardVars = [];

	public override void _enter() {
		var method = new Callable(Agent, CallableMethod);
		var arguments = new Variant[BlackboardVars.Count];
		for (int i = 0; i < BlackboardVars.Count; i++) {
			arguments[i] = Blackboard.GetVar(BlackboardVars[i]);
		}

		method.Call(arguments);
	}

	public override string _generate_name() {
		string joined = string.Join(", ", BlackboardVars.Select(v => v.ToString()));
		return $"Call '{CallableMethod}()' using blackboard variable(s) '{joined}'";
	}

	public override Status _tick(double delta) {
		return Status.Success;
	}
}
