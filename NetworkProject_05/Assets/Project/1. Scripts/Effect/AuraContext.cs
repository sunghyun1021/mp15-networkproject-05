using System;
using UnityEngine;

public struct AuraContext
{
    public EffectBase AuraPrefab;
    public Transform Target;

    public AuraContext(EffectBase auraPrefab, Transform target)
    {
        AuraPrefab = auraPrefab;
        Target = target;
    }
}
