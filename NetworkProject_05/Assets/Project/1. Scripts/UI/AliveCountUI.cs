using TMPro;
using UnityEngine;

public class AliveCountUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _aliveCountText;

    private void OnEnable() => BindPlayerEvents();
    private void OnDisable() => UnbindPlayerEvents();

    private void UpdateText()
    {
        _aliveCountText.text = PlayerDataManager.Instance.PlayerCount.ToString();
    }

    private void BindPlayerEvents()
    {
        PlayerDataManager.Instance.PlayerRegistered += UpdateText;
        PlayerDataManager.Instance.PlayerUnregisterd += UpdateText;
    }

    private void UnbindPlayerEvents()
    {
        if (PlayerDataManager.Instance == null) return;
        PlayerDataManager.Instance.PlayerRegistered -= UpdateText;
        PlayerDataManager.Instance.PlayerUnregisterd -= UpdateText;
    }
}
