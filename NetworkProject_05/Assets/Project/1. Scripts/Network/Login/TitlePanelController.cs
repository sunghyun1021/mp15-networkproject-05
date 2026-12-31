using Firebase.Auth;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitlePanelController : MonoBehaviour
{
    [Header("Scene to change")]
    [SerializeField] private string _lobbySceneName;

    [Header("Panels")]
    [SerializeField] private GameObject _titlePanel;
    [SerializeField] private GameObject _loginPanel;

    [Header("Buttons")]
    [SerializeField] private Button _gameStartButton;
    [SerializeField] private Button _settingButton;
    [SerializeField] private Button _creditButton;
    [SerializeField] private Button _quitButton;
    [SerializeField] private Button _logOutButton;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _userEmailText;

    private FirebaseAuth _auth;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindAuthEvents();

    public void SetAuthentication(FirebaseAuth auth)
    {
        _auth = auth;
        BindAuthEvents();
    }

    private void GoToLobby()
    {
        LoginChecker.IsLoggedIn = true;
        SceneManager.LoadScene(_lobbySceneName);
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void LogOut()
    {
        if (_auth == null) return;
        _auth.SignOut();
        LoginChecker.IsLoggedIn = false;
        ReturnToLoginPanel();
    }

    private void ReturnToLoginPanel()
    {
        _titlePanel.SetActive(false);
        _loginPanel.SetActive(true);
    }

    private void RefreshEmailText()
    {
        _userEmailText.text = _auth.CurrentUser.Email;
    }

    private void OnGameStartButtonClicked() => GoToLobby();

    private void OnSettingButtonClicked()
    {
        Debug.Log("설정 버튼 미구현");
    }

    private void OnCreditButtonClicked()
    {
        Debug.Log("크레딧 버튼 미구현");
    }

    private void OnQuitButtonClicked() => QuitGame();
    private void OnLogOutButtonClicked() => LogOut();

    private void OnAuthStateChanged(object sender, EventArgs eventArgs)
    {
        if (_auth.CurrentUser == null) return;
        RefreshEmailText();
    }

    private void BindAuthEvents()
    {
        _auth.StateChanged += OnAuthStateChanged;
    }

    private void UnbindAuthEvents()
    {
        if (_auth == null) return;
        _auth.StateChanged -= OnAuthStateChanged;
    }

    private void BindButtonEvents()
    {
        _gameStartButton.onClick.AddListener(OnGameStartButtonClicked);
        _settingButton.onClick.AddListener(OnSettingButtonClicked);
        _creditButton.onClick.AddListener(OnCreditButtonClicked);
        _quitButton.onClick.AddListener(OnQuitButtonClicked);
        _logOutButton.onClick.AddListener(OnLogOutButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _gameStartButton.onClick.RemoveListener(OnGameStartButtonClicked);
        _settingButton.onClick.RemoveListener(OnSettingButtonClicked);
        _creditButton.onClick.RemoveListener(OnCreditButtonClicked);
        _quitButton.onClick.RemoveListener(OnQuitButtonClicked);
        _logOutButton.onClick.RemoveListener(OnLogOutButtonClicked);

    }
}
