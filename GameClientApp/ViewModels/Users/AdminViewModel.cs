using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Menu.UserTopMenu;

namespace GameClientApp.ViewModels.Users;

public class AdminViewModel : ViewModelBase
{
    public override ViewModelBase? TopMenu { get; }
    
    public AdminViewModel(AdminTopMenuViewModel adminTopMenuVM)
    {
        TopMenu = adminTopMenuVM;
    }
}