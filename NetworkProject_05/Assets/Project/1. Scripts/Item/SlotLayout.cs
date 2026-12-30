
public static class SlotLayout
{
    public const int EQUIPMENT_SLOT_COUNT = 3;
    public const int QUICK_SLOT_COUNT = 4;
    public const int INVENTORY_SLOT_COUNT = 12;

    public const int EQUIPMENT_SLOT_START_INDEX = 0;
    public const int QUICK_SLOT_START_INDEX = EQUIPMENT_SLOT_START_INDEX + EQUIPMENT_SLOT_COUNT;
    public const int INVENTORY_SLOT_START_INDEX = QUICK_SLOT_START_INDEX + QUICK_SLOT_COUNT;

    public const int WEAPON_SLOT = EQUIPMENT_SLOT_START_INDEX;
    public const int HELMET_SLOT = EQUIPMENT_SLOT_START_INDEX + 1;
    public const int VEST_SLOT = EQUIPMENT_SLOT_START_INDEX + 2;
    
    public const int TOTAL_SLOT = INVENTORY_SLOT_START_INDEX + INVENTORY_SLOT_COUNT;

    public static SlotType GetSlotType(int index)
    {
        if (index < QUICK_SLOT_START_INDEX) return SlotType.Equipment;
        if (index < INVENTORY_SLOT_START_INDEX) return SlotType.QuickSlot;
        return SlotType.InventorySlot;
    }
    
    public static bool CanPlace(ItemStack itemStack, int index)
    {
        if (itemStack.IsEmpty()) return true;

        switch (index)
        {
            case WEAPON_SLOT:
                return itemStack.ItemType == ItemType.Weapon;
            case HELMET_SLOT:
                return itemStack.ItemType == ItemType.Helmet;
            case VEST_SLOT:
                return itemStack.ItemType == ItemType.Vest;
            default:
                return true;
        }
    }
}
