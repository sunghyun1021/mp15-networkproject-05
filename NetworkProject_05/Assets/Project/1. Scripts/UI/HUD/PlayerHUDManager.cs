using UnityEngine;
using UnityEngine.InputSystem.HID;

public class PlayerHUDManager : MonoBehaviour
{
    [SerializeField] private HUDBase[] _huds;

    private void OnEnable() => BindLocalPlayerEvents();
    private void OnDisable() => UnbindLocalPlayerEvents();

    public void BindPlayerEvents(ulong clientId)
    {
        foreach (HUDBase hud in _huds)
        {
            hud.BindPlayerEvents(clientId);
        }
    }

    public void UnbindPlayerEvents()
    {
        foreach (HUDBase hud in _huds)
        {
            hud.UnbindPlayerEvents();
        }
    }

    private void BindLocalPlayerEvents()
    {
        PlayerDataManager.Instance.LocalPlayerRegistered += BindPlayerEvents;
        PlayerDataManager.Instance.LocalPlayerUnregistered += UnbindPlayerEvents;
    }

    private void UnbindLocalPlayerEvents()
    {
        if (PlayerDataManager.Instance == null) return;
        PlayerDataManager.Instance.LocalPlayerRegistered -= BindPlayerEvents;
        PlayerDataManager.Instance.LocalPlayerUnregistered -= UnbindPlayerEvents;
    }
}
