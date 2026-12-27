using Unity.Netcode;
using UnityEngine;

public class InteractTester : NetworkBehaviour, IInteractor
{
    [SerializeField] private LootBox _lootBox;
    public ulong ClientId => NetworkManager.Singleton.LocalClientId;

    public void Interact()
    {
        _lootBox.Interact(this);
        Debug.Log($"{name} : 상호작용 시작");
    }

    public void Release()
    {
        _lootBox.Release(this);
        Debug.Log($"{name} : 상호작용 종료");
    }
}
