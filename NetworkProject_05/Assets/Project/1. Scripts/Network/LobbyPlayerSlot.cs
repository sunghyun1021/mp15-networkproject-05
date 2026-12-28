using System.Threading.Tasks;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPlayerSlot : MonoBehaviour
{
    [SerializeField] private LobbyProperties _lobbyProperty;

    public bool IsReady { get; private set; }

    [SerializeField] private int _idLength;

    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private TextMeshProUGUI _playerStateText;
    [SerializeField] private RawImage _characterIcon;

    public void InitInfo(IReadOnlyPlayer player, bool isHost)
    {
        string name = player.Id.Substring(0, _idLength);
        _playerNameText.text = name;
        SetIcon(player);

        if (isHost)
        {
            SetServer();
            return;
        }

        if (player.Properties != null && player.Properties.TryGetValue(_lobbyProperty.StateKey, out PlayerProperty state))
        {
            IsReady = (state.Value == _lobbyProperty.Ready);
            _playerStateText.text = state.Value;
        }
        else
        {
            IsReady = false;
            _playerStateText.text = _lobbyProperty.Wait;
        }
    }

    public void SetIcon(IReadOnlyPlayer player)
    {
        if (!player.Properties.TryGetValue(_lobbyProperty.SkinKey, out PlayerProperty property)) return;

        _characterIcon.texture = _lobbyProperty.SearchSkinByName(property.Value);
    }

    public void SetServer()
    {
        IsReady = true;
        _playerStateText.text = _lobbyProperty.Host;
    }

    public void CleanInfo()
    {
        IsReady = false;
        _playerNameText.text = "Empty";
        _playerStateText.text = " - ";
        _characterIcon.enabled = false;
    }
}
