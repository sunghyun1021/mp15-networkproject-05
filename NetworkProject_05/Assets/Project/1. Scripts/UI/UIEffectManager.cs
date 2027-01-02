using System.Collections.Generic;
using UnityEngine;

public class UIEffectManager : MonoBehaviour
{
    [SerializeField] private UIEffect[] _effectPrefabs;
    [SerializeField] private int[] _poolSizes;
    private Dictionary<UIEffect, ObjectPool<UIEffect>> _effectPrefabPool = new();
    private Dictionary<UIEffect, ObjectPool<UIEffect>> _effectPool = new();
    private HashSet<UIEffect> _usedEffects = new();

    private void Awake() => CreatePool();

    public void PlayEffect(UIEffect effectPrefab, Vector2 position, Vector3 scale, float lifetime)
    {
        if (!_effectPrefabPool.TryGetValue(effectPrefab, out ObjectPool<UIEffect> pool)) return;

        UIEffect effect = pool.Take();
        _usedEffects.Add(effect);
        _effectPool[effect] = pool;

        effect.SetReturnCallBack(ReturnToPool);
        effect.Play(position, scale, lifetime);
    }

    public void ReturnAllToPool()
    {
        foreach (UIEffect effect in _usedEffects)
        {
            if (!_effectPool.TryGetValue(effect, out ObjectPool<UIEffect> pool)) return;
            pool.Return(effect);
        }
        _usedEffects.Clear();
    }

    private void ReturnToPool(UIEffect effect)
    {
        if (!_effectPool.TryGetValue(effect, out ObjectPool<UIEffect> pool)) return;
        pool.Return(effect);
        _usedEffects.Remove(effect);
    }

    private void CreatePool()
    {
        for (int i = 0; i < _effectPrefabs.Length; i++)
        {
            if (_effectPrefabPool.ContainsKey(_effectPrefabs[i])) return;

            ObjectPool<UIEffect> effectPool = new(_effectPrefabs[i], transform, false, _poolSizes[i]);

            _effectPrefabPool.Add(_effectPrefabs[i], effectPool);
        }
    }
}
