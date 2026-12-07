using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Menu.UserTopMenu;

namespace GameClientApp.ViewModels.Users;

public class SuperAdminViewModel : ViewModelBase
{
    public override ViewModelBase? TopMenu { get; }
    
    public SuperAdminViewModel(SuperAdminTopMenuViewModel superadminTopMenuVM)
    {
        TopMenu = superadminTopMenuVM;
    }
}