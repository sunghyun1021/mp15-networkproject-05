using UnityEngine;

public abstract class HUDBase : MonoBehaviour
{
    protected PlayerController _player;

    public virtual void BindPlayerEvents(ulong clientId)
    {
        _player = PlayerDataManager.Instance.GetPlayer(clientId);
        BindHUDEvents();
    }

    public virtual void UnbindPlayerEvents()
    {
        if (_player == null) return;
        UnbindHUDEvents();
    }

    protected abstract void BindHUDEvents();
    protected abstract void UnbindHUDEvents();
}

