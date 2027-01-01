using System.Collections.Generic;
using UnityEngine;

public class UIEffectManager : MonoBehaviour
{
    [SerializeField] private UIEffect[] _effectPrefabs;
    [SerializeField] private int[] _poolSizes;
    private Dictionary<UIEffect, ObjectPool<UIEffect>> _effectPool = new();

    private void Awake() => CreatePool();

    public void PlayEffect(UIEffect effectPrefab, Vector2 position, Vector3 scale, float lifetime)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<UIEffect> pool)) return;

        UIEffect effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(position, scale, lifetime);
    }

    private void CreatePool()
    {
        for (int i = 0; i < _effectPrefabs.Length; i++)
        {
            if (_effectPool.ContainsKey(_effectPrefabs[i])) return;

            ObjectPool<UIEffect> effectPool = new(_effectPrefabs[i], transform, false, _poolSizes[i]);
            
            _effectPool.Add(_effectPrefabs[i], effectPool);
        }
    }
}
