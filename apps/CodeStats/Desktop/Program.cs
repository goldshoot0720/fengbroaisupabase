using Avalonia;
using CodeStats;

App.Project = new LocalProject(Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents", "fengbroaisupabase"));
AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .StartWithClassicDesktopLifetime(args);
