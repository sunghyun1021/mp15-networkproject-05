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

    private bool _isVerified;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindAuthStateEvents();

    public void SetAuthentication(FirebaseAuth auth)
    {
        _auth = auth;
        BindAuthStateEvents();
    }

    private void ReturnToLoginPanelWithSignOut()
    {
        _auth.SignOut();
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
        await _auth.CurrentUser.SendEmailVerificationAsync();
    }

    private void Verify()
    {
        if (_isVerified)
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
        _isVerified = _auth.CurrentUser.IsEmailVerified;
    }

    private void BindAuthStateEvents()
    {
        _auth.StateChanged += OnAuthStateChanged;
    }

    private void UnbindAuthStateEvents()
    {
        _auth.StateChanged -= OnAuthStateChanged;
    }
}
