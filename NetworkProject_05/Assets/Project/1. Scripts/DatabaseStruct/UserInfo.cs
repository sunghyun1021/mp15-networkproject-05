using System;
using UnityEngine;

[Serializable]
public struct UserInfo
{
    [SerializeField] private string _userId;
    [SerializeField] private string _nickname;

    public string UserId => _userId;
    public string Nickname => _nickname;

    public UserInfo(string userId, string nickname)
    {
        _userId = userId;
        _nickname = nickname;
    }
}
