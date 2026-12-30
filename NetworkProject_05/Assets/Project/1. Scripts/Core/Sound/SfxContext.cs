using System;
using UnityEngine;

[Serializable]
public struct SfxContext
{
    public AudioClip Clip;
    [Tooltip("피치 변동 값")][Range(0.0f, 0.5f)] public float PitchVariation;
    [Tooltip("고유 볼륨 값")][Range(0.0f, 1.0f)] public float Volume;
    [Tooltip("클립 사거리")] public float Distance;
}
