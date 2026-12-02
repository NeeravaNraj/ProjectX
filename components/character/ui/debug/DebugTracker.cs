using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class DebugTracker : PanelContainer {
	private const string GlobalGroup = "__global__";

	private VBoxContainer _rootContainer;
	private PackedScene _debugTrackerRowScene;

	private readonly Dictionary<string, VBoxContainer> _groups = new();
	private readonly Dictionary<string, DebugTrackerRow> _items = new();
	private readonly Dictionary<string, Variant> _values = new();

	public override void _Ready() {
		_rootContainer = GetNode<VBoxContainer>("VBoxContainer");
		_debugTrackerRowScene = GD.Load<PackedScene>(
			"res://components/character/ui/debug/debug_tracker_row.tscn"
		);

		var style = new StyleBoxFlat();
		style.BgColor = new Color(0, 0, 0, 0.6f);
		style.CornerRadiusTopLeft = 6;
		style.CornerRadiusTopRight = 6;
		style.CornerRadiusBottomLeft = 6;
		style.CornerRadiusBottomRight = 6;
		style.ContentMarginTop = 4;
		style.ContentMarginBottom = 4;
		style.ContentMarginLeft = 10;
		style.ContentMarginRight = 10;

		AddThemeStyleboxOverride("panel", style);
		_rootContainer.AddThemeConstantOverride("separation", 4);
	}

	public override void _Process(double delta) {
		foreach (KeyValuePair<string, Variant> entry in _values) {
			if (_items.TryGetValue(entry.Key, out DebugTrackerRow row)) {
				row.SetTrackedValue(entry.Value);
			}
		}
	}

	public void Track(string key, Variant value) {
		TrackInternal(GlobalGroup, key, value);
	}

	public void Untrack(string key) {
		UntrackInternal(GlobalGroup, key);
	}

	public void TrackInGroup(string group, string key, Variant value) {
		TrackInternal(group, key, value);
	}

	public void UntrackFromGroup(string group, string key) {
		UntrackInternal(group, key);
	}

	private void TrackInternal(string group, string key, Variant value) {
		string path = MakePath(group, key);
		_values[path] = value;

		VBoxContainer container = GetOrCreateGroup(group);

		if (!_items.ContainsKey(path)) {
			var row = _debugTrackerRowScene.Instantiate<DebugTrackerRow>();
			container.AddChild(row);
			row.Setup(key, value);
			_items[path] = row;
		}
	}

	private void UntrackInternal(string group, string key) {
		string path = MakePath(group, key);

		_values.Remove(path);

		if (_items.TryGetValue(path, out DebugTrackerRow row)) {
			row.QueueFree();
			_items.Remove(path);
		}

		CleanupGroupIfEmpty(group);
	}

	private VBoxContainer GetOrCreateGroup(string group) {
		if (_groups.TryGetValue(group, out VBoxContainer existing)) {
			return existing;
		}

		VBoxContainer container;

		if (group == GlobalGroup) {
			container = _rootContainer;
		} else {
			var title = new Label();
			title.Text = group;
			title.AddThemeFontSizeOverride("font_size", 14);

			container = new VBoxContainer();

			_rootContainer.AddChild(title);
			_rootContainer.AddChild(container);
		}

		_groups[group] = container;
		return container;
	}

	private void CleanupGroupIfEmpty(string group) {
		if (group == GlobalGroup) {
			return;
		}

		if (!_groups.TryGetValue(group, out VBoxContainer container)) {
			return;
		}

		if (container.GetChildCount() == 0) {
			Node parent = container.GetParent();
			int index = container.GetIndex();
			if (parent != null && index > 0) {
				parent.GetChild(index - 1).QueueFree();
			}
			container.QueueFree();
			_groups.Remove(group);
		}
	}

	private static string MakePath(string group, string key) {
		return $"{group}/{key}";
	}
}
