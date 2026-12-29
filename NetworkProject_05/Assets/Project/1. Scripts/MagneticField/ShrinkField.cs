using System.Collections;
using UnityEngine;

public class ShrinkField : MonoBehaviour
{
    [SerializeField] private float _duration;
    [SerializeField] private Transform _radiusPivot;
    [SerializeField] private Vector3 _targetPoint;
    private float _radiusRate;
    private Coroutine _shrinkRoutine;

    private void Start() => Init();

    private void Init()
    {
        _radiusRate = 1.0f / Vector3.Distance(transform.localPosition, _radiusPivot.position);
    }

    public void StartShrink(float targetRadius)
    {
        if (_shrinkRoutine != null) StopShrink();
        _shrinkRoutine = StartCoroutine(ShrinkRoutine(targetRadius, _duration, _targetPoint));
    }

    private void StopShrink()
    {
        if (_shrinkRoutine == null) return;
        StopCoroutine(_shrinkRoutine);
        _shrinkRoutine = null;
    }

    private IEnumerator ShrinkRoutine(float radius, float duration, Vector3 targetPoint)
    {
        float elapsed = 0.0f;
        float subElapsed = 0.0f;
        float firstRadius = transform.localScale.x / _radiusRate;
        Vector3 startScale = transform.localScale;

        radius *= _radiusRate;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float distance = Vector3.Distance(transform.position, targetPoint);

            if (distance * _radiusRate > transform.localScale.x - radius)
            {
                subElapsed += Time.deltaTime;
                float moveRate = Mathf.Clamp01(subElapsed / distance / (duration - elapsed));
                moveRate = Mathf.SmoothStep(0.0f, 1.0f, moveRate);
                transform.position = Vector3.Lerp(transform.position, targetPoint, moveRate);
            }
            else
            {
                subElapsed = 0.0f;
            }

            float rate = Mathf.Clamp01(elapsed / duration);
            rate = Mathf.SmoothStep(0.0f, 1.0f, rate);
            transform.localScale = Vector3.Lerp(startScale, new Vector3(radius, 1.0f, radius), rate);
            yield return null;

        }
    }
}
