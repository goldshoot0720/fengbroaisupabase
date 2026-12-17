using Avalonia;
using Avalonia.Controls;
using SupabaseReader;

App.CreateBrowser = shell =>
{
    var browser = new NativeWebView();
    browser.NavigationStarted += (_, _) => shell.Report("載入中…");
    browser.NavigationCompleted += (_, e) => shell.Report(e.IsSuccess ? browser.Source?.Host ?? SiteView.Start.Host : "無法載入，請重整");
    shell.RefreshSite = () => browser.Refresh();
    shell.GoBack = () =>
    {
        if (browser.CanGoBack) browser.GoBack();
        else browser.Navigate(SiteView.Start);
    };
    browser.Source = SiteView.Start;
    return browser;
};
AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
