using Android.Content;
using Android.Webkit;
using Android.App;
using Android.Content.PM;
using Avalonia.Android;

[assembly: UsesPermission(Android.Manifest.Permission.Internet)]

namespace SupabaseReader;

[Activity(Label = "鋒兄 Supabase", Icon = "@drawable/fengbro", MainLauncher = true, Exported = true,
    Theme = "@style/Theme.AppCompat.Light.NoActionBar",
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
    {
        App.CreateBrowser = shell => new AndroidSite(shell, this);
        base.OnCreate(savedInstanceState);
    }

    private const int ChooseFile = 9071;
    private IValueCallback? pending;
    public WebView? Browser { get; set; }

    public override void OnBackPressed()
    {
        if (Browser is { IsShown: true } web && web.CanGoBack()) web.GoBack();
        else base.OnBackPressed();
    }

    internal void SelectFiles(WebChromeClient.FileChooserParams parameters, IValueCallback callback)
    {
        pending?.OnReceiveValue(null);
        pending = callback;
        var intent = new Intent(Intent.ActionOpenDocument);
        intent.AddCategory(Intent.CategoryOpenable);
        intent.SetType("*/*");
        intent.PutExtra(Intent.ExtraAllowMultiple, (int)parameters.Mode == 1);
        try { StartActivityForResult(intent, ChooseFile); }
        catch (ActivityNotFoundException) { pending = null; callback.OnReceiveValue(null); }
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (requestCode != ChooseFile) { base.OnActivityResult(requestCode, resultCode, data); return; }
        var callback = pending;
        pending = null;
        var files = new List<Android.Net.Uri>();
        if (resultCode == Result.Ok && data != null)
        {
            if (data.ClipData is { } clip)
            {
                for (int i = 0; i < clip.ItemCount; ++i)
                    if (clip.GetItemAt(i)?.Uri is { Scheme: "content" } uri) files.Add(uri);
            }
            else if (data.Data is { Scheme: "content" } single) files.Add(single);
        }
        callback?.OnReceiveValue(files.Count == 0 ? null : Java.Lang.Object.FromArray(files.ToArray()));
    }
}
