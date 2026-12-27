using System.Collections;
using TMPro;
using UnityEngine;

public class AuraEffect : EffectBase
{
    private ParticleSystem _particleSystem;
    private ParticleSystem.MainModule _mainModule;
    private Transform _target;
    private Coroutine _returnRoutine;

    private void Awake() => CacheComponents();

    public override void Activate()
    {
        if (_returnRoutine != null) StopCoroutine(_returnRoutine);

        _returnRoutine = null;
        _target = null;

        base.Activate();
    }

    public override void Play(Transform target)
    {
        _target = target;
        _mainModule.loop = true;
        _particleSystem.Play();

        _returnRoutine = StartCoroutine(ReturnRoutine());
    }

    public override void Stop()
    {
        _target = null;

        if(_returnRoutine != null)
        {
            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }

        _mainModule.loop = false;
        _particleSystem.Stop(true);

        ReturnToPool();
    }

    private IEnumerator ReturnRoutine()
    {
        while(_target != null)
        {
            transform.position = _target.position;
            yield return null;
        }

        _mainModule.loop = false;
        _particleSystem.Stop(true);

        ReturnToPool();
    }

    private void CacheComponents()
    {
        _particleSystem = GetComponent<ParticleSystem>();
        _mainModule = _particleSystem.main;
    }
}
