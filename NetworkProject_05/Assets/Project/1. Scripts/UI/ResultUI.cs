using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private TextMeshProUGUI _rankText;
    [SerializeField] private Button _quitButton;
    [SerializeField] private string _lobbySceneName;

    private bool _isServer = false;
    private int _playerCount = 0;

    private void OnEnable() => BindBunttonEvents();
    private void Start()
    {
        _isServer = NetworkManager.Singleton.IsServer;
        _playerCount = PlayerDataManager.Instance.PlayerCount;
        BindPlayerDeadEvents();
        BindNetworkEvents();
    }
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy()
    {
        UnbindPlayerDeadEvents();
        UnbindNetworkEvents();
    }

    private void ShowResult()
    {
        _quitButton.interactable = _isServer;
        _resultPanel.SetActive(true);
    }

    private void ReturnToRoom()
    {
        NetworkManager.Singleton.SceneManager.LoadScene(_lobbySceneName, LoadSceneMode.Single);
    }

    private void ReturnToLobby()
    {
        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene(_lobbySceneName);
    }

    private void HandlePlayerDead(KillData killData)
    {
        RefreshRank(killData);
        _playerCount--;

        CheckGameFinished();
    }

    private void CheckGameFinished()
    {
        if (_playerCount > 1) return;

        ShowResult();
    }

    private void RefreshRank(KillData killData)
    {
        if (NetworkManager.Singleton.LocalClientId != killData.VictimId) return;

        Debug.Log(_playerCount);
        _rankText.text = $"# {_playerCount}";
    }

    private void HandleClientDisconnected(ulong clientId)
    {
        if (_isServer) return;
        if (clientId != NetworkManager.ServerClientId) return;

        _quitButton.interactable = true;
    }

    private void HandlePlayerRegistered()
    {
        _playerCount++;
    }

    private void OnQuitButtonClicked()
    {
        if (_isServer) ReturnToRoom();
        else ReturnToLobby();
    }

    private void BindPlayerDeadEvents()
    {
        PlayerDataManager.Instance.PlayerDead += HandlePlayerDead;
        PlayerDataManager.Instance.PlayerRegistered += HandlePlayerRegistered;
    }

    private void UnbindPlayerDeadEvents()
    {
        if (PlayerDataManager.Instance == null) return;
        PlayerDataManager.Instance.PlayerDead -= HandlePlayerDead;
        PlayerDataManager.Instance.PlayerRegistered -= HandlePlayerRegistered;
    }

    private void BindBunttonEvents()
    {
        _quitButton.onClick.AddListener(OnQuitButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _quitButton.onClick.RemoveListener(OnQuitButtonClicked);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
    }

    private void UnbindNetworkEvents()
    {
        if(NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
    }
}
