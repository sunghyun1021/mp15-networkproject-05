using System;
using TMPro;
using UnityEngine;

public class InventoryUIManager : SingletonBehaviour<InventoryUIManager>
{
    [SerializeField] private LocalInventory _testInventory;
    [SerializeField] private SlotUI _weaponSlot;
    [SerializeField] private SlotUI _helmetSlot;
    [SerializeField] private SlotUI _vestSlot;
    [SerializeField] private SlotUI[] _quickSlots = new SlotUI[SlotLayout.QUICK_SLOT_COUNT];
    [SerializeField] private SlotUI[] _inventorySlots = new SlotUI[SlotLayout.INVENTORY_SLOT_COUNT];
    [SerializeField] private IconDraw _iconDraw;
    [SerializeField] private TextMeshProUGUI _inventoryCount;

    private LocalInventory _inventory;
    private SlotUI[] _slots = new SlotUI[SlotLayout.TOTAL_SLOT];
    
    public IconDraw IconDraw => _iconDraw;
    public bool IsOpen;

    private void Awake()
    {
        SetSingleton();
    }

    private void Start()
    {
        InitSlots();
        SetInventory(_testInventory);
    }

    private void OnDestroy()
    {
        _inventory.OnChanged -= RefreshAll;
    }

    private void InitSlots()
    {
        _slots[SlotLayout.EQUIPMENT_SLOT_START_INDEX] = _weaponSlot;
        _slots[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 1] = _helmetSlot;
        _slots[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 2] = _vestSlot;

        for (int i = 0; i < _quickSlots.Length; i++)
        {
            _slots[SlotLayout.QUICK_SLOT_START_INDEX + i] = _quickSlots[i];
        }

        for (int i = 0; i < _inventorySlots.Length; i++)
        {
            _slots[SlotLayout.INVENTORY_SLOT_START_INDEX + i] = _inventorySlots[i];
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].Init(this, i);
        }
    }

    public void SetInventory(LocalInventory inventory)
    {
        if (_inventory != null) _inventory.OnChanged -= RefreshAll;

        _inventory = inventory;
        if (_inventory == null) return;

        _inventory.OnChanged += RefreshAll;
        RefreshAll();
    }

    private void RefreshAll()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetSlotUI(_inventory.GetSlot(i));
        }
    }
}
