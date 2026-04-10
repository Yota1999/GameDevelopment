using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

public partial class BagScene : Control
{
	[Export] public Player _player { get; set; }

	private BagScene _bag;

	[Export] private GridContainer _itemGrid;

	private PackedScene _slotScene;


	private SlotData _grabbedSlotData;//临时存储鼠标点击的物品信息

	[Export] private Slot _grabbedSlot;


	public override void _Ready()
	{
		_slotScene = GD.Load<PackedScene>("res://Scene/slot.tscn");

		_bag = this;


		if (_bag != null && _player != null)
		{
			if (_player.InventoryData == null)
			{
				GD.Print("_player.InventoryData为空; 来源:BagScene.cs");
				return;
			}
			_bag.setInventoryData(_player.InventoryData);
			_player.InventoryData.InventoryInteract += OnInventoryInteract;
		}
		else if (_bag == null)
		{
			GD.Print("_bag为空; 来源:BagScene.cs");
		}
		else if (_player == null)
		{
			GD.Print("_player为空; 来源:BagScene.cs");
		}

		Visible = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_grabbedSlot.Visible)
		{
			_grabbedSlot.GlobalPosition = GetGlobalMousePosition() + new Vector2(10, 10);
		}
	}


	private void setInventoryData(Inventory inventory)
	{
		inventory.InventoryUpdate += populateInventoryData;
		populateInventoryData(inventory);
	}


	private void populateInventoryData(Inventory inventory)
	{
		foreach (var i in _itemGrid.GetChildren())
		{
			if (_itemGrid == null)
			{
				GD.Print("_itemGrid未赋值");
				return;
			}
			i.QueueFree();
		}



		if (inventory != null && inventory.SlotDatas != null)
		{
			foreach (var j in inventory.SlotDatas)
			{

				var slot = _slotScene.Instantiate() as Slot;
				_itemGrid.AddChild(slot);

				slot.SlotClicked += inventory.OnSlotClicked;//将位置信息传递到inventory库存中

				if (j != null)
				{
					slot.setSlotData(j);
				}
			}
		}

	}

	public void OnInventoryInteract(Inventory inventory, int index, int button)
	{
		switch (_grabbedSlotData, button)
		{
			case (null, (int)MouseButton.Left):
				_grabbedSlotData = inventory.GrabSlotData(index);
				break;

			case (not null, (int)MouseButton.Left):
				_grabbedSlotData = inventory.DropSlotData(_grabbedSlotData, index);
				break;

			case (null, (int)MouseButton.Right):

				break;

			case (not null, (int)MouseButton.Right):
				_grabbedSlotData = inventory.DropSingleSlotData(_grabbedSlotData, index);
				break;
			default:
				break;
		}

		grabbedSlot();
	}

	private void grabbedSlot()
	{
		if (_grabbedSlotData != null)
		{
			_grabbedSlot.Show();
			_grabbedSlot.setSlotData(_grabbedSlotData);
		}
		else
		{
			_grabbedSlot.Hide();
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("B") && Visible == false)
		{
			Visible = true;
		}
		else if (@event.IsActionPressed("B") && Visible == true)
		{
			Visible = false;
		}
    }



}
