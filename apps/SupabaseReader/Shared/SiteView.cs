using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace SupabaseReader;

public sealed class SiteView : UserControl
{
    public static readonly Uri Start = new("https://fengbroaisupabase.netlify.app/?page=music");
    public Action RefreshSite { get; set; } = () => { };
    public Action GoBack { get; set; } = () => { };
    private readonly TextBlock message = new() { Text = "載入中…", VerticalAlignment = VerticalAlignment.Center,
        FontSize = 12, Foreground = Brush.Parse("#435E50"), TextTrimming = TextTrimming.CharacterEllipsis };
    private bool reading;

    public SiteView()
    {
        Background = Brush.Parse("#F0F5F0");
        TopLevel.SetAutoSafeAreaPadding(this, true);
        var layout = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        var toolbar = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*,Auto"),
            Margin = new Thickness(8, 2), ColumnSpacing = 5 };
        Grid.SetRow(toolbar, 1);
        var browser = App.CreateBrowser(this);
        layout.Children.Add(browser);
        layout.Children.Add(toolbar);
        Content = layout;
        var back = Add(0, "返回");
        var reload = Add(1, "重整");
        var switcher = Add(3, "唯讀模式");
        Grid.SetColumn(message, 2);
        toolbar.Children.Add(message);
        back.Click += (_, _) => GoBack();
        reload.Click += (_, _) => RefreshSite();
        switcher.Click += (_, _) =>
        {
            reading = !reading;
            browser.IsVisible = back.IsVisible = reload.IsVisible = !reading;
            switcher.Content = reading ? "回到網頁" : "唯讀模式";
            if (reading)
            {
                layout.Children.Add(new ReaderView());
                message.Text = "直接讀取 Supabase";
            }
            else
            {
                layout.Children.RemoveAt(2);
                message.Text = Start.Host;
            }
        };

        Button Add(int column, string label)
        {
            var button = new Button { Content = label, FontSize = 13, Background = Brushes.Transparent,
                Foreground = Brush.Parse("#116746"), Padding = new Thickness(8, 3),
                MinHeight = OperatingSystem.IsAndroid() || OperatingSystem.IsIOS() ? 44 : 32 };
            Grid.SetColumn(button, column);
            toolbar.Children.Add(button);
            return button;
        }
    }

    public void Report(string text) => Dispatcher.UIThread.Post(() => { if (!reading) message.Text = text; });
}
