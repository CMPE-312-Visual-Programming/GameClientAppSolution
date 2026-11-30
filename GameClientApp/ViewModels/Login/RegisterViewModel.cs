using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameClientApp.Enums;
using GameClientApp.Interfaces.Storage;
using GameClientApp.ViewModels.Base;

namespace GameClientApp.ViewModels.Login;

public partial class RegisterViewModel : ViewModelBase
{
    private readonly IUserStorage _userStorage;
    public event Action? OnGoToLogin;

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private RegistrableRole _selectedRole = RegistrableRole.User;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public RegistrableRole[] AvailableRoles { get; } = Enum.GetValues<RegistrableRole>();

    public RegisterViewModel(IUserStorage userStorage)
    {
        _userStorage = userStorage;
    }

    [RelayCommand]
    private void Register()
    {
        if (_userStorage.TryRegister(Username, Password, SelectedRole, out var error))
        {
            Username = string.Empty;
            Password = string.Empty;
            ErrorMessage = string.Empty;
            OnGoToLogin?.Invoke();
        }
        else
        {
            ErrorMessage = error;
        }
    }

    [RelayCommand]
    private void BackToLogin()
    {
        ErrorMessage = string.Empty;
        OnGoToLogin?.Invoke();
    }
}