using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameClientApp.Interfaces.Services;
using GameClientApp.Interfaces.Storage;
using GameClientApp.ViewModels.Base;

namespace GameClientApp.ViewModels.Login;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IUserStorage _userStorage;
    private readonly IWindowService _windowService;

    public event Action? OnGoToRegister;

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public LoginViewModel(IUserStorage userStorage, IWindowService windowService)
    {
        _userStorage = userStorage;
        _windowService = windowService;
    }

    [RelayCommand]
    private void Login()
    {
        var matchedUser = _userStorage.Authenticate(Username, Password);

        if (matchedUser is not null)
        {
            ErrorMessage = string.Empty;
            _windowService.SwitchToMainWindow(matchedUser);
        }
        else
        {
            ErrorMessage = "Incorrect username or password.";
        }
    }

    [RelayCommand]
    private void GoToRegister() => OnGoToRegister?.Invoke();
}