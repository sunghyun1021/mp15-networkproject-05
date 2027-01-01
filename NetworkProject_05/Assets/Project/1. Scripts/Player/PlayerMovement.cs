using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    private const float MOVE_THRESHOLD = 0.0000001f;

    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _mousePositionAction;
    [SerializeField] private PlayerController _controller;
    [SerializeField] private GameObject _visual;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private LayerMask _colliderLayerMask;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _lerpSpeed;
    [SerializeField] private float _slerpSpeed;
    [SerializeField] private float _distanceThreshold;
    private Camera _camera;
    private Vector2 _moveDirection;
    private Vector2 _mousePosition;
    private Vector3 _mouseWorldPosition;
    private Vector3 _serverSimulatedPosition;
    private Vector3 _serverSimulatedForward;

    public Vector2 MoveDirection => _moveDirection;
    public Vector3 MouseWorldPosition => _mouseWorldPosition;

    public event Action<bool> OnMove;

    private void Awake() => CacheComponents();

    public override void OnNetworkSpawn()
    {
        BindInputActions();
        BindNetworkEvents();
    }

    private void Update()
    {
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

    private void SimulateInput()
    {
        if (_controller.LastReceivedPlayerState.LastReceivedInputLocalTick == 0) return;

        int currentTick = NetworkManager.Singleton.LocalTime.Tick;
        int countTick = _controller.LastReceivedPlayerState.LastReceivedInputLocalTick + 1;
        float tickDelta = 1 / (float)NetworkManager.Singleton.NetworkConfig.TickRate;

        Vector3 position = _controller.LastReceivedPlayerState.Position;

        while (countTick <= currentTick)
        {
            NetworkPlayerInput serverTickPlayerInput = PlayerDataManager.Instance.GetPlayerInput(OwnerClientId, countTick);
            Vector3 moveDirection =
                _camera.transform.right * serverTickPlayerInput.MoveDirection.x +
                _camera.transform.up * serverTickPlayerInput.MoveDirection.y;
            moveDirection.y = 0f;

            Vector3 simulatedMove = SimulateMovement(position, moveDirection, tickDelta);
            position += simulatedMove;
            
            countTick++;
        }

        float sqrDistance = Vector3.SqrMagnitude(transform.position - position);
        
        if (sqrDistance < 0.01f) return;
        transform.position = Vector3.Lerp(transform.position, position, _lerpSpeed);
    }

    private Vector3 SimulateMovement(Vector3 position, Vector3 moveDirection, float deltaTime)
    {
        Vector3 capsuleStartPoint = position + new Vector3(0f, _controller.Collider.radius, 0f);
        Vector3 capsuleEndPoint = position + new Vector3(0f, _controller.Collider.height - _controller.Collider.radius, 0f);

        if (Physics.CapsuleCast(
            capsuleStartPoint,
            capsuleEndPoint,
            _controller.Collider.radius,
            moveDirection,
            out RaycastHit hit,
            _moveSpeed * deltaTime,
            _colliderLayerMask
            ))
        {
            moveDirection = moveDirection + hit.normal * Vector3.Dot(moveDirection, -hit.normal);
        }

        Vector3 simulatedMove = moveDirection * _moveSpeed * deltaTime;

        return simulatedMove;
    }

    private void SimulateOwnerMove()
    {
        if (!IsOwner) return;

        SimulateInput();

        Vector3 moveDirection =
            (_camera.transform.right * _moveDirection.x +
            _camera.transform.up * _moveDirection.y);
        moveDirection.y = 0f;
        transform.position += SimulateMovement(transform.position, moveDirection, Time.deltaTime);

        if (moveDirection == Vector3.zero) OnMove?.Invoke(false);
        else OnMove?.Invoke(true);
    }

    private void SimulateServerMove()
    {
        if (IsOwner || !IsServer) return;

        int currentTick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerInput playerInput = _controller.LastReceivedPlayerInput;

        if (_controller.LastReceivedPlayerInput.LocalTick > currentTick)
            playerInput = PlayerDataManager.Instance.GetPlayerInput(OwnerClientId, currentTick);

        Vector3 inputDirection = playerInput.MoveDirection.normalized;

        Vector3 moveDirection =
            (_camera.transform.right * inputDirection.x +
            _camera.transform.up * inputDirection.y);
        moveDirection.y = 0f;
        transform.position += SimulateMovement(transform.position, moveDirection, Time.deltaTime);

        if (moveDirection == Vector3.zero) OnMove?.Invoke(false);
        else OnMove?.Invoke(true);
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

        float distance = Vector3.Distance(_mouseWorldPosition, transform.position);
        Vector3 muzzlePoint = _muzzlePoint.position;
        muzzlePoint.y = 0f;

        Vector3 muzzleDirection = (_mouseWorldPosition - muzzlePoint).normalized;

        if (distance < _distanceThreshold)
        {
            Vector3 adjustedPoint = Vector3.Lerp(transform.position, muzzlePoint, distance / _distanceThreshold);
            Vector3 adjustedDirection = (_mouseWorldPosition - adjustedPoint).normalized;
            _visual.transform.forward = adjustedDirection;
        }
        else
        {
            _visual.transform.forward = muzzleDirection;
        }
    }

    private void SimulateServerRotate()
    {
        if (IsOwner || !IsServer) return;

        _visual.transform.forward = Vector3.Slerp(
            _visual.transform.forward,
            _serverSimulatedForward,
            _slerpSpeed
            );
    }

    private void ReceivePlayerState()
    {
        int currentTick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerState playerState = _controller.LastReceivedPlayerState;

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

        if (sqrDistance < MOVE_THRESHOLD) OnMove?.Invoke(false);
        else OnMove?.Invoke(true);
    }

    private void HandleMoveAction(InputAction.CallbackContext context)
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

        _moveAction.action.performed += HandleMoveAction;
        _moveAction.action.canceled += HandleMoveAction;
        _mousePositionAction.action.performed += HandleMousePositionAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;

        _moveAction.action.performed -= HandleMoveAction;
        _moveAction.action.canceled -= HandleMoveAction;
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
        _camera = Camera.main;
    }
}
