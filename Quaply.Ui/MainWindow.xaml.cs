using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Quaply.Ui;

/// <summary>
/// The application's main window.
/// </summary>
public partial class MainWindow : FluentWindow
{
    public MainWindow(IContentDialogService contentDialogService)
    {
        InitializeComponent();
        contentDialogService.SetDialogHost(rootContentDialogPresenter);
    }
}
