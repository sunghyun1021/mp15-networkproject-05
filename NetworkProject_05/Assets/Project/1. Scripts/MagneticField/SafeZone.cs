using System.Collections;
using UnityEngine;

public class SafeZone : MonoBehaviour
{
    [SerializeField] private Transform _radiusPivot;

    private float _radiusRate;
    private float _currentRadius => transform.localScale.x / _radiusRate; 
    private Coroutine _shrinkRoutine;

    private void Start() => Init();

    private void Init()
    {
        _radiusRate = 1.0f / Vector3.Distance(transform.localPosition, _radiusPivot.position);
    }

    public void StartShrink(float targetRadius, float duration)
    {
        if (_shrinkRoutine != null) StopShrink();
        _shrinkRoutine = StartCoroutine(ShrinkRoutine(targetRadius, duration));
    }

    private void StopShrink()
    {
        if (_shrinkRoutine == null) return;
        StopCoroutine(_shrinkRoutine);
        _shrinkRoutine = null;
    }

    private IEnumerator ShrinkRoutine(float targetRadius, float duration)
    {
        float elapsed = 0.0f;
        float subElapsed = 0.0f;

        float firstRadius = _currentRadius;

        Vector3 startScale = transform.localScale;
        Vector3 targetPoint = GetValidPoint(targetRadius);

        targetRadius *= _radiusRate;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float distance = Vector3.Distance(transform.position, targetPoint);

            if (distance * _radiusRate > transform.localScale.x - targetRadius)
            {
                subElapsed += Time.deltaTime;

                float moveRate = Mathf.Clamp01(subElapsed / distance);
                transform.position = Vector3.Lerp(transform.position, targetPoint, moveRate);
            }
            else subElapsed = 0.0f;

            float rate = Mathf.Clamp01(elapsed / (duration * 0.5f));
            rate = Mathf.SmoothStep(0.0f, 1.0f, rate);

            transform.localScale = Vector3.Lerp(startScale, new Vector3(targetRadius, 1.0f, targetRadius), rate);
            yield return null;
        }
    }

    private Vector3 GetValidPoint(float radius)
    {
        float randomX = Random.Range(-1.0f, 1.0f);
        float randomZ = Random.Range(-1.0f, 1.0f);

        Vector3 direction = new(randomX, 0.0f, randomZ) ;
        direction = direction.normalized;
        direction *= _currentRadius;

        Vector3 edge = transform.position + direction;
        Vector3 targetPoint = Vector3.Lerp(edge, transform.position, radius / _currentRadius);
        Debug.Log(Vector3.Distance(edge, targetPoint));

        Debug.Log($"목표 위치 : {targetPoint}");

        return targetPoint;
    }
}
