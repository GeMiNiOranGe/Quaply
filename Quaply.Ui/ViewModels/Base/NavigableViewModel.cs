using Quaply.Ui.Interfaces;

namespace Quaply.Ui.ViewModels.Base;

public abstract class NavigableViewModel(INavigator navigator)
    : NavigableViewModel<INavigator>(navigator);
