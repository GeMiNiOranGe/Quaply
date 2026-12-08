using Quaply.Ui.ViewModels.Base;

namespace Quaply.Ui.Interfaces;

public interface INavigator
{
    bool CanGoBack { get; }

    bool CanGoForward { get; }

    Task NavigateToAsync<TViewModel>()
        where TViewModel : ViewModel;

    Task NavigateToAsync<TViewModel, TParameter>(TParameter parameter)
        where TViewModel : ViewModel, INavigationAware<TParameter>;

    Task PushAsync<TViewModel>()
        where TViewModel : ViewModel;

    Task PushAsync<TViewModel, TParameter>(TParameter parameter)
        where TViewModel : ViewModel, INavigationAware<TParameter>;

    Task ReplaceAsync<TViewModel>()
        where TViewModel : ViewModel;

    Task PopToAsync(int index);

    Task GoBackAsync();

    Task GoForwardAsync();
}
