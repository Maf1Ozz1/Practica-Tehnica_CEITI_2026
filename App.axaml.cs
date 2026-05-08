using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ScoalaApp.Services;
using ScoalaApp.Views;

namespace ScoalaApp;

public class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // 1. Start cu SplashScreen
            var splash = new SplashWindow();
            desktop.MainWindow = splash;

            // 2. Dupa 3 secunde → deschide Login
            splash.SplashCompleted += () =>
            {
                var login = new LoginWindow();
                desktop.MainWindow = login;
                login.Show();
                splash.Close();

                // 3. Dupa login reusit → deschide Main
                login.LoginSuccessful += (username, role) =>
                {
                    var main = new MainWindow(username, role);
                    desktop.MainWindow = main;
                    main.Show();
                    login.Close();
                };
            };

            splash.Show();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
