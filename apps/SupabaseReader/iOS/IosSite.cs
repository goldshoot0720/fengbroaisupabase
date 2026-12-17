using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.iOS;
using CoreGraphics;
using Foundation;
using WebKit;

namespace SupabaseReader;

public sealed class IosSite(SiteView shell) : NativeControlHost
{
    private readonly Observer observer = new(shell);
    protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
    {
        var web = new WKWebView(CGRect.Empty, new WKWebViewConfiguration { AllowsInlineMediaPlayback = true })
        {
            AllowsBackForwardNavigationGestures = true,
            NavigationDelegate = observer
        };
        void Home() => web.LoadRequest(new NSUrlRequest(new NSUrl(SiteView.Start.AbsoluteUri)));
        shell.RefreshSite = () => web.Reload();
        shell.GoBack = () => { if (web.CanGoBack) web.GoBack(); else Home(); };
        Home();
        return new UIViewControlHandle(web);
    }

    private sealed class Observer(SiteView view) : WKNavigationDelegate
    {
        public override void DidFinishNavigation(WKWebView webView, WKNavigation? navigation)
            => view.Report(webView.Url?.Host ?? SiteView.Start.Host);
        public override void DidFailProvisionalNavigation(WKWebView webView, WKNavigation? navigation, NSError error)
            => view.Report("無法載入，請重整");
    }
}
