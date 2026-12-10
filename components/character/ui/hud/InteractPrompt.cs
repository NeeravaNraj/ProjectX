using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class InteractPrompt : Panel {
	public enum Message {
		InteractItem,
		InteractChest,
	};
	
	Dictionary<Message, string> Messages = new() {
		[Message.InteractChest] = "HUD_INTERACT_OPEN_CHEST",
		[Message.InteractItem] = "HUD_INTERACT_PICKUP_ITEM",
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
		var actionKey = Utils.GetActionAsText("interact");
		var msg = string.Format(Tr(Messages[message]), actionKey);
		Label.Text = msg;
		Visible = true;
	}
	
	public void HideMessage() {
		Visible = false;
	}
}
