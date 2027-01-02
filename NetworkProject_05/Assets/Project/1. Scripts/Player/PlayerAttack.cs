using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private InputActionReference _reloadAction;
    [SerializeField] private InputActionReference _reloadCancelAction;
    [SerializeField] private PlayerController _controller;
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private PlayerEffect _effect;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private LayerMask _playerLayerMask;
    [SerializeField] private float _attackCooldown;
    [SerializeField] private float _reloadTime;
    private float _lastAttackTime;
    private float _reloadStartTime;
    private bool _isAttacking;
    private bool _isReloading;
    private bool _pressedReload;
    private bool _pressedReloadCancel;
    private bool _hasRefreshedCooltime;
    private bool _canAttack => _stats.LoadedAmmoCount.Value > 0 && !_isReloading;
    private bool _isCooledDown => Time.time - _lastAttackTime >= _attackCooldown;
    private bool _isLoadedAmmoFull => _stats.LoadedAmmoCount.Value == _stats.ReloadCapacity;
    private bool _isTotalAmmoEmpty => _stats.TotalAmmoCount.Value == 0;
    private bool _isReloadFinished => Time.time - _reloadStartTime >= _reloadTime;

    public float ReloadTime => _reloadTime;
    public float ElapsedTime => Time.time - _reloadStartTime;
    public bool IsAttacking => _isAttacking;
    public bool IsReloading => _isReloading;
    public bool PressedReload => _pressedReload;
    public bool PressedReloadCancel => _pressedReloadCancel;

    public event Action StartReloading;
    public event Action FinishReloading;
    public event Action CancelReload;
    public event Action<bool> OnAttack;

    public override void OnNetworkSpawn()
    {
        BindInputActions();
        BindNetworkEvents();
    }

    private void Update()
    {
        SimulateClientAttack();
        SimulateClientReload();
    }

    public override void OnNetworkDespawn()
    {
        UnbindInputActions();
        UnbindNetworkEvents();
    }

    private void SimulateClientAttack()
    {
        if (IsServer || !IsOwner) return;

        if (!_isAttacking || !_canAttack)
        {
            OnAttack?.Invoke(false);
            return;
        }

        if (!_isCooledDown)
        {
            OnAttack?.Invoke(true);
            return;
        }

        _lastAttackTime = Time.time;

        Vector3 position = Attack(
             _muzzlePoint.position,
             _fieldOfView.transform.forward,
             _controller.LastReceivedPlayerState.ServerTick
             );
        _effect.PlayAttack(_muzzlePoint.position, position);
        OnAttack?.Invoke(true);
    }

    private void SimulateServerAttack()
    {
        NetworkPlayerInput playerInput = _controller.LastReceivedPlayerInput;

        if (!playerInput.IsAttacking || !_canAttack)
        {
            if (!IsSpawned) return;
            SendIsAttackingRpc(false);
            return;
        }

        if (!_isCooledDown)
        {
            if (!IsSpawned) return;
            SendIsAttackingRpc(true);
            return;
        }

        _lastAttackTime = Time.time;
        _stats.UseLoadedAmmo();

        float angle = Vector3.SignedAngle(Vector3.forward, playerInput.Forward, Vector3.down);
        float cos = Mathf.Cos(angle * Mathf.Deg2Rad);
        float sin = Mathf.Sin(angle * Mathf.Deg2Rad);
        Vector3 muzzlePointLocalPosition = new Vector3(
            _muzzlePoint.localPosition.x * cos - _muzzlePoint.localPosition.z * sin,
            _muzzlePoint.transform.position.y,
            _muzzlePoint.localPosition.x * sin + _muzzlePoint.localPosition.z * cos
            );
        Vector3 muzzlePointPosition = transform.position + muzzlePointLocalPosition;
        Vector3 position = Attack(
            muzzlePointPosition,
            playerInput.Forward, 
            playerInput.LastReceivedStateServerTick
            );

        if (!IsSpawned) return;
        SendAttackEffectRpc(muzzlePointPosition, position);
    }

    private void SimulateClientReload()
    {
        if (_isLoadedAmmoFull || _isTotalAmmoEmpty || IsServer || !_isReloading && !_pressedReload) return;

        if (_isReloading && _pressedReloadCancel)
        {
            _isReloading = false;
            _hasRefreshedCooltime = false;
            _pressedReload = false;
            CancelReload?.Invoke();
            return;
        }

        if (!_isReloading && !_hasRefreshedCooltime)
        {
            _isReloading = true;
            _pressedReloadCancel = false;
            _hasRefreshedCooltime = true;
            _reloadStartTime = Time.time;
            StartReloading?.Invoke();
        }

        if (_isReloadFinished)
        {
            _isReloading = false;
            _hasRefreshedCooltime = false;
            _pressedReload = false;
        }
    }

    private void SimulateServerReload()
    {
        NetworkPlayerInput playerInput = _controller.LastReceivedPlayerInput;

        if (_isLoadedAmmoFull || _isTotalAmmoEmpty || !_isReloading && !playerInput.PressedReload) return;

        if (_isReloading && playerInput.PressedReloadCancel)
        {
            _isReloading = false;
            _hasRefreshedCooltime = false;
            _pressedReload = false;
            SendCancelReloadRpc();
            return;
        }

        if (!_isReloading && !_hasRefreshedCooltime)
        {
            _isReloading = true;
            _pressedReloadCancel = false;
            _hasRefreshedCooltime = true;
            _reloadStartTime = Time.time;
            SendStartReloadingRpc();
        }

        if (_isReloadFinished)
        {
            _isReloading = false;
            _hasRefreshedCooltime = false;
            _pressedReload = false;
            Reload();
        }
    }

    private Vector3 Attack(Vector3 attackPosition, Vector3 attackDirection, int lastReceivedStateServerTick)
    {
        Vector3 attackGroundPosition = attackPosition;
        attackGroundPosition.y = 0f;

        ulong targetClientId = OwnerClientId;
        float targetDistance = _fieldOfView.ViewOuterRadius;
        Vector3 targetPosition = Vector3.zero;

        foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (id == OwnerClientId) continue;
            if (PlayerDataManager.Instance.GetPlayer(id) == null || 
                PlayerDataManager.Instance.GetPlayer(id).Stats.IsDead) continue;

            NetworkPlayerState playerState =
                PlayerDataManager.Instance.GetPlayerState(id, lastReceivedStateServerTick);

            float angle = Vector3.Angle(attackDirection, playerState.Position - attackGroundPosition);
            float playerDistance = Vector3.Distance(playerState.Position, attackGroundPosition);
            float projectionDistance = playerDistance * Mathf.Sin(angle * Mathf.Deg2Rad);
            float rayDistance = playerDistance * Mathf.Cos(angle * Mathf.Deg2Rad);

            if (projectionDistance > _controller.Collider.radius || rayDistance > _fieldOfView.ViewOuterRadius || rayDistance <= 0) continue;

            if (!CanShootPlayer(attackGroundPosition, attackDirection, rayDistance)) continue;

            if (rayDistance < targetDistance)
            {
                targetClientId = id;
                targetDistance = rayDistance;
                targetPosition = playerState.Position;
            }
        }

        if (targetClientId != OwnerClientId)
        {
            if (IsServer) AttackTargetPlayer(targetClientId);
            return targetPosition;
        }

        return attackPosition + attackDirection * GetShootDistance(attackGroundPosition, attackDirection, _fieldOfView.ViewOuterRadius);
    }

    private float GetShootDistance(Vector3 attackPosition, Vector3 attackDirection, float rayDistance)
    {
        Vector3 muzzlePointLocalPosition = _muzzlePoint.transform.localPosition;
        muzzlePointLocalPosition.y = 0f;

        Vector3 position = attackPosition - attackDirection * muzzlePointLocalPosition.magnitude;
        Ray ray = new Ray(position, attackDirection);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance + muzzlePointLocalPosition.magnitude, _fieldOfView.ObstacleLayerMask)) return (hit.distance - muzzlePointLocalPosition.magnitude);

        return rayDistance;
    }

    private bool CanShootPlayer(Vector3 attackPosition, Vector3 attackDirection, float rayDistance)
    {
        Vector3 muzzlePointLocalPosition = _muzzlePoint.transform.localPosition;
        muzzlePointLocalPosition.y = 0f;

        Vector3 position = attackPosition - attackDirection * muzzlePointLocalPosition.magnitude;
        Ray ray = new Ray(position, attackDirection);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance, _fieldOfView.ObstacleLayerMask)) return false;

        return true;
    }

    private void AttackTargetPlayer(ulong id)
    {
        if (NetworkManager.Singleton.ConnectedClients[id].PlayerObject == null) return;
        NetworkManager.Singleton.ConnectedClients[id].PlayerObject.GetComponent<PlayerStats>().TakeDamage(OwnerClientId, _stats.Attack.Value);
    }

    [Rpc(SendTo.Everyone)]
    private void SendIsAttackingRpc(bool isAttacking)
    {
        if (!IsOwner || IsServer)
        {
            OnAttack?.Invoke(isAttacking);
        }
    }

    [Rpc(SendTo.Everyone)]
    private void SendAttackEffectRpc(Vector3 muzzlePointPosition, Vector3 targetPosition)
    {
        if (!IsOwner || IsServer)
        {
            _effect.PlayAttack(muzzlePointPosition, targetPosition);
        }
    }

    private void Reload()
    {
        _stats.Reload();
        SendFinishReloadingRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void SendStartReloadingRpc()
    {
        if (!IsOwner && !IsServer)
        {
            _isReloading = true;
            _reloadStartTime = Time.time;
        }
        StartReloading?.Invoke();
    }

    [Rpc(SendTo.Everyone)]
    private void SendCancelReloadRpc()
    {
        if (!IsOwner && !IsServer)
            _isReloading = false;
        CancelReload?.Invoke();
    }

    [Rpc(SendTo.Everyone)]
    private void SendFinishReloadingRpc()
    {
        if (!IsOwner && !IsServer)
        {
            _isReloading = false;
        }
        FinishReloading?.Invoke();
    }

    private void HandleAttackActionPerformed(InputAction.CallbackContext context)
    {
        _isAttacking = true;
    }

    private void HandleAttackActionCanceled(InputAction.CallbackContext context)
    {
        _isAttacking = false;
    }

    private void HandleReloadAction(InputAction.CallbackContext context)
    {
        if (_isReloading || _isLoadedAmmoFull || _isTotalAmmoEmpty) return;
        _pressedReload = true;
    }

    private void HandleReloadCancelAction(InputAction.CallbackContext context)
    {
        if (!_isReloading) return;
        _pressedReloadCancel = true;
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed += HandleAttackActionPerformed;
        _attackAction.action.canceled += HandleAttackActionCanceled;
        _reloadAction.action.performed += HandleReloadAction;
        _reloadCancelAction.action.performed += HandleReloadCancelAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed -= HandleAttackActionPerformed;
        _attackAction.action.canceled -= HandleAttackActionCanceled;
        _reloadAction.action.performed -= HandleReloadAction;
        _reloadCancelAction.action.performed -= HandleReloadCancelAction;
    }

    private void BindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.Singleton.NetworkTickSystem.Tick += SimulateServerAttack;
        NetworkManager.Singleton.NetworkTickSystem.Tick += SimulateServerReload;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.Singleton.NetworkTickSystem.Tick -= SimulateServerAttack;
        NetworkManager.Singleton.NetworkTickSystem.Tick -= SimulateServerReload;
    }
}
