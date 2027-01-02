using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System;
using System.Threading.Tasks;
using UnityEngine;

public class AuthenticationProvider : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _verifyPanel;
    [SerializeField] private GameObject _titlePanel;

    [Header("Database References")]
    [SerializeField] private FirebaseReference _userInfoRef;

    [Header("Panel Controllers")]
    [SerializeField] private UserLoginController _userLogin;
    [SerializeField] private UserRegisterController _userRegister;
    [SerializeField] private UserVerifyController _userVerify;
    [SerializeField] private TitlePanelController _title;

    private FirebaseAuth _auth;

    private async void Start()
    {
        await InitFirebaseAsync();
        bool useAutoLogin = await TryAutoLogin();

        ProvideAuthentication();

        if (!useAutoLogin && !LoginChecker.IsLoggedIn)
        {
            _auth.SignOut();
            _loginPanel.SetActive(true);
        }
        else
        {
            if (_auth.CurrentUser.IsEmailVerified)
            {
                _titlePanel.SetActive(true);
                return;
            }
            _verifyPanel.SetActive(true);
        }
    } 

    private void ProvideAuthentication()
    {
        _userLogin.SetAuthentication(_auth);
        _userRegister.SetAuthentication(_auth);
        _userVerify.SetAuthentication(_auth);
        _title.SetAuthentication(_auth);
    }

    private async Task InitFirebaseAsync()
    {
        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                return;
            }
        }
        catch (FirebaseException e)
        {
            Debug.Log($"UserRegisterController : 파이어베이스 초기화 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
        }

        _auth = FirebaseAuth.DefaultInstance;
    }

    private async Task<bool> TryAutoLogin()
    {
        try
        {
            DataSnapshot snapshot = await _userInfoRef.Value.Child(_auth.CurrentUser.UserId).GetValueAsync();
            if (snapshot == null) return false;
            UserInfo userInfo = JsonUtility.FromJson<UserInfo>(snapshot.GetRawJsonValue());
            return userInfo.UserAutoLogin;
        }
        catch(FirebaseException e)
        {
            Debug.Log($"AuthenticationiProvider : 값 반환 실패 - {(AuthError)e.ErrorCode} / {e.Message}");
            return false;
        }catch(Exception e)
        {
            Debug.Log($"AuthenticationiProvider : 값 반환 실패 - {e.Message}");
            return false;
        }
    }
}
