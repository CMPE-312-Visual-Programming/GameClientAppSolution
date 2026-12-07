using System;
using CommunityToolkit.Mvvm.Input;
using GameClientApp.Interfaces.Services;
using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Login;
using GameClientApp.ViewModels.Product;

namespace GameClientApp.ViewModels.Menu.UserTopMenu;

public partial class DeveloperTopMenuViewModel:ViewModelBase
{
    
    public event Action? OnAddGameRequested;
    public event Action? OnListGameRequested;

    [RelayCommand]
    private void OpenAddGame() => OnAddGameRequested?.Invoke();

    [RelayCommand]
    private void OpenListGame() => OnListGameRequested?.Invoke();
    
   
    
}