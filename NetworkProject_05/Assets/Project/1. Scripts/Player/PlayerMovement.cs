using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _mousePositionAction;
    [SerializeField] private GameObject _visual;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _lerpSpeed;
    [SerializeField] private float _slerpSpeed;
    private Rigidbody _rigidbody;
    private Camera _camera;
    private Vector2 _moveDirection;
    private Vector2 _mousePosition;
    private Vector3 _mouseWorldPosition;
    private NetworkPlayerState _lastReceivedPlayerState;
    private Vector3 _serverSimulatedPosition;
    private Vector3 _serverSimulatedForward;

    public Vector2 MoveDirection => _moveDirection;
    public Vector3 MouseWorldPosition => _mouseWorldPosition;

    private void Awake() => CacheComponents();

    public override void OnNetworkSpawn()
    {
        BindInputActions();
        BindNetworkEvents();
    }

    private void FixedUpdate()
    {
        SimulateOwnerMove();
        SimulateServerMove();
    }

    private void Update()
    {
        HandleMoveAction();
        SimulateOwnerRotate();
        SimulateServerRotate();
        SimulateClientMovement();
    }

    public override void OnNetworkDespawn()
    {
        UnbindInputActions();
        UnbindNetworkEvents();
    }

    private void SimulateInput()
    {
        if (_lastReceivedPlayerState.Tick == 0) return;

        int currentTick = NetworkManager.Singleton.LocalTime.Tick;
        int countTick = _lastReceivedPlayerState.Tick;

        Vector3 position = _lastReceivedPlayerState.Position;

        while (countTick < currentTick)
        {
            NetworkPlayerInput playerInput = PlayerDataManager.Instance.GetPlayerInput(OwnerClientId, countTick - 1);
            Vector3 simulatedMove =
                (_camera.transform.right * playerInput.MoveDirection.x +
                _camera.transform.up * playerInput.MoveDirection.y) * _moveSpeed * Time.deltaTime;
            simulatedMove.y = 0f;

            position += simulatedMove;
            countTick++;
        }

        float sqrDistance = Vector3.SqrMagnitude(transform.position - position);

        if (sqrDistance < 0.01f) return;

        transform.position = Vector3.Lerp(transform.position, position, _lerpSpeed);
    }

    private void SimulateOwnerMove()
    {
        if (!IsOwner) return;

        SimulateInput();

        Vector3 velocity =
            _camera.transform.right * _moveDirection.x * _moveSpeed +
            _camera.transform.up * _moveDirection.y * _moveSpeed;
        velocity.y = 0f;
        _rigidbody.linearVelocity = velocity;
    }

    private void SimulateServerMove()
    {
        if (IsOwner || !IsServer) return;

        NetworkPlayerInput playerInput = PlayerDataManager.Instance.GetPlayerInput(
            OwnerClientId, NetworkManager.Singleton.ServerTime.Tick);
        Vector3 moveDirection = playerInput.MoveDirection.normalized;

        Vector3 velocity =
            _camera.transform.right * moveDirection.x * _moveSpeed +
            _camera.transform.up * moveDirection.y * _moveSpeed;
        velocity.y = 0f;
        _rigidbody.linearVelocity = velocity;
    }

    private void SimulateOwnerRotate()
    {
        if (!IsOwner) return;

        Vector3 mouseForward = _camera.ScreenPointToRay(_mousePosition).direction;
        Vector3 mouseWorldPosition = _camera.ScreenToWorldPoint(new Vector3(
            _mousePosition.x,
            _mousePosition.y,
            _camera.transform.position.y / Vector3.Dot(mouseForward, Vector3.down)
            ));

        _mouseWorldPosition = new Vector3(
            mouseWorldPosition.x,
            transform.position.y,
            mouseWorldPosition.z
            );

        _visual.transform.LookAt(_mouseWorldPosition);
    }

    private void SimulateServerRotate()
    {
        if (IsOwner || !IsServer) return;

        NetworkPlayerInput playerInput = PlayerDataManager.Instance.GetPlayerInput(
            OwnerClientId, NetworkManager.Singleton.ServerTime.Tick);

        _visual.transform.LookAt(playerInput.MouseWorldPosition);
    }

    private void ReceivePlayerState()
    {
        NetworkPlayerState playerState = PlayerDataManager.Instance.GetPlayerState(
            OwnerClientId, NetworkManager.Singleton.ServerTime.Tick);
        _serverSimulatedPosition = playerState.Position;
        _serverSimulatedForward = playerState.Forward;
    }

    private void SimulateClientMovement()
    {
        if (IsOwner || IsServer) return;

        float sqrDistance = Vector3.SqrMagnitude(transform.position - _serverSimulatedPosition);

        if (sqrDistance > 0.01f)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                _serverSimulatedPosition,
                _lerpSpeed
                );
        }
        _visual.transform.forward = Vector3.Slerp(
            _visual.transform.forward,
            _serverSimulatedForward,
            _slerpSpeed
            );
    }

    private void SendPlayerState()
    {
        NetworkPlayerState playerState = new NetworkPlayerState(
            NetworkManager.Singleton.ServerTime.Tick,
            transform.position,
            _visual.transform.forward
            );
        SendPlayerStateRpc(playerState);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SendPlayerStateRpc(NetworkPlayerState playerState, RpcParams rpcParams = default)
    {
        PlayerDataManager.Instance.SetPlayerState(OwnerClientId, playerState);
        _lastReceivedPlayerState = playerState;
    }

    private void HandleMoveAction()
    {
        _moveDirection = _moveAction.action.ReadValue<Vector2>();
    }

    private void HandleMousePositionAction(InputAction.CallbackContext context)
    {
        _mousePosition = context.ReadValue<Vector2>();
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;

        _mousePositionAction.action.performed += HandleMousePositionAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;

        _mousePositionAction.action.performed -= HandleMousePositionAction;
    }

    private void BindNetworkEvents()
    {
        if (IsServer)
            NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerState;

        if (!IsOwner)
            NetworkManager.Singleton.NetworkTickSystem.Tick += ReceivePlayerState;
    }

    private void UnbindNetworkEvents()
    {
        if (IsServer)
            NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerState;

        if (!IsOwner)
            NetworkManager.Singleton.NetworkTickSystem.Tick -= ReceivePlayerState;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _camera = Camera.main;
    }
}
