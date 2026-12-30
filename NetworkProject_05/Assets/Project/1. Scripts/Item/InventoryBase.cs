
using System;
using UnityEngine;

public abstract class InventoryBase : MonoBehaviour
{
   public InventoryBase InventoryType => this;
   
   public Action OnChanged;

   public abstract int AddItem(ItemType itemType, ItemGrade itemGrade, int amount);

   public abstract void TryMoveItem(int index);
}
