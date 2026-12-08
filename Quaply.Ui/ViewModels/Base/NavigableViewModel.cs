using CommunityToolkit.Mvvm.Input;
using Quaply.Ui.Interfaces;

namespace Quaply.Ui.ViewModels.Base;

public abstract partial class NavigableViewModel(INavigator navigator)
    : ViewModel
{
    private readonly INavigator _navigator = navigator;

    protected INavigator Navigator => _navigator;

    private bool CanGoBack => Navigator.CanGoBack;

    private bool CanGoForward => Navigator.CanGoForward;

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private async Task GoBackAsync()
    {
        await Navigator.GoBackAsync();
    }

    [RelayCommand(CanExecute = nameof(CanGoForward))]
    private async Task GoForwardAsync()
    {
        await Navigator.GoForwardAsync();
    }
}
