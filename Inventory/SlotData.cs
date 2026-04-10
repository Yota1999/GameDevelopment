using Godot;
using System;

[GlobalClass]
public partial class SlotData : Resource
{
    [Export(PropertyHint.Range, "1,99")] public int quantity = 1;
    [Export] public Item ItemData;


    public bool canFullyMergeWith(SlotData otherSlotData)
    {
        return ItemData == otherSlotData.ItemData &&
                ItemData.isCountAble &&
                quantity + otherSlotData.quantity <= 99;
    }


    public bool exceedFullyMergeWith(SlotData otherSlotData)//背包中的物品为99时进行交换
    {
        return ItemData == otherSlotData.ItemData &&
                ItemData.isCountAble &&
                quantity == 99 &&
                otherSlotData.quantity < 99;
    }


    public bool exceedFullyMergeSwap(SlotData otherSlotData)
    {
        return ItemData == otherSlotData.ItemData &&
                ItemData.isCountAble &&
                quantity < 99 &&
                otherSlotData.quantity < 99;
    }


    public bool canMergeWith(SlotData otherSlotData)
    {
        return ItemData == otherSlotData.ItemData &&
                ItemData.isCountAble &&
                quantity < 99;
                
    }


    public SlotData createFullyMergeSwap(SlotData otherSlotData)
    {
        otherSlotData.quantity = otherSlotData.quantity - (99 - quantity);
        quantity += 99 - quantity;
        return otherSlotData;
    }



    public void FullyMergeWith(SlotData otherSlotData)
    {
        quantity += otherSlotData.quantity;
    }


    public SlotData createSingleSlotData(SlotData otherSlotData)
    {
        SlotData newSlotData = otherSlotData.Duplicate() as SlotData;
        newSlotData.quantity = 1;
        quantity -= 1;
        return newSlotData;
    }
    
}
