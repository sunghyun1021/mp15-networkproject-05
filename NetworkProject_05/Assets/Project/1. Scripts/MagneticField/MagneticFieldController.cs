using TMPro;
using Unity.Netcode;
using UnityEngine;

public class MagneticFieldController : NetworkBehaviour
{
    [SerializeField] private MagneticFieldDataSO _magneticFieldData;
    [SerializeField] private NetworkTimer _countDownTimer;
    [SerializeField] private NetworkTimer _shrinkTimer;

    [SerializeField] private TextMeshProUGUI _timer;

    private Vector3 _targetPoint;
    private int _currentWave;

    public override void OnNetworkSpawn()
    {
        _currentWave = _magneticFieldData.WaveCounts + 1;
        BindCountDownEvents();
        StartCountDown();
    }

    private void StartCountDown()
    {
        _shrinkTimer.OnTimerFinished -= StartCountDown;
        _currentWave--;

        Debug.Log($"현재 웨이브 {_currentWave}");
        
        if (_currentWave <= 0)
        {
            Debug.Log($"웨이브 종료! {_currentWave}");
            UnbindCountDownEvents();
            return;
        }
        Debug.Log("웨이브 시작");
        _countDownTimer.StartTimer(_magneticFieldData.CountDown);
        _countDownTimer.OnTimerFinished += StartShirink;
    }

    private void StartShirink()
    {
        _countDownTimer.OnTimerFinished -= StartShirink;
        _shrinkTimer.StartTimer(_magneticFieldData.Interval);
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

    private float GetCurrentDamage()
    {
        return _currentWave * _magneticFieldData.DamageRatePerWave * _magneticFieldData.BaseDamage;
    }
}
