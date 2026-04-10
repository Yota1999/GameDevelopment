using Godot;
using System;

public partial class Slot : Control
{
	[Export] private TextureRect textureRect;
	[Export] private Label label;

	[Signal] public delegate void SlotClickedEventHandler(int index, int button);

	public override void _Ready()
	{
		GuiInput += OnGuiInput;
	}

	public void setSlotData(SlotData slotData)
	{
		var itemData = slotData.ItemData;
		textureRect.Texture = itemData.texture;

		if (slotData.quantity > 1)
		{
			label.Text = slotData.quantity.ToString();
			label.Show();
		}
		else
		{
			label.Hide();
		}
	}

	private void OnGuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent &&
		(mouseEvent.ButtonIndex == MouseButton.Left || mouseEvent.ButtonIndex == MouseButton.Right) &&
		mouseEvent.IsPressed())
		{
			EmitSignal(SignalName.SlotClicked, GetIndex(), (int)mouseEvent.ButtonIndex);
			// GD.Print($"{GetIndex()}, {mouseEvent.ButtonIndex}");
		}
	}
}
