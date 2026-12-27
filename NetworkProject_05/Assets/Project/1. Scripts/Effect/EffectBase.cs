using System;
using UnityEngine;

public abstract class EffectBase : MonoBehaviour, IPoolable
{
    private event Action<EffectBase> _returnCallback;

    public virtual void Activate()
    {
        gameObject.SetActive(true);
    }

    public virtual void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public void ReturnToPool()
    {
        _returnCallback?.Invoke(this);
    }

    public virtual void Play(Vector3 position, Quaternion rotation) { }
    public virtual void Play(Vector3 start, Vector3 end) { }
    public virtual void Play(Transform target) { }

    public virtual void Stop()
    {
        ReturnToPool();
    }

    public void SetReturnCallBack(Action<EffectBase> callback)
    {
        _returnCallback = callback;
    }
}
