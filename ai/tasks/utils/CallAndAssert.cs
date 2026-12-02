using Godot;
using Godot.Collections;

[Tool]
public partial class CallAndAssert : BTCondition {
	[Export]
	public StringName CallableMethod;

	[Export]
	public Array Arguments = [];

	[Export]
	public bool AssertNot = false;

	[Export(PropertyHint.MultilineText)]
	public string AssertExpression = "null";

	private Callable _method;
	private Variant _assertValue;

	public override void _setup() {
		_method = new Callable(Agent, CallableMethod);
		Dictionary vars = Blackboard.GetVarsAsDict();
		string context = $"Assert call '{CallableMethod}' to be '{AssertExpression}'";
		_assertValue = Utils.EvaluateBasicExpression(context, AssertExpression, default, vars);
	}

	public override string _generate_name() {
		string doesNot = AssertNot ? "not " : "";
		return $"Call '{CallableMethod}()' and assert that it does {doesNot}return '{AssertExpression}'";
	}

	public override Status _tick(double delta) {
		Variant value = _method.Call();
		bool equals = Utils.SafeEquals(value, _assertValue);

		if ((AssertNot && !equals) || (!AssertNot && equals)) {
			return Status.Success;
		}

		return Status.Failure;
	}
}
