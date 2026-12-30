using UnityEngine;

public class UserInfoBuilder
{
    private string _nickname;
    private bool _useAutoLogin;

    public UserInfoBuilder(string nickname)
    {
        _nickname = nickname;
    }

    public UserInfoBuilder SetUseAutoLogin(bool useAutoLogin)
    {
        _useAutoLogin = useAutoLogin;
        return this;
    }

    public UserInfo Build()
    {
        UserInfo userInfo = new UserInfo(_nickname, _useAutoLogin);
        return userInfo;
    }
}
