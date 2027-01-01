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
    [SerializeField] private CapsuleCollider _collider;

    private NetworkPlayerInput _lastReceivedPlayerInput;
    private NetworkPlayerState _lastReceivedPlayerState;

    public PlayerStats Stats => _stats;
    public PlayerAttack Attack => _attack;
    public PlayerVisual Visual => _visual;
    public CapsuleCollider Collider => _collider;
    public PlayerTargetDetection TargetDetection => _targetDetection;
    public NetworkPlayerInput LastReceivedPlayerInput => _lastReceivedPlayerInput;
    public NetworkPlayerState LastReceivedPlayerState => _lastReceivedPlayerState;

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
            _lastReceivedPlayerState.ServerTick,
            _movement.MoveDirection, 
            _visual.transform.forward,
            _attack.IsAttacking,
            _attack.PressedReload,
            _attack.PressedReloadCancel
            );

        if (!IsSpawned) return;
        PlayerDataManager.Instance.SetPlayerInput(OwnerClientId, playerInput);
        SendPlayerInputRpc(playerInput);
    }

    private void SendPlayerState()
    {
        NetworkPlayerState playerState = new NetworkPlayerState(
            NetworkManager.Singleton.ServerTime.Tick,
            _lastReceivedPlayerInput.LocalTick,
            transform.position,
            _lastReceivedPlayerInput.Forward.normalized
            );

        if (!IsSpawned) return;
        SendPlayerStateRpc(playerState);
    }

    [Rpc(SendTo.Server)]
    private void SendPlayerInputRpc(NetworkPlayerInput playerInput)
    {
        PlayerDataManager.Instance.SetPlayerInput(OwnerClientId, playerInput);
        _lastReceivedPlayerInput = playerInput;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SendPlayerStateRpc(NetworkPlayerState playerState)
    {
        PlayerDataManager.Instance.SetPlayerState(OwnerClientId, playerState);
        _lastReceivedPlayerState = playerState;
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
