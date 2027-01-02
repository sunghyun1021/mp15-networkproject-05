using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [SerializeField] private float _initialHealth;
    [SerializeField] private float _initialAttack;
    [SerializeField] private float _initialArmor;
    [SerializeField] private int _initialAmmoCount;
    [SerializeField] private int _reloadCapacity;
    [SerializeField] private NetworkVariable<float> _health;
    [SerializeField] private NetworkVariable<float> _attack;
    [SerializeField] private NetworkVariable<float> _armor;
    [SerializeField] private NetworkVariable<int> _totalAmmoCount;
    [SerializeField] private NetworkVariable<int> _loadedAmmoCount;
    [SerializeField] private float _killCountTime;
    private ulong _lastAttackerId;
    private float _lastTimeDamagedByPlayer;
    private PlayerInventory _playerInventory;
    
    public float MaxHealth => _initialHealth;
    public int ReloadCapacity => _reloadCapacity;
    public NetworkVariable<float> Health => _health;
    public NetworkVariable<float> Attack => _attack;
    public NetworkVariable<float> Armor => _armor;
    public NetworkVariable<int> TotalAmmoCount => _totalAmmoCount;
    public NetworkVariable<int> LoadedAmmoCount => _loadedAmmoCount;

    public event Action OnDead;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            InitRandom();
            InitStats();    
        }

        if (IsOwner)
        {
            BindEquipmentChangeEvent();
        }
    }

    public override void OnDestroy()
    {
        Debug.Log($"PlayerStats OnDestroy");
        UnbindEquipmentChangeEvent();   
    }

    public void InitStats()
    {
        _health.Value = _initialHealth;
        _attack.Value = _initialAttack;
        _armor.Value = _initialArmor;
        _totalAmmoCount.Value = _initialAmmoCount;
    }

    public void AddHealth(float amount)
    {
        _health.Value = Mathf.Clamp(_health.Value + amount, 0, MaxHealth);
    }

    public void TakeDamage(ulong attackerId, float damage)
    {
        _health.Value = Mathf.Clamp(_health.Value - CalculateDamage(damage), 0, MaxHealth);
        _lastAttackerId = attackerId;
        _lastTimeDamagedByPlayer = Time.time;

        if (_health.Value <= 0)
        {
            SendPlayerDiedRpc(attackerId, OwnerClientId);
            NetworkObject.Despawn(true);
        }
    }

    public void TakeDamage(float damage)
    {
        _health.Value = Mathf.Clamp(_health.Value - CalculateDamage(damage), 0, MaxHealth);

        if (_health.Value <= 0)
        {
            if (Time.time < _lastTimeDamagedByPlayer + _killCountTime)
            {
                SendPlayerDiedRpc(_lastAttackerId, OwnerClientId);
            }
            else
            {
                SendPlayerDiedRpc(OwnerClientId, OwnerClientId);
            }
            NetworkObject.Despawn(true);
        }
    }

    public void UseLoadedAmmo()
    {
        if (_loadedAmmoCount.Value == 0) return;
        _loadedAmmoCount.Value--;
    }

    public void Reload()
    {
        int loadableAmmoCount = _reloadCapacity - _loadedAmmoCount.Value;

        if (_totalAmmoCount.Value >= loadableAmmoCount)
        {
            _loadedAmmoCount.Value += loadableAmmoCount;
            _totalAmmoCount.Value -= loadableAmmoCount;
        }
        else
        {
            _loadedAmmoCount.Value += _totalAmmoCount.Value;
            _totalAmmoCount.Value = 0;
        }
    }

    [Rpc(SendTo.Everyone)]
    private void SendPlayerDiedRpc(ulong killerId, ulong victimId)
    {
        OnDead?.Invoke();
        PlayerDataManager.Instance.OnPlayerDead(killerId, victimId);
    }

    private void InitRandom()
    {
        int seed = DateTime.UtcNow.Millisecond;
        UnityEngine.Random.InitState(seed);
    }

    private float CalculateDamage(float attackValue)
    {
        Debug.Log($"attackValue : {attackValue}");
        float damage = Mathf.Clamp(attackValue - _armor.Value, attackValue / 20, attackValue);
        float random = UnityEngine.Random.Range(0f, 1f);

        damage = Mathf.Lerp(damage * 0.85f, damage, random);

        return damage;
    }

    private void OnWeaponChanged()
    {
        SendAttackChangedRpc(_playerInventory.GetAttackValue());
    }
    
    private void OnArmorChanged()
    {
        //SendArmorChangedRpc(_playerInventory.getar());
    }
    
    [Rpc(SendTo.Server)]
    private void SendAttackChangedRpc(float value)
    {
        _attack.Value = value;
        Debug.Log($"공격력 : {_attack.Value}");
    }
    
    [Rpc(SendTo.Server)]
    private void SendArmorChangedRpc()
    {
        
    }

    private void BindEquipmentChangeEvent()
    {
        _playerInventory = InventoryUIManager.Instance.PlayerInventory;

        _playerInventory.OnWeaponSlotChanged += OnWeaponChanged;
        _playerInventory.OnArmorSlotChanged += OnArmorChanged;
    }
    
    private void UnbindEquipmentChangeEvent()
    {
        if (_playerInventory == null) return;
        
        _playerInventory.OnWeaponSlotChanged -= OnWeaponChanged;
        _playerInventory.OnArmorSlotChanged -= OnArmorChanged;
        
        _playerInventory = null;
    }
}
