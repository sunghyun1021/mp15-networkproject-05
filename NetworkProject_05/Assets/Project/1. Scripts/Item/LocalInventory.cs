using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class LocalInventory : MonoBehaviour
{
    [SerializeField] private InputActionReference _addTestAction;
    [SerializeField] private InputActionReference _printTestAction;
    
    private ItemStack[] _itemStacks = new ItemStack[SlotLayout.TOTAL_SLOT];

    private event Action OnChnaged;
        
    private void OnEnable() => BindTestAction();
    private void OnDisable() => UnbindTestAction();
    
    public ItemStack GetSlot(int index) => _itemStacks[index];
    
    public int AddItem(ItemType itemType, ItemGrade itemGrade, int amount)
    {
        int maxQuantity = ItemFactory.GetMaxQuantity(itemType);
        if (!ItemFactory.HasGrade(itemType)) itemGrade = ItemGrade.Normal;
        
        ItemStack tempStack = new ItemStack(itemType, itemGrade, amount);
        int startAmount = amount;

        for (int i = SlotLayout.QUICK_SLOT_START_INDEX; i < SlotLayout.TOTAL_SLOT; i++)
        {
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
            _itemStacks[i] = new ItemStack(itemType, itemGrade, amount);
            amount -= addCount;
        }
        
        if(amount != startAmount) OnChnaged?.Invoke();
        return amount;
    }

    private void TestAddItem()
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

    private void PrintAllSlot()
    {
        for (int i = 0; i < SlotLayout.TOTAL_SLOT; i++)
        {
            ItemStack stack = _itemStacks[i];
            string slotType = SlotLayout.GetSlotType(i).ToString();
            
            if(stack.IsEmpty()) Debug.Log($"[{i}] {slotType} 비어있음");
            else Debug.Log($"[{i}] {slotType} : {stack.ItemType} / {stack.ItemGrade}등급 / {stack.Amount}개");
            
        }
    }

    private void BindTestAction()
    {
        _addTestAction.action.Enable();
        _printTestAction.action.Enable();
        
        _addTestAction.action.performed += HandleAddTestAction;
        _printTestAction.action.performed += HandlePrintTestAction;
    }

    private void UnbindTestAction()
    {
        _addTestAction.action.Disable();
        _printTestAction.action.Disable();
        
        _addTestAction.action.performed -= HandleAddTestAction;
        _printTestAction.action.performed -= HandlePrintTestAction;
    }

    private void HandleAddTestAction(InputAction.CallbackContext context)
    {
        TestAddItem();
    }

    private void HandlePrintTestAction(InputAction.CallbackContext context)
    {
        PrintAllSlot();
    }
}
