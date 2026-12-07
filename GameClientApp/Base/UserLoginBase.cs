using System;
using GameClientApp.Data.Users;
using GameClientApp.Interfaces.Login;

namespace GameClientApp.Base;

public abstract class UserLoginBase(UserCredentials credentials) : IUserLoginControl
{
    protected readonly UserCredentials Credentials = credentials;

    protected abstract string RoleTitle { get; }
    
    public Guid UserId => Credentials.userID;

    public string DisplayName => $"{RoleTitle}: {Credentials.Username}";

    public virtual bool CheckLogin(string username, string password)
        => Credentials.Username == username && Credentials.Password == password;

    public bool MatchesUsername(string username)
        => Credentials.Username.Equals(username, StringComparison.OrdinalIgnoreCase);
}