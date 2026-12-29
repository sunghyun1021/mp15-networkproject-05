using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    private void OnEnable()
    {
        InventoryUIManager.Instance.IsInventoryOpen = true;
    }

    private void OnDisable()
    {
        InventoryUIManager.Instance.IsInventoryOpen = false;
    }
}
