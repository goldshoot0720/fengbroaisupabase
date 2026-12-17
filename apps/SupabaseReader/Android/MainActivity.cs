using Android.App;
using Android.Content.PM;
using Avalonia.Android;

[assembly: UsesPermission(Android.Manifest.Permission.Internet)]

namespace SupabaseReader;

[Activity(Label = "鋒兄 Supabase", MainLauncher = true, Exported = true,
    Theme = "@style/Theme.AppCompat.Light.NoActionBar",
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App> { }
