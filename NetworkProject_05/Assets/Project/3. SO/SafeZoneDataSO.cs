using UnityEngine;

[CreateAssetMenu(fileName = "MagneticFieldDataSO", menuName = "Scriptable Objects/MagneticFieldDataSO")]
public class SafeZoneDataSO : ScriptableObject
{
    [Header("Info")]
    [Tooltip("SafeZone Activation Cool Down")]public double CoolDown;
    [Tooltip("SafeZone Shrinking Time")] public double ShrinkTime;
    [Tooltip("Count of Waves")] public int WaveCounts;
    [Tooltip("Basic Damage")] public float BaseDamage;
    [Tooltip("Damage Increase Rate per Wave")] public float DamageRatePerWave;
    [Tooltip("Radius")] public float Radius;
}
