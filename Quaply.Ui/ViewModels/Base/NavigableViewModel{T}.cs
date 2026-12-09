using CommunityToolkit.Mvvm.Input;
using Quaply.Ui.Interfaces;

namespace Quaply.Ui.ViewModels.Base;

public abstract partial class NavigableViewModel<TNavigator>(
    TNavigator navigator
) : ViewModel
    where TNavigator : INavigator
{
    protected TNavigator Navigator => navigator;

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
