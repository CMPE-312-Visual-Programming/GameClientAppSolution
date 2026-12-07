using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Menu.UserTopMenu;
using GameClientApp.ViewModels.Product;

namespace GameClientApp.ViewModels.Users;

public partial class DeveloperViewModel : ViewModelBase
{
    private readonly AddGameViewModel _addGameVM;
    private readonly ListGameViewModel _listGameVM;
    
    public override ViewModelBase? TopMenu { get; }
    
    [ObservableProperty]
    private ViewModelBase _currentView;
    
    public DeveloperViewModel(AddGameViewModel addGameVM, ListGameViewModel listGameVM, DeveloperTopMenuViewModel developerTopMenuVM)
    {
        _addGameVM = addGameVM;
        _listGameVM = listGameVM;
        TopMenu = developerTopMenuVM;
        
        developerTopMenuVM.OnAddGameRequested += () => CurrentView = _addGameVM;
        developerTopMenuVM.OnListGameRequested += () => CurrentView = _listGameVM;
        
        _addGameVM.OnAddGame += () => CurrentView = _listGameVM;
        _listGameVM.OnRefreshListGame += () => CurrentView = _listGameVM;

        _currentView = _listGameVM;
    }

    [RelayCommand]
    private void ShowAddGame() => CurrentView = _addGameVM;

    [RelayCommand]
    private void ShowListGame() => CurrentView = _listGameVM;
    
}