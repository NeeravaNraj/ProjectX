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
	
	public RichTextLabel Label;
	
	public override void _Ready() {
		Label = GetNode<RichTextLabel>("MarginContainer/RichTextLabel");
		HideMessage();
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
