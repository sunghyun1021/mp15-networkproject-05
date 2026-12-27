using System.Collections.Generic;
using UnityEngine;

public class EffectManager : SingletonBehaviour<EffectManager>
{
    [SerializeField] private EffectContext[] _effectContexts;
    private Dictionary<EffectBase, ObjectPool<EffectBase>> _effectPool = new();
    private Dictionary<EffectBase, int> _prefabIndex = new();
    private Dictionary<AuraContext, EffectBase> _activeAuras = new();

    private void Awake()
    {
        SetSingleton();
        CreatePool();
    }

    private void CreatePool()
    {
        for (int i = 0; i < _effectContexts.Length; i++)
        {
            if (_effectPool.ContainsKey(_effectContexts[i].EffectPrefab)) return;

            ObjectPool<EffectBase> effectPool = new(_effectContexts[i].EffectPrefab, transform, true, _effectContexts[i].PoolSize);
            _effectPool.Add(_effectContexts[i].EffectPrefab, effectPool);
            _prefabIndex.Add(_effectContexts[i].EffectPrefab, i);
        }
    }

    public void PlayTrail(EffectBase effectPrefab, Vector3 start, Vector3 end)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(start, end);
    }

    public void PlayEffect(EffectBase effectPrefab, Vector3 position, Quaternion rotation)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(position, rotation);
    }

    public void PlayEffect(EffectBase effectPrefab, Transform targetTransform)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(targetTransform.position, targetTransform.rotation);
    }

    public void PlayAura(EffectBase effectPrefab, Transform target)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        AuraContext context = new(effectPrefab, target);

        if (_activeAuras.TryGetValue(context, out EffectBase existAura))
        {
            existAura.Stop();
            _activeAuras.Remove(context);
        }

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(
            (effectBase) =>
            {
                _activeAuras.Remove(context);
                pool.Return(effectBase);
            }
            );
        effect.Play(target);

        _activeAuras.Add(context, effect);
    }

    public void StopAura(EffectBase effectPrefab, Transform target)
    {
        AuraContext context = new(effectPrefab, target);

        if( _activeAuras.TryGetValue(context,out EffectBase aura))
        {
            _activeAuras.Remove(context);
            aura.Stop();
        }
    }

    public int GetPrefabIndex(EffectBase prefab)
    {
        if (!_prefabIndex.ContainsKey(prefab)) return -1;
        return _prefabIndex[prefab];
    }

    public EffectBase GetPrefabByIndex(int index)
    {
        if (!_prefabIndex.ContainsValue(index)) return null;
        return _effectContexts[index].EffectPrefab;
    }
}
