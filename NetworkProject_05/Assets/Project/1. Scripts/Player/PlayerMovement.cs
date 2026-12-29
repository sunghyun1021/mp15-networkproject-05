using JetBrains.Annotations;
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
    private NetworkPlayerInput _lastReceivedPlayerInput;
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
    }

    private void Update()
    {
        HandleMoveAction();
        SimulateOwnerMove();
        SimulateServerMove();
        SimulateOwnerRotate();
        SimulateServerRotate();
        SimulateClientMovement();
    }

    public override void OnNetworkDespawn()
    {
        UnbindInputActions();
        UnbindNetworkEvents();
    }

    public void SetLastReceivedPlayerInput(NetworkPlayerInput playerInput)
    {
        _lastReceivedPlayerInput = playerInput;
    }


    public void SetLastReceivedPlayerState(NetworkPlayerState playerState)
    {
        _lastReceivedPlayerState = playerState;
    }

    private void SimulateInput()
    {
        if (_lastReceivedPlayerState.Tick == 0) return;

        int currentTick = NetworkManager.Singleton.LocalTime.Tick;
        int countTick = _lastReceivedPlayerState.Tick + 1;
        float tickDelta = 1 / (float)NetworkManager.Singleton.NetworkConfig.TickRate;

        Vector3 position = _lastReceivedPlayerState.Position;

        /*
        if (!IsServer)
        {
            Debug.Log($"SimulateInput : LastReceivedPlayerStatePosition {position}, ClientSimulatedPosition {transform.position}, \n" +
                $"LastReceivedPlayerState Tick {_lastReceivedPlayerState.Tick}, CurrentTick : {currentTick}");
        }
        */

        while (countTick <= currentTick)
        {
            NetworkPlayerInput serverTickPlayerInput = PlayerDataManager.Instance.GetPlayerInputServerTick(OwnerClientId, countTick);
            // serverTickPlayerInput.Print();
            Vector3 simulatedMove =
                (_camera.transform.right * serverTickPlayerInput.MoveDirection.x +
                _camera.transform.up * serverTickPlayerInput.MoveDirection.y) * _moveSpeed * tickDelta;
            simulatedMove.y = 0f;

            position += simulatedMove;
            /*
            if (!IsServer)
                Debug.Log($"SimulatedMovePosition {position}");
            */
            countTick++;
        }

        float sqrDistance = Vector3.SqrMagnitude(transform.position - position);
        /*
        if (!IsServer)
        {
            Debug.Log($"Position Difference : ClientSimulatedPosition {transform.position}, ServerSimulatedPosition {position},\n" +
                $"SqrDistance : {sqrDistance}");
        }
        */
        // if (sqrDistance < 0.01f) return;
        // transform.position = Vector3.Lerp(transform.position, position, _lerpSpeed);
    }

    private void SimulateOwnerMove()
    {
        if (!IsOwner) return;

        SimulateInput();

        Vector3 moveDirection =
            (_camera.transform.right * _moveDirection.x +
            _camera.transform.up * _moveDirection.y);
        moveDirection.y = 0f;
        transform.position += moveDirection * _moveSpeed * Time.deltaTime;
    }

    private void SimulateServerMove()
    {
        if (IsOwner || !IsServer) return;

        int currentTick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerInput playerInput = _lastReceivedPlayerInput;

        if (_lastReceivedPlayerInput.LocalTick > currentTick)
            playerInput = PlayerDataManager.Instance.GetPlayerInputLocalTick(OwnerClientId, currentTick);

        // Debug.Log($"SimulateServerMove : ServerTick {currentTick}, LastReceivedPlayerInputLocalTick {_lastReceivedPlayerInput.LocalTick}");
        // _lastReceivedPlayerInput.Print();
        Vector3 inputDirection = playerInput.MoveDirection.normalized;

        Vector3 moveDirection =
            (_camera.transform.right * inputDirection.x +
            _camera.transform.up * inputDirection.y);
        moveDirection.y = 0f;
        transform.position += moveDirection * _moveSpeed * Time.deltaTime;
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

        int currentTick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerInput playerInput = _lastReceivedPlayerInput;

        if (_lastReceivedPlayerInput.LocalTick > currentTick)
            playerInput = PlayerDataManager.Instance.GetPlayerInputLocalTick(OwnerClientId, currentTick);

        _visual.transform.LookAt(playerInput.MouseWorldPosition);
    }

    private void ReceivePlayerState()
    {
        int currentTick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerState playerState = _lastReceivedPlayerState;

        if (_lastReceivedPlayerState.Tick > currentTick)
            playerState = PlayerDataManager.Instance.GetPlayerState(OwnerClientId, currentTick);

        _serverSimulatedPosition = playerState.Position;
        _serverSimulatedForward = playerState.Forward;
    }

    private void SimulateClientMovement()
    {
        if (IsOwner || IsServer) return;

        float sqrDistance = Vector3.SqrMagnitude(transform.position - _serverSimulatedPosition);

        transform.position = Vector3.Lerp(
            transform.position,
            _serverSimulatedPosition,
            _lerpSpeed
            );

        _visual.transform.forward = Vector3.Slerp(
            _visual.transform.forward,
            _serverSimulatedForward,
            _slerpSpeed
            );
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
        if (!IsOwner)
            NetworkManager.Singleton.NetworkTickSystem.Tick += ReceivePlayerState;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsOwner)
            NetworkManager.Singleton.NetworkTickSystem.Tick -= ReceivePlayerState;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _camera = Camera.main;
    }
}
