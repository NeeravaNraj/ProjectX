using Godot;

[GlobalClass]
public partial class DebugTrackerRow : PanelContainer {
	private Label _keyLabel;
	private Label _valueLabel;

	private string _key = "";
	private Variant _value;

	public override void _Ready() {
		_keyLabel = GetNode<Label>("HBox/Key");
		_valueLabel = GetNode<Label>("HBox/Value");
		Apply();
	}

	public void Setup(string key, Variant value) {
		_key = key;
		_value = value;
		if (IsNodeReady()) {
			Apply();
		}
	}

	public void SetTrackedValue(Variant value) {
		_value = value;
		if (IsNodeReady()) {
			_valueLabel.Text = Format(value);
		}
	}

	private void Apply() {
		_keyLabel.Text = _key;
		_valueLabel.Text = Format(_value);
	}

	private static string Format(Variant v) {
		if (v.VariantType == Variant.Type.Float) {
			return $"{v.AsDouble():F2}";
		}

		return v.ToString();
	}
}
