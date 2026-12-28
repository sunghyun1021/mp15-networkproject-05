using UnityEngine;

[CreateAssetMenu(fileName = "MagneticFieldDataSO", menuName = "Scriptable Objects/MagneticFieldDataSO")]
public class MagneticFieldDataSO : ScriptableObject
{
    [Tooltip("웨이브 당 시간")]public double CountDown;
    [Tooltip("웨이브 사이 틈")] public double Interval;
    [Tooltip("웨이브 개수")] public int WaveCounts;
    [Tooltip("기본 대미지")] public float BaseDamage;
    [Tooltip("대미지 증가 배율")] public float DamageRatePerWave;
    [Tooltip("시작 시 원주율")] public float Radius;
}
