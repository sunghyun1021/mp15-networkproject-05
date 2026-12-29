using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private PlayerAttack _attack;
    [SerializeField] private PlayerVisual _visual;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private PlayerTargetDetection _targetDetection;

    private NetworkPlayerInput _lastReceivedPlayerInput;
    private NetworkPlayerState _lastReceivedPlayerState;

    public PlayerStats Stats => _stats;
    public PlayerAttack Attack => _attack;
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
            NetworkManager.Singleton.LocalTime.Tick,
            NetworkManager.Singleton.ServerTime.Tick,
            _movement.MoveDirection, 
            _movement.MouseWorldPosition,
            _attack.IsAttacking,
            _attack.PressedReload,
            _attack.PressedReloadCancel
            );
/*
        if (!IsServer)
        {
            Debug.Log($"PlayerController : SendPlayerInput LocalTime {NetworkManager.Singleton.LocalTime.Tick} ServerTime{NetworkManager.Singleton.ServerTime.Tick}");
            playerInput.Print();
        }*/
        PlayerDataManager.Instance.SetPlayerInput(OwnerClientId, playerInput);
        SendPlayerInputRpc(playerInput);
    }

    private void SendPlayerState()
    {
        NetworkPlayerState playerState = new NetworkPlayerState(
            NetworkManager.Singleton.ServerTime.Tick,
            _lastReceivedPlayerInput.LocalTick,
            transform.position, 
            _fieldOfView.transform.forward
            );/*
        if (OwnerClientId != 0)
        {
            Debug.Log($"PlayerController : SendPlayerState ServerTime {NetworkManager.Singleton.ServerTime.Tick}");
            playerState.Print();
        }*/
        SendPlayerStateRpc(playerState);
    }

    [Rpc(SendTo.Server)]
    private void SendPlayerInputRpc(NetworkPlayerInput playerInput, RpcParams rpcParams = default)
    {
        PlayerDataManager.Instance.SetPlayerInput(OwnerClientId, playerInput);
        /*
        if (rpcParams.Receive.SenderClientId != 0)
        {
            Debug.Log($"PlayerController : ReceivedPlayerInputRpc ServerTime {NetworkManager.Singleton.ServerTime.Tick}");
            playerInput.Print();
        }*/

        _lastReceivedPlayerInput = playerInput;
        _movement.SetLastReceivedPlayerInput(playerInput);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SendPlayerStateRpc(NetworkPlayerState playerState)
    {
        PlayerDataManager.Instance.SetPlayerState(OwnerClientId, playerState);
        _lastReceivedPlayerState = playerState;
        _movement.SetLastReceivedPlayerState(playerState);
/*
        if (!IsServer && OwnerClientId != 0)
        {
            Debug.Log($"PlayerController : ReceivedPlayerStateRpc LocalTime {NetworkManager.Singleton.LocalTime.Tick} ServerTime{NetworkManager.Singleton.ServerTime.Tick}");
            playerState.Print();
        }*/
    }

    private void BindNetworkEvents()
    {
        if (IsOwner)
            NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerInput;
        
        if (IsServer)
            NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerState;
    }

    private void UnbindNetworkEvents()
    {
        if (IsOwner)
            NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerInput;
        
        if (IsServer)
            NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerState;
    }
}
