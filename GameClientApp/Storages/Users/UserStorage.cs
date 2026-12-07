using System;
using System.Collections.Generic;
using System.Linq;
using GameClientApp.Data.Users;
using GameClientApp.Enums;
using GameClientApp.Interfaces.Login;
using GameClientApp.Interfaces.Storage;
using GameClientApp.Models.Users;

namespace GameClientApp.Storages.Users;

public class UserStorage: IUserStorage
{
    private readonly List<IUserLoginControl> _users =
    [
        new SuperAdmin()
    ];

    public IUserLoginControl? Authenticate(string username, string password)
    {
        return _users.FirstOrDefault(u => u.CheckLogin(username, password));
    }

    public bool TryRegister(string username, string password, RegistrableRole role, out string error)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            error = "Username and password cannot be empty.";
            return false;
        }

        if (_users.Any(u => u.MatchesUsername(username)))
        {
            error = "This username is already taken.";
            return false;
        }

        var credentials = new UserCredentials(Guid.CreateVersion7(), username, password);

        IUserLoginControl newUser = role switch
        {
            RegistrableRole.Admin     => new Admin(credentials),
            RegistrableRole.Developer => new Developer(credentials),
            RegistrableRole.User      => new Client(credentials),
            _                         => throw new ArgumentOutOfRangeException(nameof(role))
        };

        _users.Add(newUser);
        error = string.Empty;
        return true;
    }
}