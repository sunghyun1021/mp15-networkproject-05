using UnityEngine;

public class DeadBoxUI : MonoBehaviour
{
    private void OnEnable()
    {
        InventoryUIManager.Instance.IsDeadBoxOpen = true;
    }

    private void OnDisable()
    {
        InventoryUIManager.Instance.IsDeadBoxOpen = false;
    }
}
