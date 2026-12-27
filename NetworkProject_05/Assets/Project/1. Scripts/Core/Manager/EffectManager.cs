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

    /// <summary>
    /// 궤적 이펙트 생성
    /// </summary>
    /// <param name="effectPrefab">이펙트 프리팹</param>
    /// <param name="start">시작 지점</param>
    /// <param name="end">종료 지점</param>
    public void PlayTrail(EffectBase effectPrefab, Vector3 start, Vector3 end)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(start, end);
    }

    /// <summary>
    /// 지점에 일시적으로 이펙트 생성
    /// </summary>
    /// <param name="effectPrefab">이펙트 프리팹</param>
    /// <param name="position">소환 지점</param>
    /// <param name="rotation">회전 값</param>
    public void PlayEffect(EffectBase effectPrefab, Vector3 position, Quaternion rotation)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(position, rotation);
    }

    /// <summary>
    /// 지점에 일시적으로 이펙트 생성
    /// </summary>
    /// <param name="effectPrefab">이펙트 프리팹</param>
    /// <param name="target">소환 위치</param>
    public void PlayEffect(EffectBase effectPrefab, Transform target)
    {
        if (!_effectPool.TryGetValue(effectPrefab, out ObjectPool<EffectBase> pool)) return;

        EffectBase effect = pool.Take();

        effect.SetReturnCallBack(pool.Return);
        effect.Play(target.position, target.rotation);
    }

    /// <summary>
    /// 목표를 따라다니는 이펙트 생성 (취소 하지 않으면 파괴 전까지 따라감)
    /// </summary>
    /// <param name="effectPrefab">이펙트 프리팹</param>
    /// <param name="target">목표</param>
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

    /// <summary>
    /// 따라다니는 이펙트 취소
    /// </summary>
    /// <param name="effectPrefab">이펙트 프리팹</param>
    /// <param name="target">적용된 목표</param>
    public void StopAura(EffectBase effectPrefab, Transform target)
    {
        AuraContext context = new(effectPrefab, target);

        if( _activeAuras.TryGetValue(context,out EffectBase aura))
        {
            _activeAuras.Remove(context);
            aura.Stop();
        }
    }

    /// <summary>
    /// 멀티용 프리팹 → 인덱스 전환
    /// </summary>
    /// <param name="prefab">전환할 프리팹</param>
    /// <returns>인덱스</returns>
    public int GetPrefabIndex(EffectBase prefab)
    {
        if (!_prefabIndex.ContainsKey(prefab)) return -1;
        return _prefabIndex[prefab];
    }

    /// <summary>
    /// 멀티용 인덱스 → 프리팹 전환
    /// </summary>
    /// <param name="index">전환할 인덱스</param>
    /// <returns>프리팹</returns>
    public EffectBase GetPrefabByIndex(int index)
    {
        if (!_prefabIndex.ContainsValue(index)) return null;
        return _effectContexts[index].EffectPrefab;
    }
}
