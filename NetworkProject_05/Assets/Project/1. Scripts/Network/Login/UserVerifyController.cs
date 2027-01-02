using Firebase.Auth;
using System;
using TMPro;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class UserVerifyController : MonoBehaviour
{
    private FirebaseAuth _auth;

    [Header("Panels")]
    [SerializeField] private GameObject _verifyPanel;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _titlePanel;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _emailGuideText;

    [Header("Buttons")]
    [SerializeField] private Button _completeButton;
    [SerializeField] private Button _sendEmailButton;
    [SerializeField] private Button _logOutButton;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindAuthStateEvents();

    public void SetAuthentication(FirebaseAuth auth)
    {
        _auth = auth;
        BindAuthStateEvents();
    }

    private void SetInteractable(bool isInteractable)
    {
        _completeButton.interactable = isInteractable;
        _sendEmailButton.interactable = isInteractable;
        _logOutButton.interactable = isInteractable;
    }

    private void ReturnToLoginPanelWithSignOut()
    {
        _auth.SignOut();
        LoginChecker.IsLoggedIn = false;
        _verifyPanel.SetActive(false);
        _loginPanel.SetActive(true);
    }

    private void ChangeToTitlePanel()
    {
        _verifyPanel.SetActive(false);
        _titlePanel.SetActive(true);
    }

    public async void SendEmail()
    {
        SetInteractable(false);
        await _auth.CurrentUser.SendEmailVerificationAsync();
        SetInteractable(true);
    }

    private async void Verify()
    {
        SetInteractable(false);
        await _auth.CurrentUser.ReloadAsync();
        SetInteractable(true);
        if (_auth.CurrentUser.IsEmailVerified)
        {
            _verifyPanel.SetActive(false);
            Debug.Log("UserVerifyController : 인증 성공");
            ChangeToTitlePanel();
            return;
        }
        Debug.Log("UserVerifyController : 인증 실패");
    }

    private void OnCompleteButtonClicked() => Verify();

    private void OnSendEmailButtonClicked() => SendEmail();

    private void OnLogOutButtonClicked() => ReturnToLoginPanelWithSignOut();

    private void BindButtonEvents()
    {
        _completeButton.onClick.AddListener(OnCompleteButtonClicked);
        _sendEmailButton.onClick.AddListener(OnSendEmailButtonClicked);
        _logOutButton.onClick.AddListener(OnLogOutButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _completeButton.onClick.RemoveListener(OnCompleteButtonClicked);
        _sendEmailButton.onClick.RemoveListener(OnSendEmailButtonClicked);
        _logOutButton.onClick.RemoveListener(OnLogOutButtonClicked);
    }

    private void OnAuthStateChanged(object sender, EventArgs eventArgs)
    {
        if (_auth.CurrentUser == null) return;
        _emailGuideText.text = _auth.CurrentUser.Email;
    }

    private void BindAuthStateEvents()
    {
        _auth.StateChanged += OnAuthStateChanged;
    }

    private void UnbindAuthStateEvents()
    {
        if (_auth == null) return;
        _auth.StateChanged -= OnAuthStateChanged;
    }
}
