using Unity.Netcode;
using UnityEngine;

public class HUDChangeTester : NetworkBehaviour
{
    [SerializeField] private PlayerHUDManager _manager;

    public void ChangeHUD()
    {
        _manager.UnbindPlayerEvents();

        if (NetworkManager.Singleton.LocalClientId == 0)
        {
            _manager.BindPlayerEvents(1);
            Debug.Log("Client 1 HUD로 변경");
        }
        else
        {
            _manager.BindPlayerEvents(0);
            Debug.Log("Client 0 HUD로 변경");
        }
    }
}
