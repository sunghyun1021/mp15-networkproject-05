using System;

[Serializable]
public struct EffectContext
{
    public string Name;
    public EffectBase EffectPrefab;
    public int PoolSize;
}
