
using System;
using UnityEngine;

public abstract class InventoryBase : MonoBehaviour
{
   public InventoryBase InventoryType => this;
   
   public Action OnChanged;
}
