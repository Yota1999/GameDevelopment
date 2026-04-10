using Godot;
using System;

[GlobalClass]
public partial class Inventory : Resource
{
    [Export] public Godot.Collections.Array<SlotData> SlotDatas = new Godot.Collections.Array<SlotData>();

    [Signal] public delegate void InventoryUpdateEventHandler(Inventory inventory);

    [Signal] public delegate void InventoryInteractEventHandler(Inventory inventory, int index, int button);

    public void OnSlotClicked(int index, int button)
    {
        GD.Print($"槽位 {index} 被点击，按钮: {button}");
        EmitSignal(SignalName.InventoryInteract, this, index, button);
    }

    public SlotData GrabSlotData(int index)
    {
        var slotData = SlotDatas[index];
        if (slotData != null)
        {
            SlotDatas[index] = null;
            EmitSignal(SignalName.InventoryUpdate, this);
            return slotData;
        }
        else
        {
            return null;
        }
    }

    public SlotData DropSlotData(SlotData grabbedSlotData, int index)
    {
        var slotData = SlotDatas[index];
        SlotData returnSlotData = null;

        if (slotData != null && slotData.canFullyMergeWith(grabbedSlotData))
        {
            slotData.FullyMergeWith(grabbedSlotData);
        }
        else if (slotData != null && slotData.exceedFullyMergeWith(grabbedSlotData))
        {
            SlotDatas[index] = grabbedSlotData;
            returnSlotData = slotData;
        }
        else if (slotData != null && slotData.exceedFullyMergeSwap(grabbedSlotData))
        {
            slotData.createFullyMergeSwap(grabbedSlotData);
            returnSlotData = slotData.createFullyMergeSwap(grabbedSlotData);
        }
        else
        {
            SlotDatas[index] = grabbedSlotData;
            returnSlotData = slotData;
        }
        EmitSignal(SignalName.InventoryUpdate, this);

        return returnSlotData;

    }

    public SlotData DropSingleSlotData(SlotData grabbedSlotData, int index)
    {
        var slotData = SlotDatas[index];

        if (slotData == null)
        {
            SlotDatas[index] = grabbedSlotData.createSingleSlotData(grabbedSlotData);
        }
        else if (slotData.canMergeWith(grabbedSlotData))
        {
            slotData.FullyMergeWith(grabbedSlotData.createSingleSlotData(grabbedSlotData));
        }
        
        EmitSignal(SignalName.InventoryUpdate, this);

        if (grabbedSlotData.quantity > 0)
        {
            return grabbedSlotData;
        }
        else
        {
            return null;
        }
    }
}
