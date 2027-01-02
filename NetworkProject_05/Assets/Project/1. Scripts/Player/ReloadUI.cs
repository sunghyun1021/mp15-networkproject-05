using UnityEngine;
using UnityEngine.UI;

public class ReloadUI : HUDBase
{
    [SerializeField] private GameObject _reloadUI;
    [SerializeField] private Image _gaugeImage;
    private PlayerAttack _attack;
    private float _initialGaugeSizeX;

    private void Awake() => Init();
    private void Start() => Hide();
    private void Update() => UpdateGauge();
    private void OnDestroy() => UnbindPlayerEvents();

    protected override void BindHUDEvents()
    {
        _attack = _player.Attack;
        _attack.StartReloading += Show;
        _attack.CancelReload += Hide;
        _attack.FinishReloading += Hide;
    }

    protected override void UnbindHUDEvents()
    {
        if (_attack == null) return;
        _attack.StartReloading -= Show;
        _attack.CancelReload -= Hide;
        _attack.FinishReloading -= Hide;
        Hide();
    }

    private void UpdateGauge()
    {
        if (_attack == null || !_attack.IsReloading) return;

        if (_reloadUI.activeSelf == false) _reloadUI.SetActive(true);

        _gaugeImage.rectTransform.sizeDelta = GetSizeDelta(_attack.ElapsedTime / _attack.ReloadTime);
    }

    private void Show()
    {
        _gaugeImage.rectTransform.sizeDelta = GetSizeDelta(0f);

        _reloadUI.SetActive(true);
    }

    private void Hide()
    {
        _reloadUI.SetActive(false);
    }

    private Vector2 GetSizeDelta(float rate)
    {
        return new Vector2(
                _initialGaugeSizeX * rate,
                _gaugeImage.rectTransform.sizeDelta.y
                );
    }

    private void Init()
    {
        _initialGaugeSizeX = _gaugeImage.rectTransform.sizeDelta.x;
    }
}
