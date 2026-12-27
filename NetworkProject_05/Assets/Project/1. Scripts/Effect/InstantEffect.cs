using System.Collections;
using UnityEngine;

public class InstantEffect : EffectBase
{
    private ParticleSystem _particleSystem;
    private Coroutine _returnRoutine;

    private void Awake() => CacheComponents();

    public override void Activate()
    {
        if (_returnRoutine != null)
        {
            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }
        base.Activate();
    }

    public override void Deactivate()
    {
        base.Deactivate();
    }

    public override void Play(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        _returnRoutine = StartCoroutine(ReturnRoutine(_particleSystem.main.duration));
    }

    private IEnumerator ReturnRoutine(float lifetime)
    {
        yield return WaitCache.GetWaitForSeconds(lifetime);
        _returnRoutine = null;
        ReturnToPool();
    }

    private void CacheComponents()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }
}
