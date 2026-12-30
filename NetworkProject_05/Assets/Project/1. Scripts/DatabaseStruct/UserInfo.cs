using System;
using UnityEngine;

[Serializable]
public struct UserInfo
{
    [SerializeField] private string _nickname;
    [SerializeField] private bool _useAutoLogin;

    public string Nickname => _nickname;
    public bool UserAutoLogin => _useAutoLogin;

    public UserInfo(string nickName, bool useAutoLogin)
    {
        _nickname = nickName;
        _useAutoLogin = useAutoLogin;
    }
}
