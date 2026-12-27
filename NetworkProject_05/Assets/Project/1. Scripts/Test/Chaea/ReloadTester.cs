using TMPro;
using UnityEngine;

public class ReloadTester : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _ammoText;
    private PlayerController _localPlayer;
    private int _totalAmmoCount;
    private int _loadedAmmoCount;

    private void Start() => BindPlayerEvents();
    private void OnDestroy() => UnbindPlayerEvents();

    private void UpdateText()
    {
        _ammoText.text = $"{_loadedAmmoCount} / {_totalAmmoCount}";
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
    }

    private void InitAmmoCount()
    {
        _totalAmmoCount = _localPlayer.Stats.TotalAmmoCount.Value;
        _loadedAmmoCount = _localPlayer.Stats.LoadedAmmoCount.Value;
    }

    private void BindLocalPlayerEvents()
    {
        _localPlayer = PlayerDataManager.Instance.GetLocalPlayer();
        _localPlayer.Stats.TotalAmmoCount.OnValueChanged += OnTotalAmmoCountChanged;
        _localPlayer.Stats.LoadedAmmoCount.OnValueChanged += OnLoadedAmmoCountChanged;
        InitAmmoCount();
        UpdateText();
    }

    private void UnbindLocalPlayerEvents()
    {
        if (_localPlayer == null) return;
        _localPlayer.Stats.TotalAmmoCount.OnValueChanged -= OnTotalAmmoCountChanged;
        _localPlayer.Stats.LoadedAmmoCount.OnValueChanged -= OnLoadedAmmoCountChanged;
        _ammoText.gameObject.SetActive(false);
    }

    private void BindPlayerEvents()
    {
        PlayerDataManager.Instance.OnLocalPlayerRegistered += BindLocalPlayerEvents;
        PlayerDataManager.Instance.OnLocalPlayerUnregistered += UnbindLocalPlayerEvents;
    }

    private void UnbindPlayerEvents()
    {
        if (PlayerDataManager.Instance == null) return;
        PlayerDataManager.Instance.OnLocalPlayerRegistered -= BindLocalPlayerEvents;
        PlayerDataManager.Instance.OnLocalPlayerUnregistered -= UnbindLocalPlayerEvents;
    }
}
