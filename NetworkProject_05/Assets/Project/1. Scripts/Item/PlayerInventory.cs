using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class PlayerInventory : InventoryBase
{
    [SerializeField] private SlotUI _weaponSlot;
    [SerializeField] private SlotUI _helmetSlot;
    [SerializeField] private SlotUI _vestSlot;
    [SerializeField] private SlotUI[] _quickSlots = new SlotUI[SlotLayout.QUICK_SLOT_COUNT];
    [SerializeField] private SlotUI[] _inventorySlots = new SlotUI[SlotLayout.INVENTORY_SLOT_COUNT];
    [SerializeField] private InputActionReference _openInventoryAction;
    [SerializeField] private InputActionReference _closeInventoryAction;
    
    private SlotUI[] _slots = new SlotUI[SlotLayout.TOTAL_SLOT];
    private ItemStack[] _itemStacks = new ItemStack[SlotLayout.TOTAL_SLOT];

    public event Action OnWeaponSlotChanged;
    public event Action OnArmorSlotChanged;

    private void Awake()
    {
        InitSlots();
        RefreshAll();
    }

    private void OnEnable()
    {
        BindChangeEvent();
        BindInventoryEvent();
    }

    private void Start()
    {
        InventoryUIManager.Instance.PlayerInventory = this;
    }

    private void OnDisable()
    {
        UnbindChangeEvent();
        UnbindInventoryEvent();
    }

    public override int AddItem(ItemType itemType, ItemGrade itemGrade, int amount)
    {
        int maxQuantity = ItemFactory.GetMaxQuantity(itemType);
        if (!ItemFactory.HasGrade(itemType)) itemGrade = ItemGrade.Normal;
        
        ItemStack tempStack = new ItemStack(itemType, itemGrade, amount);
        int startAmount = amount;
        
        if (tempStack.ItemType == ItemType.Weapon || tempStack.ItemType == ItemType.Helmet || tempStack.ItemType == ItemType.Vest)
        {
            if (TryAddEquipmentItem(tempStack))
            {
                amount = 0;
                if (tempStack.ItemType == ItemType.Weapon)
                {
                    OnWeaponSlotChanged?.Invoke();
                }
                else
                {
                    OnArmorSlotChanged?.Invoke();
                }
            }
        }

        for (int i = SlotLayout.QUICK_SLOT_START_INDEX; i < SlotLayout.TOTAL_SLOT; i++)
        {
            if (amount <= 0) break;
            
            ItemStack stack = _itemStacks[i];
            if (!stack.CanStackMore(tempStack) || stack.Amount >= maxQuantity) continue;
            
            int addCount = Mathf.Min(amount, maxQuantity - stack.Amount);
             stack.Amount += addCount;
             _itemStacks[i] = stack;
             amount -= addCount;
        }

        for (int i = SlotLayout.QUICK_SLOT_START_INDEX; i < SlotLayout.TOTAL_SLOT; i++)
        {
            if (amount <= 0) break;
            if (!_itemStacks[i].IsEmpty()) continue;

            int addCount = Mathf.Min(amount, maxQuantity);
            _itemStacks[i] = new ItemStack(itemType, itemGrade, addCount);
            amount -= addCount;
        }
        
        if(amount != startAmount) OnChanged?.Invoke();
        return amount;
    }

    public float GetAttackValue()
    {
        ItemStack weaponStack = _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX];
        if (weaponStack.IsEmpty()) return 0;

        if(ItemFactory.Create(weaponStack) is IWeapon weapon) return weapon.AttackValue;

        return 0;
    }

    public float GetArmorValue()
    {
        ItemStack helmetStack = _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 1];   
        ItemStack vestStack = _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 2];
        
        float helmetDefense = 0;
        float vestDefense = 0;
        
        if(helmetStack.IsEmpty()) helmetDefense = 0;
        if(vestStack.IsEmpty()) vestDefense = 0;
        
        if(ItemFactory.Create(helmetStack) is IArmor helmet) helmetDefense = helmet.Defense;
        if(ItemFactory.Create(vestStack) is IArmor vest) vestDefense = vest.Defense;

        return (helmetDefense + vestDefense);
    }
    
    public override void TryMoveItem(int index)
    {
        MoveItem(index);
    }

    private void MoveItem(int index)
    {
        InventoryBase targetInventory;

        if (InventoryUIManager.Instance.IsLootBoxOpen) targetInventory = InventoryUIManager.Instance.LootBoxInventory;
        else if (InventoryUIManager.Instance.IsDeadBoxOpen)
            targetInventory = InventoryUIManager.Instance.DeadBoxInventory;
        else
        {
            targetInventory = InventoryUIManager.Instance.PlayerInventory;
        }

        ItemStack itemStack = _itemStacks[index];
        if (itemStack.IsEmpty()) return;
        
        int remainItem = targetInventory.AddItem(itemStack.ItemType, itemStack.ItemGrade, itemStack.Amount);
        
        if (remainItem != 0)
        {
            itemStack.Amount -= remainItem;
        }
        else
        {
            _itemStacks[index] = default;
            if (index == SlotLayout.EQUIPMENT_SLOT_START_INDEX)
            {
                OnWeaponSlotChanged?.Invoke();
            }
            else if (index == SlotLayout.EQUIPMENT_SLOT_START_INDEX + 1 ||
                     index == SlotLayout.EQUIPMENT_SLOT_START_INDEX + 2)
            {
                OnArmorSlotChanged?.Invoke();
            }
        }
        
        OnChanged?.Invoke();
    }

    private bool TryAddEquipmentItem(ItemStack itemStack)
    {
        if (itemStack.ItemType == ItemType.Weapon && _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX].IsEmpty())
        {
            _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX] = itemStack;
            return true;
        }
        else if (itemStack.ItemType == ItemType.Helmet && _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 1].IsEmpty())
        {
            _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 1] = itemStack;
            return true;
        }
        else if (itemStack.ItemType == ItemType.Vest && _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 2].IsEmpty())
        {
            _itemStacks[SlotLayout.EQUIPMENT_SLOT_START_INDEX + 2] = itemStack;
            return true;
        }

        return false;
    }
    
    private void RefreshAll()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetSlotUI(_itemStacks[i]);
        }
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

    private void OpenInventoryUI(InputAction.CallbackContext ctx)
    {
        InventoryUIManager.Instance.OpenInventoryUI();
    }

    private void CloseInventoryUI(InputAction.CallbackContext ctx)
    {
        InventoryUIManager.Instance.CloseInvnetoryUI();
    }

    private void BindChangeEvent()
    {
        OnChanged += RefreshAll;
    }
    
    private void UnbindChangeEvent()
    {
        OnChanged -= RefreshAll;
    }

    private void BindInventoryEvent()
    {
        _openInventoryAction.action.performed += OpenInventoryUI;
        _closeInventoryAction.action.performed += CloseInventoryUI;
    }

    private void UnbindInventoryEvent()
    {
        _openInventoryAction.action.performed -= OpenInventoryUI;
        _closeInventoryAction.action.performed -= CloseInventoryUI;
    }

    // ----------- 테스트 코드 ------------
    
    public void TestAddItem()
    {
        ItemType itemType = (ItemType)Random.Range(1, 6);
        ItemGrade itemGrade = (ItemGrade)Random.Range(0, 4);

        int count = 1;
        if (itemType == ItemType.Ammo)
        {
            itemGrade = ItemGrade.Normal;
            count = 30;
        }
        if (itemType == ItemType.Heal)
        {
            itemGrade = ItemGrade.Normal;
            count = 5;
        }

        AddItem(itemType, itemGrade, count);
        Debug.Log($"추가된 아이템 : {itemType}, 등급 : {itemGrade}, 수량 : {count} ");
    }

    public void PrintAllSlot()
    {
        for (int i = 0; i < SlotLayout.TOTAL_SLOT; i++)
        {
            ItemStack stack = _itemStacks[i];
            string slotType = SlotLayout.GetSlotType(i).ToString();
            
            if(stack.IsEmpty()) Debug.Log($"[{i}] {slotType} 비어있음");
            else Debug.Log($"[{i}] {slotType} : {stack.ItemType} / {stack.ItemGrade}등급 / {stack.Amount}개");
        }
    }
}
