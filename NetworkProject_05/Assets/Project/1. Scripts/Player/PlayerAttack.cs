using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private InputActionReference _reloadAction;
    [SerializeField] private PlayerStats _stats;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private LayerMask _playerLayerMask;
    [SerializeField] private float _attackCooldown;
    [SerializeField] private float _reloadTime;
    private GameObject _targetPlayer;
    private float _lastAttackTime;
    private float _reloadStartTime;
    private bool _isAttacking;
    private bool _isReloading;
    private bool _pressedReload;
    private bool _hasRefreshedCooltime;
    private bool _canAttack => (Time.time - _lastAttackTime >= _attackCooldown) &&
                                _stats.LoadedAmmoCount.Value > 0;
    private bool _isReloadFinished => Time.time - _reloadStartTime >= _reloadTime;

    public bool IsAttacking => _isAttacking;
    public bool IsReloading => _isReloading;
    public bool PressedReload => _pressedReload;

    public override void OnNetworkSpawn()
    {
        BindInputActions();
        BindNetworkEvents();
    }

    private void Update()
    {
        SimulateClientAttack();
        SimulateClientReload();
        DrawRay();
    }

    public override void OnNetworkDespawn()
    {
        UnbindInputActions();
        UnbindNetworkEvents();
    }

    // µð¹ö±ë¿ë
    private void DrawRay()
    {
        Debug.DrawRay(_muzzlePoint.position, _fieldOfView.transform.forward * _fieldOfView.ViewOuterRadius, Color.red);
    }

    private void SimulateClientAttack()
    {
        if (IsServer || !IsOwner || !_isAttacking || !_canAttack) return;
        Vector3 position = transform.position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);
        _lastAttackTime = Time.time;
    }

    private void SimulateServerAttack()
    {
        int tick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerInput playerInput = PlayerDataManager.Instance.GetPlayerInput(OwnerClientId, tick);
        if (!playerInput.IsAttacking || !_canAttack) return;
        _lastAttackTime = Time.time;
        _stats.UseLoadedAmmo();

        NetworkPlayerState playerState = PlayerDataManager.Instance.GetPlayerState(OwnerClientId, tick);
        Vector3 position = playerState.Position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);

        Attack(position, playerState.Forward);
    }

    private void SimulateClientReload()
    {
        if (IsServer || !_isReloading && !_pressedReload) return;

        if (!_isReloading && !_hasRefreshedCooltime)
        {
            _isReloading = true;
            _hasRefreshedCooltime = true;
            _reloadStartTime = Time.time;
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
        int tick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerInput playerInput = PlayerDataManager.Instance.GetPlayerInput(OwnerClientId, tick);
        
        if (!_isReloading && !playerInput.PressedReload) return;

        if (!_isReloading && !_hasRefreshedCooltime)
        {
            _isReloading = true;
            _hasRefreshedCooltime = true;
            _reloadStartTime = Time.time;
        }

        if (_isReloadFinished)
        {
            _isReloading = false;
            _hasRefreshedCooltime = false;
            _pressedReload = false;
            Reload();
        }
    }

    private void Attack(Vector3 attackPosition, Vector3 attackDirection)
    {
        Ray ray = new Ray(attackPosition, attackDirection);

        RaycastHit hit;

        if (!Physics.Raycast(ray, out hit, _fieldOfView.ViewOuterRadius, _playerLayerMask)) return;

        GameObject player = hit.collider.gameObject;
        float distance = hit.distance;

        if (Physics.Raycast(ray, out hit, distance, _fieldOfView.ObstacleLayerMask)) return;
        _targetPlayer = player;

        AttackTargetPlayer();
    }

    private void AttackTargetPlayer()
    {
        _targetPlayer.GetComponent<PlayerStats>().TakeDamage(OwnerClientId, _stats.Attack.Value);
    }

    private void Reload()
    {
        _stats.Reload();
        ReloadRpc();
    }

    [Rpc(SendTo.Owner)]
    private void ReloadRpc()
    {
        Debug.Log("Owner Reloaded");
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
        if (_isReloading) return;
        Debug.Log("Pressed Reload");
        _pressedReload = true;
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed += HandleAttackActionPerformed;
        _attackAction.action.canceled += HandleAttackActionCanceled;
        _reloadAction.action.performed += HandleReloadAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed -= HandleAttackActionPerformed;
        _attackAction.action.canceled -= HandleAttackActionCanceled;
        _reloadAction.action.performed -= HandleReloadAction;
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
