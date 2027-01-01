using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class SafeZoneController : NetworkBehaviour
{
    private NetworkVariable<int> _wave = new();

    private NetworkVariable<Vector3> _fromPosition = new();
    private NetworkVariable<Vector3> _toPosition = new();

    private NetworkVariable<float> _fromRadius = new();
    private NetworkVariable<float> _toRadius = new();

    private NetworkVariable<double> _startTime = new();

    [SerializeField] private SafeZone _safeZone;
    [SerializeField] private float _damageInvokeInterval;

    [SerializeField] private SafeZoneDataSO _safeZoneData;
    [SerializeField] private NetworkTimer _countDownTimer;
    [SerializeField] private NetworkTimer _shrinkTimer;

    [SerializeField] private TextMeshProUGUI _timer;

    private int _currentWave;
    private double _appliedTime;
    private Coroutine _damageInvokeRoutine;

    private Vector3 _currentCenter => _safeZone.transform.position;

    public override void OnNetworkSpawn()
    {
        _safeZone.SetRadius(_safeZoneData.Radius);

        BindCountDownEvents();
        StartCountDown();
        StartDamageInvokeRoutine();
    }

    private void Update()
    {
        if (!IsSpawned || _startTime.Value == _appliedTime) return;

        _appliedTime = _startTime.Value;
        _currentWave = _wave.Value;

        float elapsed = (float)(NetworkManager.ServerTime.Time - _startTime.Value);
        _safeZone.StartShrink(_fromPosition.Value, _toPosition.Value,
                              _fromRadius.Value, _toRadius.Value,
                              (float)_safeZoneData.ShrinkTime, elapsed);

        if (_currentWave > _safeZoneData.WaveCounts)
        {
            _timer.text = "Final Round";
            UnbindCountDownEvents();
        }
    }

    public override void OnNetworkDespawn()
    {
        UnbindCountDownEvents();
        StopDamageInvokeRoutine();
    }

    private void StartCountDown()
    {
        _shrinkTimer.OnTimerFinished -= StartCountDown;
        _countDownTimer.StartTimer(_safeZoneData.CoolDown);
        _countDownTimer.OnTimerFinished += StartShrink;
    }

    private void StartShrink()
    {
        _countDownTimer.OnTimerFinished -= StartShrink;
        _shrinkTimer.StartTimer(_safeZoneData.ShrinkTime);
        _shrinkTimer.OnTimerFinished += StartCountDown;
    }

    private void OnStartTimer(double time)
    {
        int min = (int)time / 60;
        int sec = (int)time % 60;

        _timer.text = $"LEFT {min:00}:{sec:00}";
    }

    private void OnStartShrink()
    {
        _timer.text = "Shrinking...";
        if (!IsServer) return;
        _wave.Value++;

        float radius = _safeZone.CurrentRadius;
        float target = _wave.Value >= _safeZoneData.WaveCounts ? 0f : radius * 0.5f;
        Vector2 random = new(Random.Range(-1f, 1f), Random.Range(-1f, 1f));

        _fromPosition.Value = _safeZone.transform.position;
        _toPosition.Value = _safeZone.GetValidPoint(target, random);
        _fromRadius.Value = radius;
        _toRadius.Value = target;
        _startTime.Value = NetworkManager.ServerTime.Time;
    }

    private void BindCountDownEvents()
    {
        _countDownTimer.OnTimerRefreshed += OnStartTimer;
        _countDownTimer.OnTimerFinished += OnStartShrink;
    }

    private void UnbindCountDownEvents()
    {
        _countDownTimer.OnTimerRefreshed -= OnStartTimer;
        _countDownTimer.OnTimerFinished -= OnStartShrink;
    }

    private void InvokeDamage()
    {
        if (!IsServer) return;

        float currentDamage = GetCurrentDamage();

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            PlayerController player = PlayerDataManager.Instance.GetPlayer(clientId);
            if (player == null) continue;

            if (!player.TryGetComponent(out PlayerStats playerStats)) continue;
            if (playerStats.Health.Value <= 0) continue;
            if (IsInsideSafezone(player.transform.position)) continue;

            playerStats.TakeDamage(currentDamage);
        }
    }

    private void StartDamageInvokeRoutine()
    {
        if (_damageInvokeRoutine != null || !IsServer) return;
        _damageInvokeRoutine = StartCoroutine(DamageInvokeRoutine());
    }

    private void StopDamageInvokeRoutine()
    {
        if (_damageInvokeRoutine == null || !IsServer) return;
        StopCoroutine(_damageInvokeRoutine);
        _damageInvokeRoutine = null;
    }

    private IEnumerator DamageInvokeRoutine()
    {
        while (true)
        {
            yield return WaitCache.GetWaitForSeconds(_damageInvokeInterval);
            if (_currentWave <= 0) continue;

            InvokeDamage();
        }
    }

    private bool IsInsideSafezone(Vector3 playerPosition)
    {
        if (Vector3.Distance(_currentCenter, playerPosition) <= _safeZone.CurrentRadius) return true;
        return false;
    }

    // TODO : 대미지 계산 때 적용
    private float GetCurrentDamage()
    {
        return ((_currentWave + 1) * _safeZoneData.DamageRatePerWave * _safeZoneData.BaseDamage) + _safeZoneData.BaseDamage;
    }
}
