using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserRegisterController : MonoBehaviour
{
    [Header("Database Reference")]
    [SerializeField] private FirebaseReference _userInfoRef;

    [Header("Panels")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _registerPanel;

    [Header("Input Fields")]
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TMP_InputField _passwordConfirmInputField;
    [SerializeField] private TMP_InputField _nicknameInputField;

    [Header("Buttons")]
    [SerializeField] private Button _showPasswordButton;
    [SerializeField] private Button _showPasswordConfimButton;

    [SerializeField] private Button _nicknameCheckButton;

    [SerializeField] private Button _registerButton;
    [SerializeField] private Button _returnButton;

    private FirebaseAuth _auth;
    
    private bool _isNicknameValid;

    private void OnEnable()
    {
        BindButtonEvents();
        BindInputFieldEvents();
    }
    private void OnDisable()
    {
        UnbindButtonEvents();
        UnbindInputFieldEvents();
    }

    public void SetAuthentication(FirebaseAuth auth)
    {
        _auth = auth;
    }

    private void InitInputField()
    {
        _emailInputField.text = string.Empty;
        _passwordInputField.text = string.Empty;
        _passwordConfirmInputField.text = string.Empty;
        _nicknameInputField.text = string.Empty;
    }

    private void SetInteractable(bool isInteractable)
    {
        _nicknameCheckButton.interactable = isInteractable;
        _registerButton.interactable = isInteractable;
        _returnButton.interactable = isInteractable;
    }

    private void ReturnToLoginPanel()
    {
        _loginPanel.gameObject.SetActive(true);
        _registerPanel.gameObject.SetActive(false);

        _isNicknameValid = false;
        InitInputField();
    }

    private void ShowPassword(TMP_InputField inputField)
    {
        if (inputField.inputType == TMP_InputField.InputType.Password) inputField.inputType = TMP_InputField.InputType.Standard;
        else inputField.inputType = TMP_InputField.InputType.Password;

        inputField.Select();
    }

    private bool TryGetPassword(out string password)
    {
        password = _passwordInputField.text.Trim();
        string confirmedPassword = _passwordConfirmInputField.text.Trim();

        bool isPasswordSame = password == confirmedPassword;

        return isPasswordSame;
    }

    private async Task<bool> TryCheckNameDuplicated(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Debug.Log("UserRegisterController : 유효하지 않은 닉네임");
            return false;
        }

        try
        {
            DataSnapshot snapshot = await _userInfoRef.Value.GetValueAsync();

            foreach(DataSnapshot child in snapshot.Children)
            {
                if (name == (string)child.Child("_nickname").Value)
                {
                    Debug.Log("UserRegisterController : 중복된 닉네임");
                    return false;
                }
            }

            Debug.Log("UserRegisterController : 사용 가능한 닉네임");
            return true;
        }
        catch(FirebaseException e)
        {
            return false;
        }
    }

    private async Task SaveNameAsync(string name)
    {
        UserInfo userInfo = new 
            UserInfoBuilder(name)
            .SetUseAutoLogin(false)
            .Build();
        
        string json = JsonUtility.ToJson(userInfo);
        string userId = _auth.CurrentUser.UserId;

        await _userInfoRef.Value.Child(userId).SetRawJsonValueAsync(json);
    }

    private async void Register()
    {
        SetInteractable(false);
        string email = _emailInputField.text.Trim();
        string nickname = _nicknameInputField.text.Trim();

        if (!TryGetPassword(out string password))
        {
            Debug.Log("UserRegisterController : 비밀번호 불일치");
            SetInteractable(true);

            return;
        }

        if (!_isNicknameValid)
        {
            Debug.Log("UserRegisterController : 닉네임 유효성 검사 실패");
            SetInteractable(true);

            return;
        }

        try
        {
            AuthResult result = await _auth.CreateUserWithEmailAndPasswordAsync(email, password);
            await SaveNameAsync(nickname);
            Debug.Log("UserRegisterController : 회원가입 성공");
            ReturnToLoginPanel();
        }
        catch(FirebaseException e)
        {
            Debug.Log($"UserRegisterController : 회원가입 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
        }

        SetInteractable(true);        
    }

    private void OnShowPasswordButtonClicked() => ShowPassword(_passwordInputField);
    private void OnShowPasswordConfirmButtonClicked() => ShowPassword(_passwordConfirmInputField);
    private async void OnNicknameCheckButtonClicked()
    {
        SetInteractable(false);
        string nickname = _nicknameInputField.text.Trim();
        _isNicknameValid = await TryCheckNameDuplicated(nickname);
        SetInteractable(true);
    }
    private void OnRegisterButtonClicked() => Register();
    private void OnReturnButtonClicked() => ReturnToLoginPanel();

    private void BindInputFieldEvents()
    {
        _nicknameInputField.onValueChanged.AddListener((name) =>
        {
            _isNicknameValid = false;
        });
    }

    private void UnbindInputFieldEvents()
    {
        _nicknameInputField.onValueChanged.RemoveAllListeners();
    }

    private void BindButtonEvents()
    {
        _showPasswordButton.onClick.AddListener(OnShowPasswordButtonClicked);
        _showPasswordConfimButton.onClick.AddListener(OnShowPasswordConfirmButtonClicked);
        _nicknameCheckButton.onClick.AddListener(OnNicknameCheckButtonClicked);
        _registerButton.onClick.AddListener(OnRegisterButtonClicked);
        _returnButton.onClick.AddListener(OnReturnButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _showPasswordButton.onClick.RemoveListener(OnShowPasswordButtonClicked);
        _showPasswordConfimButton.onClick.RemoveListener(OnShowPasswordConfirmButtonClicked);
        _nicknameCheckButton.onClick.RemoveListener(OnNicknameCheckButtonClicked);
        _registerButton.onClick.RemoveListener(OnRegisterButtonClicked);
        _returnButton.onClick.RemoveListener(OnReturnButtonClicked);
    }
}
