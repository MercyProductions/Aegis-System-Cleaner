using System.Windows.Controls;
using AegisCleaner.Components;
using AegisCleaner.ViewModels;

namespace AegisCleaner.Views;

public partial class SmartCleanupView : UserControl
{
    public SmartCleanupView()
    {
        InitializeComponent();
    }

    private async void CleanupSelectedClick(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is not SmartCleanupViewModel viewModel)
        {
            return;
        }

        var dialog = new ConfirmationDialog(
            "Confirm cleanup",
            "Selected files will be moved into the Aegis rollback vault and written to a manifest. Locked, unknown, and user-content files are skipped.");
        dialog.Owner = System.Windows.Window.GetWindow(this);
        if (dialog.ShowDialog() == true && viewModel.CleanupSelectedCommand.CanExecute(null))
        {
            await viewModel.CleanupSelectedCommand.ExecuteAsync(null);
        }
    }
}
