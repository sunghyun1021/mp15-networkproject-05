using System;
using System.Collections;
using UnityEngine;

public class SfxSource : MonoBehaviour, IPoolable
{
    [SerializeField] private AudioSource _audioSource;
    private event Action<SfxSource> _onReturn;
    private Coroutine _returnRoutine;

    private void Awake() => Init();
    public void Activate()
    {
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        if(_returnRoutine != null)
        {
            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }

        _audioSource.Stop();
        _audioSource.clip = null;

        gameObject.SetActive(false);
    }

    public void ReturnToPool()
    {
        
    }

    public void SetReturnCallback(Action<SfxSource> callback)
    {
        _onReturn = callback;
    }

    public void Play(SfxContext context, Vector3 position, bool is3d)
    {
        transform.position = position;
        _audioSource.clip = context.Clip;
        _audioSource.volume = context.Volume;
        _audioSource.pitch = 1.0f + UnityEngine.Random.Range(-context.PitchVariation, context.PitchVariation);
        _audioSource.spatialBlend = is3d ? 1.0f : 0.0f;
        _audioSource.maxDistance = context.Distance;

        _audioSource.Play();

        float duration = context.Clip.length / Mathf.Abs(_audioSource.pitch);

        if (_returnRoutine != null) StopCoroutine(_returnRoutine);
        _returnRoutine = StartCoroutine(ReturnRoutine(duration));
    }

    private IEnumerator ReturnRoutine(float duration)
    {
        yield return WaitCache.GetWaitForSeconds(duration);
        _returnRoutine = null;
        _onReturn?.Invoke(this);
    }

    private void Init()
    {
        _audioSource.rolloffMode = AudioRolloffMode.Linear;
    }
}
