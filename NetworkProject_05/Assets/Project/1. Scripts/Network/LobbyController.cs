using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour
{
    [SerializeField] private FirebaseReference _userInfo;
    [SerializeField] private LobbyProperties _lobbyProperty;
    [SerializeField] private string _gameSceneName;

    [SerializeField] private int _minPlayers;
    [SerializeField] private GameObject _lobbyPanel;

    [SerializeField] private Button _leaveButton;
    [SerializeField] private Button _readyButton;
    [SerializeField] private Button _startButton;
    private Button[] _chracterSelectButtons;

    [SerializeField] private TextMeshProUGUI _sessionNameText;
    [SerializeField] private TextMeshProUGUI _sessionCodeText;

    [SerializeField] private LobbyPlayerSlot[] _playerSlots;
    [SerializeField] private CharacterSlot[] _characterSlots;

    public event Action OnLeaveSession;
    private FirebaseAuth _auth;
    private ISession _session;
    private bool _isReady;

    private void OnEnable()
    {
        InitCharacterSlots();
        BindButtonEvents();
    }
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy()
    {
        UnbindSessionEvents();
        ResetOnExit();
    }

    public async void InitLobby(ISession session)
    {
        _session = session;
        _sessionNameText.text = _session.Name;
        _sessionCodeText.text = _session.Code;
        _auth = FirebaseAuth.DefaultInstance;

        FlagStartReadyButton(_session.IsHost);
        _startButton.interactable = false;

        SetPlayerName();
        await InitPlayerSkinAsync();

        RefreshRoom();
        BindSessionEvents();
        ShowLobbyPanel();
    }

    public void ReturnToLobby(ISession session)
    {
        _isReady = false;
        InitLobby(session);
    }

    private void ShowLobbyPanel()
    {
        _lobbyPanel.SetActive(true);
    }

    private void HideLobbyPanel()
    {
        _lobbyPanel.SetActive(false);
    }

    private void FlagStartReadyButton(bool isHost)
    {
        _startButton.gameObject.SetActive(isHost);
        _readyButton.gameObject.SetActive(!isHost);
    }

    private void InitCharacterSlots()
    {
        _chracterSelectButtons = new Button[_characterSlots.Length];
        for(int i = 0; i < _characterSlots.Length; i++)
        {
            _characterSlots[i].InitSlot(_lobbyProperty, _lobbyProperty.SkinNames[i]);
            _chracterSelectButtons[i] = _characterSlots[i].CharacterSelectButton;
        }
    }

    private void SetInteractable(bool isInteractable)
    {
        _leaveButton.interactable = isInteractable;
        _readyButton.interactable = isInteractable;
        SetCharacterSlotInteractable(isInteractable);   
    }

    private void SetCharacterSlotInteractable(bool isInteractable)
    {
        foreach (CharacterSlot slot in _characterSlots)
        {
            slot.SetInteractable(isInteractable);
        }
    }

    private async void OnStartbuttonClicked()
    {
        if (!_session.IsHost) return;

        SetInteractable(false);

        try
        {
            _session.AsHost().IsLocked = true;
            await _session.AsHost().SavePropertiesAsync();

            NetworkManager.Singleton.SceneManager.LoadScene(_gameSceneName, LoadSceneMode.Single);
        }
        catch (SessionException e)
        {
            Debug.Log($"LobbyController : Can't start game - {e.Error} / {e.Message}");
            _leaveButton.interactable = true;
            RefreshRoom();
        }
    }

    private async void OnReadyButtonClicked()
    {
        _readyButton.interactable = false;
        try
        {
            _isReady = !_isReady;
            _leaveButton.interactable = !_isReady;
            SetCharacterSlotInteractable(!_isReady);
            string nextState = _isReady ? _lobbyProperty.Ready : _lobbyProperty.Wait;

            _session.CurrentPlayer.SetProperty(
                _lobbyProperty.StateKey,
                new PlayerProperty(nextState, VisibilityPropertyOptions.Member)
                );

            await _session.SaveCurrentPlayerDataAsync();
            RefreshRoom();
        }
        catch (SessionException e)
        {
            _isReady = !_isReady;
            _leaveButton.interactable = !_isReady;
            Debug.Log($"LobbyController : Fail to Ready - {e.Error} / {e.Message}");
        }

        _readyButton.interactable = true;
    }

    private async void OnLeaveButtonClicked()
    {
        RefreshRoom();
        try
        {
            await LeaveSessionAsync();
            RefreshRoom();
            LeaveLobby();
        }
        catch (SessionException e)
        {
            Debug.Log($"LobbyController : Can't leave room - {e.Error} / {e.Message}");
        }
    }

    private async void OnCharacterSelectButtonClicked(int index)
    {
        SetInteractable(false);
        if (_startButton.interactable) _startButton.interactable = false;

        try
        {
            await _characterSlots[index].SetIconPropertyAsync(_session);
        }
        catch(SessionException e)
        {
            Debug.Log($"LobbyController : Fail to set player's icon - {e.Error} / {e.Message}");
        }

        SetInteractable(true);
        RefreshRoom();
    }

    private void BindSessionEvents()
    {
        _session.Changed += OnSessionStateChanged;
        _session.PlayerJoined += HandlePlayerJoinEvents;
        _session.PlayerHasLeft += HandlePlayerJoinEvents;
        _session.PlayerPropertiesChanged += RefreshRoom;
    }

    private void UnbindSessionEvents()
    {
        if (_session == null) return;
        _session.Changed -= OnSessionStateChanged;
        _session.PlayerJoined -= HandlePlayerJoinEvents;
        _session.PlayerHasLeft -= HandlePlayerJoinEvents;
        _session.PlayerPropertiesChanged -= RefreshRoom;
    }

    private void OnSessionStateChanged()
    {
        if (_session.State != SessionState.Connected)
        {
            LeaveLobby();
            return;
        }
    }

    private async void ResetOnExit()
    {
        if(_session == null) return;

        try
        {
            _session.CurrentPlayer.SetProperty(
            _lobbyProperty.StateKey,
            new PlayerProperty(_lobbyProperty.Wait, VisibilityPropertyOptions.Member));
            await _session.SaveCurrentPlayerDataAsync();
        }
        catch (SessionException e)
        {
            Debug.Log($"LobbyController : Fail to exit - {e.Error} / {e.Message}");
        }
    }

    private void LeaveLobby()
    {
        if (_session == null) return;

        UnbindSessionEvents();
        _session = null;

        HideLobbyPanel();
        OnLeaveSession?.Invoke();
    }

    private async void SetPlayerName()
    {
        try
        {
            DataSnapshot snapshot = await _userInfo.Value.Child(_auth.CurrentUser.UserId).Child("_nickname").GetValueAsync();
            _session.CurrentPlayer.SetProperty(_lobbyProperty.NameKey, new PlayerProperty((string)snapshot.Value, VisibilityPropertyOptions.Member));
            await _session.SaveCurrentPlayerDataAsync();
        }
        catch(SessionException e)
        {
            Debug.Log($"LobbyController : Fail to set player name properties - {e.Error} / {e.Message}");
        }
        catch(FirebaseException e)
        {
            Debug.Log($"LobbyController : Fail to load player nickname from database - {(AuthError)e.ErrorCode} / {e.Message}");
        }

        RefreshRoom();
    }

    private async Task LeaveSessionAsync()
    {
        if (_session.IsHost)
        {
            await _session.AsHost().DeleteAsync();
            return;
        }

        await _session.LeaveAsync();
    }

    private void HandlePlayerJoinEvents(string player)
    {
        Debug.Log(player);
        RefreshRoom();
    }

    private void RefreshRoom()
    {
        if (_session == null) return;
        bool allReady = _session.Players.Count >= _minPlayers;

        for (int i = 0; i < _playerSlots.Length; i++)
        {
            if (i >= _session.Players.Count)
            {
                _playerSlots[i].CleanInfo();
                continue;
            }

            bool isHost = _session.Players[i].Id == _session.Host;
            _playerSlots[i].InitInfo(_session.Players[i], isHost, _auth);
            _playerSlots[i].SetIcon(_session.Players[i]);

            if (!_playerSlots[i].IsReady) allReady = false;
        }

        RefreshStartButton(allReady);
    }

    private void RefreshStartButton(bool allReady)
    {
        if (!_session.IsHost) return;
        _startButton.interactable = allReady;
    }

    private async Task InitPlayerSkinAsync()
    {
        SetInteractable(false);
        try
        {
            _session.CurrentPlayer.SetProperty(_lobbyProperty.SkinKey,
                new PlayerProperty(
                    _lobbyProperty.SkinNames[0].SkinName,
                    VisibilityPropertyOptions.Member
                    ));

            await _session.SaveCurrentPlayerDataAsync();
            RefreshRoom();
        }
        catch(SessionException e)
        {
            Debug.Log($"LobbyController : 플레이어 스킨 초기화 실패 - {e.Error} / {e.Message}");
        }
        SetInteractable(true);
    }

    private void BindButtonEvents()
    {
        _leaveButton.onClick.AddListener(OnLeaveButtonClicked);
        _readyButton.onClick.AddListener(OnReadyButtonClicked);
        _startButton.onClick.AddListener(OnStartbuttonClicked);

        for(int i = 0; i < _chracterSelectButtons.Length; i++)
        {
            int index = i;
            _chracterSelectButtons[i].onClick.AddListener(() => OnCharacterSelectButtonClicked(index));
        }
    }

    private void UnbindButtonEvents()
    {
        _leaveButton.onClick.RemoveListener(OnLeaveButtonClicked);
        _readyButton.onClick.RemoveListener(OnReadyButtonClicked);
        _startButton.onClick.RemoveListener(OnStartbuttonClicked);

        foreach(Button characterSelectButton in _chracterSelectButtons)
        {
            characterSelectButton.onClick.RemoveAllListeners();
        }
    }
}
