using System.Collections;
using UnityEngine;

public class ShrinkField : MonoBehaviour
{
    [SerializeField] private float _duration;
    private Coroutine _shrinkRoutine;

    public void StartShrink(float targetRadius)
    {
        if (_shrinkRoutine != null) StopShrink();
        _shrinkRoutine = StartCoroutine(ShrinkRoutine(targetRadius, _duration));
    }

    private void StopShrink()
    {
        if (_shrinkRoutine == null) return;
        StopCoroutine(_shrinkRoutine);
        _shrinkRoutine = null;
    }

    private IEnumerator ShrinkRoutine(float radius, float duration)
    {
        float elapsed = 0.0f;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float rate = Mathf.Clamp01(elapsed / duration);
            rate = Mathf.SmoothStep(0.0f, 1.0f, rate);
            transform.localScale = Vector3.Lerp(startScale, new Vector3(radius, 1.0f, radius), rate);
            
            yield return null;

        }
    }
}
