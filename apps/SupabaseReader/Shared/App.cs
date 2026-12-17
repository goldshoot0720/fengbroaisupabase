using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace SupabaseReader;

public class App : Application
{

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
                Width = 820, Height = 740, MinWidth = 360, MinHeight = 480,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = new ReaderView()
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime mobile)
        {
            mobile.MainView = new ReaderView();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
