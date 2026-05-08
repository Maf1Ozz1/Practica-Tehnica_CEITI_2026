using System;
using Avalonia.Controls;
using ScoalaApp.ViewModels;

namespace ScoalaApp.Views;

public partial class LoginWindow : Window
{
    public event Action<string, string>? LoginSuccessful;

    public LoginWindow()
    {
        InitializeComponent();

        var vm = new LoginViewModel();
        vm.LoginSuccess += (username, role) => LoginSuccessful?.Invoke(username, role);
        DataContext = vm;
    }
}
