using TMPro;
using Unity.Netcode;
using UnityEngine;

public class SafeZoneController : NetworkBehaviour
{
    private NetworkVariable<Vector2> _randomCoordinate = new();

    [SerializeField] private SafeZone _safeZone;

    [SerializeField] private SafeZoneDataSO _safeZoneData;
    [SerializeField] private NetworkTimer _countDownTimer;
    [SerializeField] private NetworkTimer _shrinkTimer;

    [SerializeField] private TextMeshProUGUI _timer;

    private int _currentWave;
    private float _radius;

    public override void OnNetworkSpawn()
    {
        _radius = _safeZoneData.Radius;
        BindCountDownEvents();
        StartCountDown();
    }

    private void StartCountDown()
    {
        _shrinkTimer.OnTimerFinished -= StartCountDown;
        _countDownTimer.StartTimer(_safeZoneData.CoolDown);
        _countDownTimer.OnTimerFinished += StartShirink;
    }

    private void StartShirink()
    {
        _countDownTimer.OnTimerFinished -= StartShirink;
        _shrinkTimer.StartTimer(_safeZoneData.ShrinkTime);
        _shrinkTimer.OnTimerFinished += StartCountDown;

        if (_currentWave > _safeZoneData.WaveCounts)
        {
            _timer.text = "Final Round";

            UnbindCountDownEvents();
            return;
        }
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
        _currentWave++;

        if (IsHost) _randomCoordinate.Value = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f));

        _safeZone.StartShrink(_radius, (float)_safeZoneData.ShrinkTime, _safeZone.GetValidPoint(_radius, _randomCoordinate.Value));
        _radius *= _currentWave >= _safeZoneData.WaveCounts ? 0.0f : 0.5f;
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

    // TODO : 대미지 계산 때 적용
    private float GetCurrentDamage()
    {
        return _currentWave * _safeZoneData.DamageRatePerWave * _safeZoneData.BaseDamage;
    }
}
