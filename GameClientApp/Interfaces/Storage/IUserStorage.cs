using GameClientApp.Enums;
using GameClientApp.Interfaces.Login;

namespace GameClientApp.Interfaces.Storage;

public interface IUserStorage
{
        IUserLoginControl? Authenticate(string username, string password);
        bool TryRegister(string username, string password, RegistrableRole role, out string error);
}