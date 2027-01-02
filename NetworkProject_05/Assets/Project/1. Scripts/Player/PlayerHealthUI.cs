using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    private const string PARAM_HIT = "Hit";

    [SerializeField] private PlayerStats _stats;
    [SerializeField] private CinemachineFollow _cinemachineFollow;
    [SerializeField] private Animator _animator;
    [SerializeField] private UIEffectManager _effectManager;
    [SerializeField] private UIEffect _effectPrefab;
    [SerializeField] private Image _healthWhiteImage;
    [SerializeField] private Image _healthRedImage;
    [SerializeField] private float _lerpSpeed;

    private float _initialHealthSizeX;
    private int _hitId = Animator.StringToHash(PARAM_HIT);
    private float _maxHealth => _stats.MaxHealth;
    private Coroutine _coroutine;

    private void Awake() => Init();
    private void OnEnable()
    {
        BindHealthEvents();
        _effectManager.ReturnAllToPool();
    }
    private void OnDisable() => UnbindHealthEvents();

    public void SetHealth()
    {
        float rate = _stats.Health.Value / _stats.MaxHealth;

        _healthRedImage.rectTransform.sizeDelta = GetHealthSizeDelta(rate);
        _healthWhiteImage.rectTransform.sizeDelta = GetHealthSizeDelta(rate);
    }

    private void UpdateHealth(float previous, float current)
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }

        float healthRate = current / _maxHealth;
        _healthRedImage.rectTransform.sizeDelta = GetHealthSizeDelta(healthRate);

        if (previous > current)
        {
            _coroutine = StartCoroutine(DecreaseHealthRoutine(previous, current));
        }
    }

    private IEnumerator DecreaseHealthRoutine(float previous, float current)
    {
        float healthRate = current / _maxHealth;

        ActivateHealthBarHit(previous, current);
        _healthWhiteImage.rectTransform.sizeDelta = GetHealthSizeDelta((previous + (current - previous) / 4) / _maxHealth);

        yield return WaitCache.GetWaitForSeconds(0.15f);

        DeactivateHealthBarHit();

        while (true)
        {
            if (Mathf.Abs(_healthWhiteImage.rectTransform.sizeDelta.x / _initialHealthSizeX - healthRate) < 0.01f)
            {
                _healthWhiteImage.rectTransform.sizeDelta = GetHealthSizeDelta(healthRate);
                _coroutine = null;
                yield break;
            }

            _healthWhiteImage.rectTransform.sizeDelta = GetHealthSizeDelta(
                Mathf.Lerp(_healthWhiteImage.rectTransform.sizeDelta.x / _initialHealthSizeX, healthRate, _lerpSpeed * Time.deltaTime));
            yield return null;
        }
    }

    private Vector2 GetHealthSizeDelta(float rate)
    {
        return new Vector2(
                _initialHealthSizeX * rate,
                _healthRedImage.rectTransform.sizeDelta.y
                );
    }

    private void ActivateHealthBarHit(float previous, float current)
    {
        _animator.SetBool(_hitId, true);

        Vector2 position = _healthRedImage.rectTransform.anchoredPosition
            + new Vector2(_healthRedImage.rectTransform.sizeDelta.x, 0f);
        Vector3 scale = new Vector3((previous - current) / _maxHealth, 2.5f, 1f);
        _effectManager.PlayEffect(_effectPrefab, position, scale, 0.2f);
    }

    private void DeactivateHealthBarHit()
    {
        _animator.SetBool(_hitId, false);
    }

    private void BindHealthEvents()
    {
        _stats.Health.OnValueChanged += UpdateHealth;
    }
    
    private void UnbindHealthEvents()
    {
        _stats.Health.OnValueChanged -= UpdateHealth;
    }

    private void Init()
    {
        transform.LookAt(_cinemachineFollow.FollowOffset);
        transform.Rotate(Vector3.up * 180f);
        _initialHealthSizeX = _healthRedImage.rectTransform.sizeDelta.x;
    }
}
