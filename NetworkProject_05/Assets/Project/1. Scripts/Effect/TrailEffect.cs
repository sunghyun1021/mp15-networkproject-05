using System.Collections;
using UnityEngine;

public class TrailEffect : EffectBase 
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _trailLength;

    private LineRenderer _lineRenderer;
    private Coroutine _moveRoutine;

    private void Awake() => CacheComponents();

    public override void Play(Vector3 start, Vector3 end)
    {
        if (_moveRoutine != null) StopCoroutine(_moveRoutine);
        _moveRoutine = StartCoroutine(MoveRoutine(start, end));
    }

    private IEnumerator MoveRoutine(Vector3 start, Vector3 end)
    {
        float distance = Vector3.Distance(start, end);
        if(distance <= 0.01f)
        {
            ReturnToPool();
            yield break;
        }

        Vector3 direction = (end - start).normalized;
        float elapsed = 0.0f;

        while(elapsed < distance)
        {
            elapsed += _moveSpeed * Time.deltaTime;

            float front = Mathf.Min(elapsed, distance);
            float rear = Mathf.Max(0.0f, front - _trailLength);

            _lineRenderer.SetPosition(0, start + direction * rear);
            _lineRenderer.SetPosition(1, start + direction * front);

            yield return null;
        }

        ReturnToPool();
    }

    private void CacheComponents()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }
}
