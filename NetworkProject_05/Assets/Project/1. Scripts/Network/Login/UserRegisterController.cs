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

    [Header("Caution Messages")]
    [SerializeField] private TextMeshProUGUI _emailCautionText;
    [SerializeField] private TextMeshProUGUI _weakPasswordCautionText;
    [SerializeField] private TextMeshProUGUI _passwordUnmatchedCautionText;
    [SerializeField] private TextMeshProUGUI _nicknameInputCautionText;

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

        _passwordUnmatchedCautionText.text = string.Empty;
        _nicknameInputCautionText.text = string.Empty;
        _emailCautionText.text = string.Empty;
        _weakPasswordCautionText.text = string.Empty;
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
        _passwordUnmatchedCautionText.text = isPasswordSame ? string.Empty : "비밀번호가 일치하지 않습니다";
        _passwordUnmatchedCautionText.color = isPasswordSame ? Color.blue : Color.red;

        return isPasswordSame;
    }

    private async Task<bool> TryCheckNameDuplicated(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Debug.Log("UserRegisterController : 유효하지 않은 닉네임");
            _nicknameInputCautionText.text = "유효하지 않은 닉네임입니다!";
            _nicknameInputCautionText.color = Color.red;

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
                    _nicknameInputCautionText.text = "중복된 닉네임입니다!";
                    _nicknameInputCautionText.color = Color.red;
                    return false;
                }
            }

            Debug.Log("UserRegisterController : 사용 가능한 닉네임");
            _nicknameInputCautionText.text = "사용 가능한 닉네임입니다.";
            _nicknameInputCautionText.color = Color.blue;
            _nicknameCheckButton.interactable = false;
            return true;
        }
        catch(FirebaseException e)
        {
            Debug.Log($"UserRegistorController : 닉네임 확인 실패 {(AuthError)e.ErrorCode} / {e.Message}");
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

        bool isPasswordMatched = TryGetPassword(out string password);

        _weakPasswordCautionText.text = string.Empty;
        _emailCautionText.text = string.Empty;

        if (!isPasswordMatched)
        {
            Debug.Log("UserRegisterController : 비밀번호 불일치");
            _passwordUnmatchedCautionText.text = "비밀번호가 일치하지 않습니다!";
            _passwordUnmatchedCautionText.color = Color.red;
        }

        if (!_isNicknameValid)
        {
            Debug.Log("UserRegisterController : 닉네임 유효성 검사 실패");
            _nicknameInputCautionText.text = "닉네임을 검사해주세요!";
            _nicknameInputCautionText.color = Color.red;
        }

        if(!isPasswordMatched || !_isNicknameValid)
        {
            SetInteractable(true);
            return;
        }

        try
        {
            AuthResult result = await _auth.CreateUserWithEmailAndPasswordAsync(email, password);
            await SaveNameAsync(nickname);
            Debug.Log("UserRegisterController : Reigster is Successed");
            ReturnToLoginPanel();
        }
        catch(FirebaseException e)
        {
            Debug.Log($"UserRegisterController : Fail to register - {(AuthError)e.ErrorCode} / {e.Message}");
            if((AuthError)e.ErrorCode == AuthError.WeakPassword)
            {
                _weakPasswordCautionText.text = "비밀번호를 더 강력하게 설정하세요";
                _weakPasswordCautionText.color = Color.red;
            }

            if((AuthError)e.ErrorCode == AuthError.EmailAlreadyInUse)
            {
                _emailCautionText.text = "이미 등록된 이메일 입니다";
                _emailCautionText.color= Color.red;
            }
            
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
            _nicknameInputCautionText.text = "닉네임을 검사해주세요!";
            _nicknameInputCautionText.color = Color.red;
            _nicknameCheckButton.interactable = true;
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
