using System.Windows;
using Sasd.LanguageLearning.App.ViewModels;

namespace Sasd.LanguageLearning.App;

/// <summary>
/// Main application window.
/// </summary>
/// <remarks>
/// The code-behind stays intentionally small. Business logic belongs to the Application layer
/// and UI state belongs to the ViewModel.
/// </remarks>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    /// <summary>
    /// Creates the main window and wires the ViewModel.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = AppBootstrapper.CreateMainWindowViewModel();
        DataContext = _viewModel;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.InitializeAsync();
    }
}
