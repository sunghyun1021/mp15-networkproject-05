using System;
using UnityEngine;

public class LootBoxInventory : InventoryBase
{
    [SerializeField] private SlotUI[] _slots;

    private ItemStack[] _itemsStacks;

    private void Awake()
    {
        _itemsStacks = new ItemStack[_slots.Length];
    }

    private void OnDisable()
    {
        InventoryUIManager.Instance.IsLootBoxOpen = false;
    }
}