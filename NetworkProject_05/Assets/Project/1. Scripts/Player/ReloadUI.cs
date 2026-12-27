using UnityEngine;
using UnityEngine.UI;

public class ReloadUI : MonoBehaviour
{
    [SerializeField] private GameObject _reloadUI;
    [SerializeField] private Image _gaugeImage;
    private PlayerAttack _attack;

    private void Start()
    {
        BindPlayerEvents();
        Hide();
    }
    private void Update() => UpdateGauge();
    private void OnDestroy() => UnbindPlayerEvents();

    private void UpdateGauge()
    {
        if (_attack == null || !_attack.IsReloading) return;

        _gaugeImage.transform.localScale = new Vector3(
            _attack.ElapsedTime / _attack.ReloadTime,
            _gaugeImage.transform.localScale.y,
            _gaugeImage.transform.localScale.z
            );
    }

    private void Show()
    {
        _gaugeImage.transform.localScale = new Vector3(
            0f,
            _gaugeImage.transform.localScale.y,
            _gaugeImage.transform.localScale.z
            );

        _reloadUI.SetActive(true);
    }

    private void Hide()
    {
        _reloadUI.SetActive(false);
    }

    private void CacheComponents()
    {
        _attack = PlayerDataManager.Instance.GetLocalPlayer().Attack;
        BindReloadEvents();
    }

    private void BindReloadEvents()
    {
        _attack.StartReloading += Show;
        _attack.CancelReload += Hide;
        _attack.FinishReloading += Hide;
    }

    private void UnbindReloadEvents()
    {
        if (_attack == null) return;
        _attack.StartReloading -= Show;
        _attack.CancelReload -= Hide;
        _attack.FinishReloading -= Hide;
    }

    private void BindPlayerEvents()
    {
        PlayerDataManager.Instance.LocalPlayerRegistered += CacheComponents;
        PlayerDataManager.Instance.LocalPlayerUnregistered += UnbindReloadEvents;
    }

    private void UnbindPlayerEvents()
    {
        if (PlayerDataManager.Instance == null) return;
        PlayerDataManager.Instance.LocalPlayerRegistered -= CacheComponents;
        PlayerDataManager.Instance.LocalPlayerUnregistered -= UnbindReloadEvents;
    }
}
