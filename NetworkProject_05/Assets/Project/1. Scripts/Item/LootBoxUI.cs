using UnityEngine;

public class LootBoxUI : MonoBehaviour
{
    private void OnDisable()
    {
        InventoryUIManager.Instance.IsLootBoxOpen = false;
    }
}