using System.Collections;
using UnityEngine;

public class SafeZone : MonoBehaviour
{
    [SerializeField] private Transform _radiusPivot;

    private float _radiusRate;
    private float _currentRadius => transform.localScale.x / _radiusRate; 
    private Coroutine _shrinkRoutine;
    public float CurrentRadius => _currentRadius;

    private void Awake() => Init();

    private void Init()
    {
        _radiusRate = transform.localScale.x / Vector3.Distance(transform.localPosition, _radiusPivot.position);
    }

    public void SetRadius(float radius)
    {
        float scale = radius * _radiusRate;
        transform.localScale = new Vector3(scale, transform.localScale.y, scale);
    }

    public void StartShrink(Vector3 from, Vector3 to, float fromRadius, float toRadius, float duration, float elapsed)
    {
        if (_shrinkRoutine != null) StopShrink();
        _shrinkRoutine = StartCoroutine(ShrinkRoutine(from, to, fromRadius, toRadius, duration, elapsed));
    }

    private void StopShrink()
    {
        if (_shrinkRoutine == null) return;
        StopCoroutine(_shrinkRoutine);
        _shrinkRoutine = null;
    }

    private IEnumerator ShrinkRoutine(Vector3 from, Vector3 to, float fromRadius, float toRadius, float duration, float elapsed)
    {
        float moveTime = duration * 0.5f;

        while (true)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / moveTime);
            transform.position = Vector3.Lerp(from, to, t);
            SetRadius(Mathf.Lerp(fromRadius, toRadius, t));

            if (elapsed >= moveTime) yield break;
            yield return null;
            elapsed += Time.deltaTime;
        }
    }

    public Vector3 GetValidPoint(float radius, Vector2 randomValue)
    {
        Vector3 direction = new Vector3(randomValue.x, 0.0f, randomValue.y).normalized;
        return transform.position + direction * (CurrentRadius - radius);
    }
}
