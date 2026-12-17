using Avalonia;
using Avalonia.iOS;
using CoreGraphics;
using Foundation;
using UIKit;
using WebKit;

namespace SupabaseReader;

[Register("FengbroReaderDelegate")]
public sealed class ReaderDelegate : UIApplicationDelegate
{
    public override UISceneConfiguration GetConfiguration(UIApplication application,
        UISceneSession connectingSceneSession, UISceneConnectionOptions options)
        => new UISceneConfiguration("Reader", connectingSceneSession.Role)
            { DelegateType = typeof(ReaderScene) };
}

[Register("FengbroSceneDelegate")]
public sealed class ReaderScene : UIWindowSceneDelegate
{
    public override UIWindow? Window { get; set; }

    public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        if (scene is not UIWindowScene windowScene) return;
        Window = new UIWindow(windowScene) { RootViewController = new SiteController() };
        Window.MakeKeyAndVisible();
        Console.WriteLine("Reader scene connected");
    }
}

// Keep WKWebView in UIKit's view hierarchy so media, keyboard and touch
// handling do not depend on the GPU surface used by Avalonia.
public sealed class SiteController : UIViewController
{
    private readonly WKWebView web = new(CGRect.Empty, new WKWebViewConfiguration
        { AllowsInlineMediaPlayback = true }) { AllowsBackForwardNavigationGestures = true };
    private readonly UIButton toggle = UIButton.FromType(UIButtonType.System);
    private readonly UIButton back = UIButton.FromType(UIButtonType.System);
    private readonly UIButton refresh = UIButton.FromType(UIButtonType.System);
    private readonly UILabel status = new() { Font = UIFont.SystemFontOfSize(12), TextColor = UIColor.DarkGray };
    private DefaultAvaloniaViewController? reader;
    private Observer? observer;

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();
        var root = View!;
        root.BackgroundColor = UIColor.FromRGB(240,245,240);
        var bar = new UIStackView([back, refresh, status, toggle])
            { Axis = UILayoutConstraintAxis.Horizontal, Spacing = 10, TranslatesAutoresizingMaskIntoConstraints = false };
        web.TranslatesAutoresizingMaskIntoConstraints = false;
        root.AddSubview(web);
        root.AddSubview(bar);
        var safe = root.SafeAreaLayoutGuide;
        NSLayoutConstraint.ActivateConstraints([
            bar.LeadingAnchor.ConstraintEqualTo(safe.LeadingAnchor, 10),
            bar.TrailingAnchor.ConstraintEqualTo(safe.TrailingAnchor, -10),
            bar.BottomAnchor.ConstraintEqualTo(safe.BottomAnchor),
            bar.HeightAnchor.ConstraintEqualTo(44),
            web.TopAnchor.ConstraintEqualTo(safe.TopAnchor),
            web.LeadingAnchor.ConstraintEqualTo(safe.LeadingAnchor),
            web.TrailingAnchor.ConstraintEqualTo(safe.TrailingAnchor),
            web.BottomAnchor.ConstraintEqualTo(bar.TopAnchor)
        ]);
        foreach (var button in new[] { back, refresh, toggle })
        {
            button.TintColor = UIColor.FromRGB(17,103,70);
            button.TitleLabel!.Font = UIFont.SystemFontOfSize(14);
            button.SetContentCompressionResistancePriority(1000, UILayoutConstraintAxis.Horizontal);
        }
        back.SetTitle("返回", UIControlState.Normal);
        refresh.SetTitle("重整", UIControlState.Normal);
        toggle.SetTitle("唯讀模式", UIControlState.Normal);
        back.TouchUpInside += (_, _) => { if (web.CanGoBack) web.GoBack(); else Home(); };
        refresh.TouchUpInside += (_, _) => { if (web.Url == null) Home(); else web.Reload(); };
        toggle.TouchUpInside += (_, _) => ToggleReader();
        status.Text = "載入中…";
        observer = new Observer(status);
        web.NavigationDelegate = observer;
        Home();
    }

    private void Home() => web.LoadRequest(new NSUrlRequest(new NSUrl(SiteView.Start.AbsoluteUri)));

    private void ToggleReader()
    {
        if (reader == null)
        {
            AppBuilder.Configure<App>().UseiOS().SetupWithoutStarting();
            var view = new AvaloniaView { TranslatesAutoresizingMaskIntoConstraints = false };
            reader = new DefaultAvaloniaViewController { View = view };
            AddChildViewController(reader);
            View!.AddSubview(view);
            NSLayoutConstraint.ActivateConstraints([
                view.TopAnchor.ConstraintEqualTo(web.TopAnchor), view.BottomAnchor.ConstraintEqualTo(web.BottomAnchor),
                view.LeadingAnchor.ConstraintEqualTo(web.LeadingAnchor), view.TrailingAnchor.ConstraintEqualTo(web.TrailingAnchor)
            ]);
            view.InitWithController(reader);
            reader.DidMoveToParentViewController(this);
        }
        bool showReader = !web.Hidden;
        web.Hidden = back.Hidden = refresh.Hidden = showReader;
        var surface = (AvaloniaView)reader.View!;
        surface.Content = showReader ? new ReaderView() : null;
        surface.Hidden = !showReader;
        toggle.SetTitle(showReader ? "回到網頁" : "唯讀模式", UIControlState.Normal);
        status.Text = showReader ? "直接讀取 Supabase" : web.Url?.Host;
    }

    private sealed class Observer(UILabel status) : WKNavigationDelegate
    {
        public override void DidFinishNavigation(WKWebView webView, WKNavigation? navigation)
            => status.Text = webView.Url?.Host;
        public override void DidFailProvisionalNavigation(WKWebView webView, WKNavigation? navigation, NSError error)
            => status.Text = "無法載入，請重整";
    }
}

public static class Program
{
    public static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(ReaderDelegate));
    }
}
