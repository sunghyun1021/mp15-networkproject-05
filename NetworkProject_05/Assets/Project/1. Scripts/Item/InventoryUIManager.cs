using TMPro;
using UnityEngine;

public class InventoryUIManager : SingletonBehaviour<InventoryUIManager>
{
    [SerializeField] private SlotUI _weaponSlot;
    [SerializeField] private SlotUI _helmetSlot;
    [SerializeField] private SlotUI _vestSlot;
    [SerializeField] private SlotUI[] _quickSlots = new SlotUI[SlotLayout.QUICK_SLOT_COUNT];
    [SerializeField] private SlotUI[] _inventorySlots = new SlotUI[SlotLayout.INVENTORY_SLOT_COUNT];
    [SerializeField] private IconDraw _iconDraw;
    [SerializeField] private TextMeshProUGUI _inventoryCount;

    private SlotUI[] _slots = new SlotUI[SlotLayout.TOTAL_SLOT];
    
    public bool IsOpen;
    
    

    private void Awake()
    {
        SetSingleton();
    }
}
