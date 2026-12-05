using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class InteractPrompt : Panel {
	public enum Message {
		InteractItem,
		InteractChest,
	};
	
	Dictionary<Message, string> messages = new() {
		[Message.InteractChest] = """
		[color=yellow][b]F[/b][/color] to open chest
		""",
		[Message.InteractItem] = """
		[color=yellow][b]F[/b][/color] to pickup item
		""",
	};
	
	public HudState State;
	
	public RichTextLabel Label;
	
	public override void _Ready() {
		Label = GetNode<RichTextLabel>("MarginContainer/RichTextLabel");
		State = GetNode<Hud>("../../").State;
		
		State.Interactable.Changed += OnInteractableChange;
		HideMessage();
	}
	
	public void OnInteractableChange(Reactive r) {
		Node3D node = ((ReactiveValue<Node3D>)r).Value;

		if (node == null) {
			HideMessage();
			return;
		} 
		
		if (node.IsInGroup("loot_crate")) {
			if (((LootCrate)node).IsOpen()) {
				HideMessage();
			} else {
				RenderWithMessage(Message.InteractChest);
			}
		} else if (node.IsInGroup("item")) {
			RenderWithMessage(Message.InteractItem);
		} else {
			HideMessage();
		}
	}
	
	public void RenderWithMessage(Message message) {
		var msg = messages[message];
		Label.Text = msg;
		Visible = true;
	}
	
	public void HideMessage() {
		Visible = false;
	}
}
