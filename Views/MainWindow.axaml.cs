using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using ScoalaApp.ViewModels;

namespace ScoalaApp.Views;

public partial class MainWindow : Window
{
    public MainWindow(string username, string role)
    {
        InitializeComponent();
        DataContext = new MainViewModel(username, role);
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel("admin", "Admin");
    }

    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private void MinimizeBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => WindowState = WindowState.Minimized;

    private void MaximizeBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void CloseBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => Close();
}
