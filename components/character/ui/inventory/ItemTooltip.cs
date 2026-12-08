using Godot;

public partial class ItemTooltip : Container {
	[Export]
	public Texture2D ItemIconAlt;

	[Export]
	public LabelSettings ItemStatLabelSettings;

	public ItemDefinition Item;

	public PanelContainer ItemIconPanel;
	public TextureRect IconRect;
	public Label ItemName;
	public Label Rarity;

	public Label Description;
	public VBoxContainer StatsList;
	
	public override void _Ready() {
		ItemIconPanel = GetNode<PanelContainer>("%ItemIconPanel");
		IconRect = GetNode<TextureRect>("%IconRect");
		ItemName = GetNode<Label>("%ItemName");
		Rarity = GetNode<Label>("%Rarity");
		Description = GetNode<Label>("%Description");
		StatsList = GetNode<VBoxContainer>("%StatsList");
		Populate();
	}
	
	private void Populate() {
		IconRect.Texture = Item.ItemIcon ?? ItemIconAlt;
		ItemName.Text = Item.GetItemNameTrText();
		Description.Text = Item.GetDescriptionTrText();
		Rarity.Text = RarityUtils.GetRarityTrText(Item.Rarity);
		StyleBoxFlat BackgroundStyles = (StyleBoxFlat)GetThemeStylebox("panel");
		StyleBoxFlat IconPanelStyles = (StyleBoxFlat)ItemIconPanel.GetThemeStylebox("panel");
		Color RarityColor = RarityUtils.GetRarityColor(Item.Rarity);
		IconPanelStyles.BorderColor = RarityColor;
		RarityColor.A = 0.65f;
		BackgroundStyles.BorderColor = RarityColor;
		
		foreach (ItemStat stat in Item.Stats) {
			Label label = new() {
				Text = stat.GetFormatted(),
				LabelSettings = ItemStatLabelSettings,
			};
			StatsList.AddChild(label);
		}
	}
}
