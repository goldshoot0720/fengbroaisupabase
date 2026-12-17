using Android.Webkit;
using Avalonia.Android;
using Avalonia.Controls;
using Avalonia.Platform;

namespace SupabaseReader;

public sealed class AndroidSite(SiteView shell) : NativeControlHost
{
    protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
    {
        var context = ((AndroidViewControlHandle)parent).View.Context!;
        var web = new WebView(context);
        // Software composition avoids a blank Chromium surface on emulators.
        if (Android.OS.Build.Hardware?.StartsWith("ranchu") == true)
            web.SetLayerType(Android.Views.LayerType.Software, null);
        web.Settings.JavaScriptEnabled = true;
        web.Settings.DomStorageEnabled = true;
        web.Settings.AllowFileAccess = false;
        web.SetWebViewClient(new Client(shell));
        web.SetWebChromeClient(new WebChromeClient());
        shell.RefreshSite = web.Reload;
        shell.GoBack = () =>
        {
            if (web.CanGoBack()) web.GoBack();
            else web.LoadUrl(SiteView.Start.AbsoluteUri);
        };
        web.LoadUrl(SiteView.Start.AbsoluteUri);
        return new AndroidViewControlHandle(web);
    }

    private sealed class Client(SiteView view) : WebViewClient
    {
        public override void OnPageFinished(WebView? web, string? url)
        {
            view.Report(Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.Host : "請重整");
        }
    }
}
