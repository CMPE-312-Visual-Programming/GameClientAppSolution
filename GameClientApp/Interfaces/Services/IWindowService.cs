using GameClientApp.Interfaces.Login;

namespace GameClientApp.Interfaces.Services;

public interface IWindowService
{
    void SwitchToMainWindow(IUserLoginControl loggedInUser);
    void SwitchToLoginWindow();
}