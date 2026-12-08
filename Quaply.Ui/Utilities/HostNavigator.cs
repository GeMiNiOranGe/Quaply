using Quaply.Ui.Interfaces;
using Quaply.Ui.ViewModels.Base;

namespace Quaply.Ui.Utilities;

public class HostNavigator(IViewModelFactory viewModelFactory)
    : ViewModel,
        IHostNavigator
{
    private sealed class NavigationEntry
    {
        public required Func<Task> ActivateAsync { get; init; }
        public string Title { get; set; } = string.Empty;
    }

    private readonly IViewModelFactory _viewModelFactory = viewModelFactory;
    private ViewModel? _current;

    // root ... current
    private readonly List<NavigationEntry> _history = [];

    private readonly Stack<NavigationEntry> _forwardHistory = new();

    public ViewModel? Current
    {
        get => _current;
        private set
        {
            _current = value;
            OnPropertyChanged();
        }
    }

    public bool CanGoBack => _history.Count > 1;

    public bool CanGoForward => _forwardHistory.Count > 0;

    public async Task NavigateToAsync<TViewModel>()
        where TViewModel : ViewModel
    {
        _history.Clear();
        _forwardHistory.Clear();
        await PushAndActivateAsync(CreateEntry<TViewModel>());
    }

    public async Task NavigateToAsync<TViewModel, TParameter>(
        TParameter parameter
    )
        where TViewModel : ViewModel, INavigationAware<TParameter>
    {
        _history.Clear();
        _forwardHistory.Clear();
        await PushAndActivateAsync(
            CreateEntry<TViewModel, TParameter>(parameter)
        );
    }

    public async Task PushAsync<TViewModel>()
        where TViewModel : ViewModel
    {
        _forwardHistory.Clear();
        await PushAndActivateAsync(CreateEntry<TViewModel>());
    }

    public async Task PushAsync<TViewModel, TParameter>(TParameter parameter)
        where TViewModel : ViewModel, INavigationAware<TParameter>
    {
        _forwardHistory.Clear();
        await PushAndActivateAsync(
            CreateEntry<TViewModel, TParameter>(parameter)
        );
    }

    public async Task ReplaceAsync<TViewModel>()
        where TViewModel : ViewModel
    {
        if (_history.Count > 0)
        {
            _history.RemoveAt(_history.Count - 1);
        }

        await PushAndActivateAsync(CreateEntry<TViewModel>());
    }

    public async Task PopToAsync(int index)
    {
        int currentIndex = _history.Count - 1;

        if (index < 0 || index >= currentIndex)
        {
            return;
        }

        // Top first, so GoForward restores them in the original order.
        for (int i = currentIndex; i > index; i--)
        {
            _forwardHistory.Push(_history[i]);
            _history.RemoveAt(i);
        }

        NotifyCanNavigateChanged();
        NavigationEntry targetEntry = _history[index];
        await targetEntry.ActivateAsync();
    }

    public Task GoBackAsync()
    {
        // The current entry is at the top of the stack (Count - 1),
        // so the previous entry is at Count - 2.
        return PopToAsync(_history.Count - 2);
    }

    public async Task GoForwardAsync()
    {
        if (_forwardHistory.Count == 0)
        {
            return;
        }

        NavigationEntry entry = _forwardHistory.Pop();
        _history.Add(entry);
        NotifyCanNavigateChanged();
        await entry.ActivateAsync();
    }

    // Stack is updated BEFORE the ViewModel is created, so commands and
    // Breadcrumbs read the correct state on first bind.
    private async Task PushAndActivateAsync(NavigationEntry entry)
    {
        _history.Add(entry);
        NotifyCanNavigateChanged();
        await entry.ActivateAsync();
    }

    private NavigationEntry CreateEntry<TViewModel>()
        where TViewModel : ViewModel
    {
        static Task InvokeOnNavigatedToAsync(ViewModel viewModel)
        {
            return viewModel is INavigationAware navigationAware
                ? navigationAware.OnNavigatedToAsync()
                : Task.CompletedTask;
        }

        return new()
        {
            ActivateAsync = () =>
                ActivateViewModelAsync(
                    typeof(TViewModel),
                    InvokeOnNavigatedToAsync
                ),
        };
    }

    private NavigationEntry CreateEntry<TViewModel, TParameter>(
        TParameter parameter
    )
        where TViewModel : ViewModel, INavigationAware<TParameter>
    {
        Task InvokeOnNavigatedToAsync(ViewModel viewModel)
        {
            return ((INavigationAware<TParameter>)viewModel).OnNavigatedToAsync(
                parameter
            );
        }

        return new()
        {
            // The constraint guarantees the cast; parameter is captured so
            // GoBack/GoForward re-activate the entry with the same value.
            ActivateAsync = () =>
                ActivateViewModelAsync(
                    typeof(TViewModel),
                    InvokeOnNavigatedToAsync
                ),
        };
    }

    private async Task ActivateViewModelAsync(
        Type viewModelType,
        Func<ViewModel, Task> onNavigatedToAsync
    )
    {
        await NotifyNavigatedFromAsync();

        ViewModel viewModel = _viewModelFactory.Create(viewModelType);
        Current = viewModel;

        await onNavigatedToAsync(viewModel);
    }

    private async Task NotifyNavigatedFromAsync()
    {
        if (Current is INavigationAware navigationAware)
        {
            await navigationAware.OnNavigatedFromAsync();
        }
    }

    private void NotifyCanNavigateChanged()
    {
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoForward));
    }
}
