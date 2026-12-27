using UnityEngine;

public class LocalInventory : MonoBehaviour
{
    private ItemStack[] _itemStacks = new ItemStack[SlotLayout.TOTAL_SLOT];

    private int _remainItemAmount;
    
    public ItemStack GetSlot(int index) => _itemStacks[index];
    
    public void AddItem(ItemType itemType, ItemGrade itemGrade, int amount)
    {
        int maxQuantity = ItemFactory.GetMaxQuantity(itemType);
        
        if (!ItemFactory.HasGrade(itemType)) itemGrade = ItemGrade.Normal;
        
        ItemStack tempStack = new ItemStack(itemType, itemGrade, amount);

        for (int i = SlotLayout.QUICK_SLOT_START_INDEX; i < SlotLayout.TOTAL_SLOT; i++)
        {
            ItemStack stack = _itemStacks[i];
            if (!_itemStacks[i].CanStackMore(tempStack) || _itemStacks[i].Amount >= maxQuantity) continue;
            
            int addCount = Mathf.Min(amount, maxQuantity - _itemStacks[i].Amount);
             stack.Amount += addCount;
             _itemStacks[i] = stack;
            _remainItemAmount = _itemStacks[i].Amount - addCount;
        }

        for (int i = SlotLayout.EQUIPMENT_SLOT_START_INDEX; i < SlotLayout.TOTAL_SLOT; i++)
        {
            if (_remainItemAmount <= 0) break;
            //if()
        }
    }

    public void MoveItem(ItemStack itemStack, int fromIndex, int toIndex)
    {
        
    }
    
}
