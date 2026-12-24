using Microsoft.AspNetCore.Components.WebView.Maui;

namespace GamePlatform.Android;

public sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var ground = Color.FromArgb("#4B1180");
        var view = new BlazorWebView { HostPage = "wwwroot/index.html", BackgroundColor = ground };
        view.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(GamePlatform.UI.Shell) });

        var page = new ContentPage { Content = view, BackgroundColor = ground };
        page.Loaded += (_, _) => DeviceDisplay.Current.KeepScreenOn = true;
        return new Window(page) { Title = "Tambola" };
    }
}
