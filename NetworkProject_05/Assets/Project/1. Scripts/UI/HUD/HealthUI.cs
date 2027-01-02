using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : HUDBase
{
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private Image _gaugeImage;
    private float _currentHealth;
    private float _maxHealth;
    private float _initialGaugeSizeX;

    private void Awake() => Init();

    public override void BindPlayerEvents(ulong clientId)
    {
        base.BindPlayerEvents(clientId);
        InitHealth();
        UpdateText();
        UpdateGauge();
    }

    protected override void BindHUDEvents()
    {
        _player.Stats.Health.OnValueChanged += OnHealthChanged;
    }

    protected override void UnbindHUDEvents()
    {
        _player.Stats.Health.OnValueChanged += OnHealthChanged;
    }

    private void OnHealthChanged(float previous, float current)
    {
        _currentHealth = current;
        UpdateText();
        UpdateGauge();
    }

    private void UpdateText()
    {
        _healthText.text = $"{_currentHealth:F0} / {_maxHealth:F0}";
    }

    private void UpdateGauge()
    {
        _gaugeImage.rectTransform.sizeDelta = new Vector2(
            (_currentHealth / _maxHealth) * _initialGaugeSizeX,
            _gaugeImage.rectTransform.sizeDelta.y
            );
    }

    private void InitHealth()
    {
        _currentHealth = _player.Stats.Health.Value;
        _maxHealth = _player.Stats.MaxHealth;
    }

    private void Init()
    {
        _initialGaugeSizeX = _gaugeImage.rectTransform.sizeDelta.x;
    }
}
