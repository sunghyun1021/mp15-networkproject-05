using Firebase;
using Firebase.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserLoginController : MonoBehaviour
{
    [Header("Database References")]
    [SerializeField] private FirebaseReference _userInfoRef;

    [Header("Panels")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _registerPanel;
    [SerializeField] private GameObject _verifyPanel;
    [SerializeField] private GameObject _titlePanel;

    [Header("Input Fields")]
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;

    [Header("Toggles")]
    [SerializeField] private Toggle _autoLoginToggle;

    [Header("Buttons")]
    [SerializeField] private Button _loginButton;
    [SerializeField] private Button _registerButton;
    [SerializeField] private Button _quitButton;

    FirebaseAuth _auth;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    public void SetAuthentication(FirebaseAuth auth)
    {
        _auth = auth;
    }

    private void SetInteractable(bool isInteractable)
    {
        _loginButton.interactable = isInteractable;
        _registerButton.interactable = isInteractable;
        _quitButton.interactable = isInteractable;
    }

    private void ChangeToRegisterPanel()
    {
        _loginPanel.SetActive(false);
        _registerPanel.SetActive(true);
    }

    private void ChangeToVerifyPanel()
    {
        _loginPanel.SetActive(false);
        _verifyPanel.SetActive(true);
    }

    private void ChangeToTitlePanel()
    {
        _loginPanel.SetActive(false);
        _titlePanel.SetActive(true);
    }

    private void InitInputFields()
    {
        _emailInputField.text = string.Empty;
        _passwordInputField.text = string.Empty;
    }

    private async void Login()
    {
        SetInteractable(false);
        try
        {
            string email = _emailInputField.text.Trim();
            string password = _passwordInputField.text.Trim();
            bool toggleValue = _autoLoginToggle.isOn;

            AuthResult result = await _auth.SignInWithEmailAndPasswordAsync(email, password);
            SetUseAutoLogin(toggleValue);

            InitInputFields();

            if (_auth.CurrentUser.IsEmailVerified) ChangeToTitlePanel();
            else ChangeToVerifyPanel();
        }
        catch (FirebaseException e)
        {
            Debug.Log($"UserLoginController : 로그인 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
        }
        SetInteractable(true);
    }

    private async void SetUseAutoLogin(bool toggleValue)
    {
        SetInteractable(false);

        try
        {
            await _userInfoRef.Value.Child(_auth.CurrentUser.UserId).Child("_useAutoLogin").SetValueAsync(toggleValue);

        }
        catch (FirebaseException e)
        {
            Debug.Log($"UserLoginController : 값 변경 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
        }
        
        SetInteractable(true);
    }

    private void Quit()
    {
        Application.Quit();
    }

    private void OnLoginButtonClicked() => Login();
    private void OnRegisterButtonClicked() => ChangeToRegisterPanel();
    private void OnQuitButtonClicked() => Quit();


    private void BindButtonEvents()
    {
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _registerButton.onClick.AddListener(OnRegisterButtonClicked);
        _quitButton.onClick.AddListener(OnQuitButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _registerButton.onClick.RemoveListener(OnRegisterButtonClicked);
        _quitButton.onClick.RemoveListener(OnQuitButtonClicked);
    }
}
