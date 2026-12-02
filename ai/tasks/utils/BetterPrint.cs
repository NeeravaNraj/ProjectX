using System.Text.RegularExpressions;
using Godot;
using Godot.Collections;

[Tool]
public partial class BetterPrint : BTAction {
	[Export(PropertyHint.MultilineText)]
	public string Text = "";

	[Export]
	public Array FormatArgs = [];

	public override void _enter() {
		var varMatcher = new RegEx();
		varMatcher.Compile(@"\$(\w+)");

		string final = Text;
		foreach (RegExMatch match in varMatcher.SearchAll(Text)) {
			string varName = match.GetString(1);
			Variant value = Blackboard.GetVar(varName);
			final = final.Replace(match.GetString(), value.ToString());
		}

		object[] args = new object[FormatArgs.Count];
		for (int i = 0; i < FormatArgs.Count; i++) {
			args[i] = FormatArgs[i];
		}

		GD.Print(args.Length == 0 ? final : string.Format(final, args));
	}
}
