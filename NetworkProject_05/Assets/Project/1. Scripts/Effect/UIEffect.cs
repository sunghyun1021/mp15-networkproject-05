using System;
using System.Collections;
using UnityEngine;

public class UIEffect : MonoBehaviour, IPoolable
{
    private RectTransform _rectTransform;
    private Coroutine _returnRoutine;

    private event Action<UIEffect> _returnCallback;

    private void Awake() => CacheComponents();

    public void Activate()
    {
        gameObject.SetActive(true);

        if (_returnRoutine != null)
        {
            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public void ReturnToPool()
    {
        _returnCallback?.Invoke(this);
    }

    public void Play(Vector2 position, Vector3 scale, float lifetime)
    {
        _rectTransform.anchoredPosition = position;
        _rectTransform.localRotation = Quaternion.identity;
        _rectTransform.localScale = scale;
        _returnRoutine = StartCoroutine(ReturnRoutine(lifetime));
    }

    public void SetReturnCallBack(Action<UIEffect> callback)
    {
        _returnCallback = callback;
    }

    private IEnumerator ReturnRoutine(float lifetime)
    {
        yield return WaitCache.GetWaitForSeconds(lifetime);

        _returnRoutine = null;
        ReturnToPool();
    }

    private void CacheComponents()
    {
        _rectTransform = GetComponent<RectTransform>();
    }
}
