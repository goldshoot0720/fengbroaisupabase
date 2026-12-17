using Android.Webkit;
using Avalonia.Android;
using Avalonia.Controls;
using Avalonia.Platform;

namespace SupabaseReader;

public sealed class AndroidSite(SiteView shell, MainActivity activity) : NativeControlHost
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
        web.SetWebChromeClient(new Picker(activity));
        activity.Browser = web;
        shell.RefreshSite = web.Reload;
        shell.GoBack = () =>
        {
            if (web.CanGoBack()) web.GoBack();
            else web.LoadUrl(SiteView.Start.AbsoluteUri);
        };
        web.LoadUrl(SiteView.Start.AbsoluteUri);
        return new AndroidViewControlHandle(web);
    }

    private sealed class Picker(MainActivity activity) : WebChromeClient
    {
        public override bool OnShowFileChooser(WebView? webView, IValueCallback? callback,
            WebChromeClient.FileChooserParams? parameters)
        {
            if (callback == null || parameters == null ||
                !Uri.TryCreate(webView?.Url, UriKind.Absolute, out var origin) ||
                origin.Scheme != "https" || origin.Host != SiteView.Start.Host) return false;
            activity.SelectFiles(parameters, callback);
            return true;
        }
    }

    private sealed class Client(SiteView view) : WebViewClient
    {
        public override void OnPageFinished(WebView? web, string? url)
        {
            view.Report(Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.Host : "請重整");
        }
    }
}
