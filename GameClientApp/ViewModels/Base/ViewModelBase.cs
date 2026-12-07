using CommunityToolkit.Mvvm.ComponentModel;

namespace GameClientApp.ViewModels.Base;

public abstract class ViewModelBase : ObservableObject
{
    public virtual ViewModelBase? TopMenu => null;
}