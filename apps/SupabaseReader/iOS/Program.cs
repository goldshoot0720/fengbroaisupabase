using Avalonia;
using Avalonia.iOS;
using Foundation;
using UIKit;

namespace SupabaseReader;

// Keep the NSObject registered with iOS concrete. The .NET 10 registrar
// otherwise attempts to instantiate the open generic Avalonia delegate.
[Register("FengbroReaderDelegate")]
public sealed class ReaderDelegate : UIApplicationDelegate
{
    public override UIWindow? Window { get; set; }

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        App.CreateBrowser = shell => new IosSite(shell);
        AppBuilder.Configure<App>().UseiOS().SetupWithoutStarting();
        var view = new AvaloniaView();
        var controller = new DefaultAvaloniaViewController { View = view };
        Window = new UIWindow { RootViewController = controller };
        view.InitWithController(controller);
        view.Content = new SiteView();
        Window.MakeKeyAndVisible();
        return true;
    }
}

public static class Program
{
    public static void Main(string[] args) =>
        UIApplication.Main(args, null, typeof(ReaderDelegate));
}
