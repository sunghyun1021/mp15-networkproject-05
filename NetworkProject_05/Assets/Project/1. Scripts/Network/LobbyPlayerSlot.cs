using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPlayerSlot : MonoBehaviour
{
    [SerializeField] private FirebaseReference _userInfo;
    [SerializeField] private LobbyProperties _lobbyProperty;

    public bool IsReady { get; private set; }

    [SerializeField] private int _idLength;

    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private TextMeshProUGUI _playerStateText;
    [SerializeField] private RawImage _characterIcon;

    public void InitInfo(IReadOnlyPlayer player, bool isHost, FirebaseAuth auth)
    {        
        if(player.Properties.TryGetValue(_lobbyProperty.NameKey, out PlayerProperty nameValue))
        {
            _playerNameText.text = nameValue.Value;
        }
        else _playerNameText.text = player.Id.Substring(0, _idLength);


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
        try
        {
            _characterIcon.enabled = true;
            if (!player.Properties.ContainsKey(_lobbyProperty.SkinKey))
            {
                _characterIcon.texture = _lobbyProperty.SearchSkinByName(_lobbyProperty.SkinNames[0].SkinName);
                return;
            }

            _characterIcon.texture = _lobbyProperty.SearchSkinByName(player.Properties[_lobbyProperty.SkinKey].Value);
        }
        catch (SessionException e)
        {
            Debug.Log($"LobbyPlayerSlot : Can't set icon {e.Error} / {e.Message}");
        }
        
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
