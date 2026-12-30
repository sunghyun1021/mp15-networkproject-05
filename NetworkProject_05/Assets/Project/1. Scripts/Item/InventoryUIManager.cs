using System;
using TMPro;
using UnityEngine;

public class InventoryUIManager : SingletonBehaviour<InventoryUIManager>
{
    [SerializeField] private LocalInventory _testInventory;
    [SerializeField] private GameObject _inventoryUI;
    [SerializeField] private GameObject _lootBoxUI;
    [SerializeField] private GameObject _deadBoxUI;
    [SerializeField] private SlotUI _weaponSlot;
    [SerializeField] private SlotUI _helmetSlot;
    [SerializeField] private SlotUI _vestSlot;
    [SerializeField] private SlotUI[] _quickSlots = new SlotUI[SlotLayout.QUICK_SLOT_COUNT];
    [SerializeField] private SlotUI[] _inventorySlots = new SlotUI[SlotLayout.INVENTORY_SLOT_COUNT];
    [SerializeField] private IconDraw _iconDraw;
    [SerializeField] private TextMeshProUGUI _inventoryCount;

    private LocalInventory _inventory;
    private SlotUI[] _slots = new SlotUI[SlotLayout.TOTAL_SLOT];

    public Action<bool> OnPlayerInventoryUIOpen;
    public Action<bool> OnLootBoxUIOpen;
    public Action<bool> OnDeadBoxUIOpen;
    
    public IconDraw IconDraw => _iconDraw;
    
    [HideInInspector] public bool IsInventoryOpen;
    [HideInInspector] public bool IsLootBoxOpen;
    [HideInInspector] public bool IsDeadBoxOpen;

    private void Awake()
    {
        SetSingleton();
        InActiveUI();
    }

    private void OnEnable() => BindUIEvents();

    private void Start()
    {
        InitSlots();
        SetInventory(_testInventory);
    }

    private void OnDisable() => UnbindUIEvents();

    private void OnDestroy()
    {
        _inventory.OnChanged -= RefreshAll;
    }

    public void SetInventory(LocalInventory inventory)
    {
        if (_inventory != null) _inventory.OnChanged -= RefreshAll;

        _inventory = inventory;
        if (_inventory == null) return;

        _inventory.OnChanged += RefreshAll;
        RefreshAll();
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

    private void RefreshAll()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetSlotUI(_inventory.GetSlot(i));
        }
    }

    private void InActiveUI()
    {   
        _inventoryUI.SetActive(false);
        _lootBoxUI.SetActive(false);
        _deadBoxUI.SetActive(false);
    }

    private void BindUIEvents()
    {
        OnPlayerInventoryUIOpen += OpenPlayerInventoryUIEvent;
        OnLootBoxUIOpen += OpenBindLootBoxUIEvent;
        OnDeadBoxUIOpen += OpenBindDeadBoxUIEvent;
    }

    private void UnbindUIEvents()
    {
        OnPlayerInventoryUIOpen -= OpenPlayerInventoryUIEvent;
        OnLootBoxUIOpen -= OpenBindLootBoxUIEvent;
        OnDeadBoxUIOpen -= OpenBindDeadBoxUIEvent;
    }

    private void OpenPlayerInventoryUIEvent(bool isOpen)
    {
        _inventoryUI.SetActive(isOpen);
        IsInventoryOpen = isOpen;
    }
    
    private void OpenBindLootBoxUIEvent(bool isOpen)
    {
        _lootBoxUI.SetActive(isOpen);
        IsLootBoxOpen = isOpen;
    }
    
    private void OpenBindDeadBoxUIEvent(bool isOpen)
    {
        _deadBoxUI.SetActive(isOpen);
        IsDeadBoxOpen = isOpen;
    }
}
