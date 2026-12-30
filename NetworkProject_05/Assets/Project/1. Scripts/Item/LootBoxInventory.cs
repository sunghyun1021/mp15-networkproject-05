using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class LootBoxInventory : InventoryBase
{
    [SerializeField] private SlotUI[] _slots;

    private ItemStack[] _itemStacks;

    private void Awake()
    {
        _itemStacks = new ItemStack[_slots.Length];
        RefreshAll();
        InitSlots();
    }

    private void OnEnable() => BindChangeEvent();

    private void OnDisable()
    {
        InventoryUIManager.Instance.IsLootBoxOpen = false;
        UnbindChangeEvent();
    }
    
    public override int AddItem(ItemType itemType, ItemGrade itemGrade, int amount)
    {
        int maxQuantity = ItemFactory.GetMaxQuantity(itemType);
        if (!ItemFactory.HasGrade(itemType)) itemGrade = ItemGrade.Normal;
        
        ItemStack tempStack = new ItemStack(itemType, itemGrade, amount);
        int startAmount = amount;

        for (int i = 0; i < _slots.Length; i++)
        {
            ItemStack stack = _itemStacks[i];
            if (!stack.CanStackMore(tempStack) || stack.Amount >= maxQuantity) continue;
            
            int addCount = Mathf.Min(amount, maxQuantity - stack.Amount);
            stack.Amount += addCount;
            _itemStacks[i] = stack;
            amount -= addCount;
        }

        for (int i = 0; i < _slots.Length; i++)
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
    
    public override void TryMoveItem(int index)
    {
        MoveItem(index);
    }

    private void MoveItem(int index)
    {
        PlayerInventory playerInventory = InventoryUIManager.Instance.PlayerInventory;
        ItemStack itemStack = _itemStacks[index];
        if (itemStack.IsEmpty()) return;
        
        int remainItem = playerInventory.AddItem(itemStack.ItemType, itemStack.ItemGrade, itemStack.Amount);
        
        if (remainItem != 0)
        {
            itemStack.Amount -= remainItem;
        }
        else
        {
            _itemStacks[index] = default;
        }
        
        OnChanged?.Invoke();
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
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].Init(this, i);
        }
    }
    
    private void BindChangeEvent()
    {
        OnChanged += RefreshAll;
    }
    
    private void UnbindChangeEvent()
    {
        OnChanged -= RefreshAll;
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
}