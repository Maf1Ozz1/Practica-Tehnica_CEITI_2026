using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace ScoalaApp.Views;

public partial class SplashWindow : Window
{
    public event Action? SplashCompleted;

    private static readonly string[] LoadMessages =
    {
        "Se initializeaza aplicatia...",
        "Se conecteaza la baza de date...",
        "Se incarca modulele...",
        "Se verifica securitatea...",
        "Gata!"
    };

    public SplashWindow()
    {
        InitializeComponent();
        _ = RunSplashSequenceAsync();
    }

    private async Task RunSplashSequenceAsync()
    {
        // Asteapta sa fie vizibil fereastra
        await Task.Delay(200);

        // Animeaza bara de incarcare
        for (int i = 0; i < LoadMessages.Length; i++)
        {
            double progress = (double)(i + 1) / LoadMessages.Length;

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                LoadText.Text = LoadMessages[i];
                AnimateLoadBar(progress * 280);
            });

            await Task.Delay(i == LoadMessages.Length - 1 ? 400 : 500);
        }

        await Task.Delay(300);

        // Fade out fereastra
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            await FadeOutWindow();
            SplashCompleted?.Invoke();
        });
    }

    private void AnimateLoadBar(double targetWidth)
    {
        var animation = new Animation
        {
            Duration      = TimeSpan.FromMilliseconds(400),
            FillMode      = FillMode.Forward,
            Easing        = new CubicEaseOut(),
        };

        var keyFrame = new KeyFrame { Cue = new Cue(1.0) };
        keyFrame.Setters.Add(new Setter(WidthProperty, targetWidth));
        animation.Children.Add(keyFrame);

        animation.RunAsync(LoadBar);
    }

    private async Task FadeOutWindow()
    {
        var animation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(500),
            FillMode = FillMode.Forward,
            Easing   = new CubicEaseIn()
        };

        var kf = new KeyFrame { Cue = new Cue(1.0) };
        kf.Setters.Add(new Setter(OpacityProperty, 0.0));
        animation.Children.Add(kf);

        await animation.RunAsync(this);
    }
}
