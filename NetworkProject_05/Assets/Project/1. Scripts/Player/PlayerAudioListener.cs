using Unity.Netcode;
using UnityEngine;

public class PlayerAudioListener : NetworkBehaviour
{
    [SerializeField] private AudioListener _listener;

    public override void OnNetworkSpawn() => SetAudioListener(IsOwner);
    public override void OnNetworkDespawn() => SetAudioListener(false);

    private void SetAudioListener(bool isOwner)
    {
        _listener.enabled = isOwner;
    }
}
