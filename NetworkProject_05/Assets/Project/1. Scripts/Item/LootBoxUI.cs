using UnityEngine;

public class LootBoxUI : MonoBehaviour
{
    private void OnEnable()
    {
        InventoryUIManager.Instance.IsLootBoxOpen = true;
    }

    private void OnDisable()
    {
        InventoryUIManager.Instance.IsLootBoxOpen = false;
    }
}