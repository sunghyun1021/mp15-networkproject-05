using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : HUDBase
{
    [SerializeField] private TextMeshProUGUI _ammoText;
    [SerializeField] private Image _gaugeImage;
    private int _totalAmmoCount;
    private int _loadedAmmoCount;
    private int _reloadCapacity;
    private float _initialGaugeSizeX;

    private void Awake() => Init();

    public override void BindPlayerEvents(ulong clientId)
    {
        base.BindPlayerEvents(clientId);
        InitAmmoCount();
        UpdateText();
        UpdateGauge();
    }

    protected override void BindHUDEvents()
    {
        _player.Stats.TotalAmmoCount.OnValueChanged += OnTotalAmmoCountChanged;
        _player.Stats.LoadedAmmoCount.OnValueChanged += OnLoadedAmmoCountChanged;
    }

    protected override void UnbindHUDEvents()
    {
        _player.Stats.TotalAmmoCount.OnValueChanged -= OnTotalAmmoCountChanged;
        _player.Stats.LoadedAmmoCount.OnValueChanged -= OnLoadedAmmoCountChanged;
    }

    private void OnTotalAmmoCountChanged(int previous, int current)
    {
        _totalAmmoCount = current;
        UpdateText();
    }

    private void OnLoadedAmmoCountChanged(int previous, int current)
    {
        _loadedAmmoCount = current;
        UpdateText();
        UpdateGauge();
    }

    private void UpdateText()
    {
        _ammoText.text = $"{_loadedAmmoCount} / {_totalAmmoCount}";
    }

    private void UpdateGauge()
    {
        _gaugeImage.rectTransform.sizeDelta = new Vector2(
            ((float)_loadedAmmoCount / _reloadCapacity) * _initialGaugeSizeX,
            _gaugeImage.rectTransform.sizeDelta.y
            );
    }

    private void InitAmmoCount()
    {
        _totalAmmoCount = _player.Stats.TotalAmmoCount.Value;
        _loadedAmmoCount = _player.Stats.LoadedAmmoCount.Value;
        _reloadCapacity = _player.Stats.ReloadCapacity;
    }

    private void Init()
    {
        _initialGaugeSizeX = _gaugeImage.rectTransform.sizeDelta.x;
    }
}
