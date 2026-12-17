using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace SupabaseReader;

public class App : Application
{
    public static Func<SiteView, Control> CreateBrowser { get; set; } = null!;

    public override void Initialize()
    {
        Name = "鋒兄 Supabase";
        RequestedThemeVariant = ThemeVariant.Light;
        Styles.Add(new FluentTheme());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
            desktop.MainWindow = new Window
            {
                Title = "鋒兄 Supabase",
                Width = 1280, Height = 840, MinWidth = 360, MinHeight = 480,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = new SiteView()
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime mobile)
        {
            mobile.MainView = new SiteView();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
