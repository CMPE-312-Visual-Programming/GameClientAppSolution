using GameClientApp.ViewModels.Base;
using GameClientApp.ViewModels.Menu.UserTopMenu;

namespace GameClientApp.ViewModels.Users;

public class ClientViewModel : ViewModelBase
{
    public override ViewModelBase? TopMenu { get; }
    
    public ClientViewModel(ClientTopMenuViewModel clientTopMenuVM)
    {
        TopMenu = clientTopMenuVM;
    }
}