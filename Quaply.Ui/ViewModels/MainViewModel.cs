using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Quaply.Ui.Interfaces;
using Quaply.Ui.ViewModels.Base;

namespace Quaply.Ui.ViewModels;

public partial class MainViewModel : NavigableViewModel, IDisposable
{
    private readonly IHostNavigator _hostNavigator;

    public MainViewModel(IHostNavigator hostNavigator)
        : base(hostNavigator)
    {
        _hostNavigator = hostNavigator;

        if (_hostNavigator is INotifyPropertyChanged notifier)
        {
            notifier.PropertyChanged += OnNavigatorPropertyChanged;
        }
    }

    public ViewModel? CurrentViewModel => _hostNavigator.Current;

    public bool IsProfileSelected => CurrentViewModel is ProfileIndexViewModel;

    public bool IsWorkExperienceSelected =>
        CurrentViewModel is WorkExperienceIndexViewModel;

    public void Dispose()
    {
        if (_hostNavigator is INotifyPropertyChanged notifier)
        {
            notifier.PropertyChanged -= OnNavigatorPropertyChanged;
        }

        GC.SuppressFinalize(this);
    }

    [RelayCommand(CanExecute = nameof(CanNavigateToProfile))]
    private Task NavigateToProfileAsync()
    {
        return _hostNavigator.NavigateToAsync<ProfileIndexViewModel>();
    }

    private bool CanNavigateToProfile()
    {
        return _hostNavigator.Current is not ProfileIndexViewModel;
    }

    [RelayCommand(CanExecute = nameof(CanNavigateToWorkExperience))]
    private Task NavigateToWorkExperienceAsync()
    {
        return _hostNavigator.NavigateToAsync<WorkExperienceIndexViewModel>();
    }

    private bool CanNavigateToWorkExperience()
    {
        return _hostNavigator.Current is not WorkExperienceIndexViewModel;
    }

    private void OnNavigatorPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e
    )
    {
        if (e.PropertyName != nameof(IHostNavigator.Current))
        {
            return;
        }

        OnPropertyChanged(nameof(CurrentViewModel));
        OnPropertyChanged(nameof(IsProfileSelected));
        OnPropertyChanged(nameof(IsWorkExperienceSelected));

        // Notify WPF that CanExecute() needs to be re-evaluated immediately.
        NavigateToProfileCommand.NotifyCanExecuteChanged();
        NavigateToWorkExperienceCommand.NotifyCanExecuteChanged();
    }
}
