using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Quaply.Ui.Interfaces;
using Quaply.Ui.ViewModels.Base;

namespace Quaply.Ui.ViewModels;

public partial class MainViewModel
    : NavigableViewModel<IHostNavigator>,
        IDisposable
{
    public MainViewModel(IHostNavigator hostNavigator)
        : base(hostNavigator)
    {
        if (Navigator is INotifyPropertyChanged notifier)
        {
            notifier.PropertyChanged += OnNavigatorPropertyChanged;
        }
    }

    public ViewModel? CurrentViewModel => Navigator.Current;

    public bool IsProfileSelected => CurrentViewModel is ProfileIndexViewModel;

    public bool IsWorkExperienceSelected =>
        CurrentViewModel is WorkExperienceIndexViewModel;

    public void Dispose()
    {
        if (Navigator is INotifyPropertyChanged notifier)
        {
            notifier.PropertyChanged -= OnNavigatorPropertyChanged;
        }

        GC.SuppressFinalize(this);
    }

    [RelayCommand(CanExecute = nameof(CanNavigateToProfile))]
    private Task NavigateToProfileAsync()
    {
        return Navigator.NavigateToAsync<ProfileIndexViewModel>();
    }

    private bool CanNavigateToProfile()
    {
        return Navigator.Current is not ProfileIndexViewModel;
    }

    [RelayCommand(CanExecute = nameof(CanNavigateToWorkExperience))]
    private Task NavigateToWorkExperienceAsync()
    {
        return Navigator.NavigateToAsync<WorkExperienceIndexViewModel>();
    }

    private bool CanNavigateToWorkExperience()
    {
        return Navigator.Current is not WorkExperienceIndexViewModel;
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
