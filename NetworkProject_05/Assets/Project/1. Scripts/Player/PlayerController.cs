using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private PlayerAttack _attack;
    [SerializeField] private PlayerVisual _visual;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private PlayerTargetDetection _targetDetection;
    private List<ulong> _killList = new();

    public PlayerStats Stats => _stats;
    public PlayerTargetDetection TargetDetection => _targetDetection;

    public override void OnNetworkSpawn()
    {
        BindNetworkEvents();
        _visual.Init(IsOwner);

        if (IsOwner)
        {
            InputActionManager.Instance.ActivatePlayerInputAction();
        }
        else
        {
            _fieldOfView.gameObject.SetActive(false);
            _targetDetection.gameObject.SetActive(false);
        }

        PlayerDataManager.Instance.RegisterPlayer(OwnerClientId, this);
    }

    public override void OnNetworkDespawn()
    {
        UnbindNetworkEvents();
        CleanUpPlayer();

        PlayerDataManager.Instance.UnregisterPlayer(OwnerClientId);

        if (IsOwner)
        {
            InputActionManager.Instance.DeactivateCurrentInputAction();
        }
    }

    [Rpc(SendTo.Everyone)]
    public void AddKillListRpc(ulong clientId)
    {
        _killList.Add(clientId);
        Debug.Log($"'{OwnerClientId}' killed {_killList.Count} players");
    }

    private void CleanUpPlayer()
    {
        if (IsServer)
        {
            PlayerDataManager.Instance.CleanUpPlayer(transform);
        }
        else
        {
            if (NetworkManager.Singleton.LocalClient.PlayerObject != null &&
            NetworkManager.Singleton.LocalClient.PlayerObject.TryGetComponent(out PlayerController player))
            {
                player.TargetDetection.RemoveTarget(transform);
            }
        }
    }

    private void SendPlayerInput()
    {
        NetworkPlayerInput playerInput = new NetworkPlayerInput(
            NetworkManager.Singleton.LocalTime.Tick, /*_movement.MoveDirection, _movement.MouseWorldPosition,*/ 
            _attack.IsAttacking,
            _attack.PressedReload
            );
        SendPlayerInputRpc(playerInput);
    }

    // Client authority이므로, 클라이언트의 player state를 신뢰
    private void SendPlayerState()
    {
        NetworkPlayerState playerState = new NetworkPlayerState(
            NetworkManager.Singleton.LocalTime.Tick,
            transform.position, 
            _fieldOfView.transform.forward
            );
        SendPlayerStateRpc(playerState);
    }

    [Rpc(SendTo.Server)]
    private void SendPlayerInputRpc(NetworkPlayerInput playerInput, RpcParams rpcParams = default)
    {
        PlayerDataManager.Instance.SetPlayerInput(rpcParams.Receive.SenderClientId, playerInput);
    }

    [Rpc(SendTo.Server)]
    private void SendPlayerStateRpc(NetworkPlayerState playerState, RpcParams rpcParams = default)
    {
        PlayerDataManager.Instance.SetPlayerState(rpcParams.Receive.SenderClientId, playerState);
    }

    private void BindNetworkEvents()
    {
        if (!IsOwner) return;
        NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerInput;
        NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerState;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsOwner) return;
        NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerInput;
        NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerState;
    }
}
