using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace SupabaseReader;

public partial class ReaderView : UserControl
{
    private Reader? reader;
    private CancellationTokenSource? current;
    private readonly Stack<int> history = new();
    private string term = "";
    private int offset, count;

    public ReaderView()
    {
        InitializeComponent();
        Modules.ItemsSource = StartModule.ItemsSource = Module.All;
        StartModule.SelectedIndex = 0;
        Modules.SelectionChanged += async (_, _) =>
        {
            if (reader is null) return;
            Search.Clear();
            await Find();
        };
    }

    private async void ConnectClick(object? sender, RoutedEventArgs e)
    {
        Warning.IsVisible = false;
        Modules.SelectedIndex = StartModule.SelectedIndex;
        try { reader = new Reader(Url.Text ?? "", ApiKey.Text ?? ""); }
        catch (ArgumentException error)
        {
            Warning.Text = error.Message;
            Warning.IsVisible = true;
            return;
        }
        ApiKey.Clear();
        HostLabel.Text = reader.Host;
        Setup.IsVisible = false;
        Browser.IsVisible = Disconnect.IsVisible = true;
        await Find();
    }

    private void DisconnectClick(object? sender, RoutedEventArgs e)
    {
        current?.Cancel();
        current = null;
        reader = null;
        StartModule.SelectedIndex = Modules.SelectedIndex;
        Search.Clear();
        term = "";
        Rows.Children.Clear();
        Heading.Text = Body.Text = Status.Text = Position.Text = "";
        HostLabel.Text = "唯讀資料瀏覽器";
        Browser.IsVisible = Detail.IsVisible = Disconnect.IsVisible = false;
        Setup.IsVisible = true;
    }

    private void BackClick(object? sender, RoutedEventArgs e)
    {
        Detail.IsVisible = false;
        Browser.IsVisible = true;
    }

    private async void SearchKey(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        await Find();
    }

    private async void FindClick(object? sender, RoutedEventArgs e) => await Find();
    private async void RefreshClick(object? sender, RoutedEventArgs e) => await Load(offset);
    private async void PrevClick(object? sender, RoutedEventArgs e)
    {
        if (history.TryPop(out var previous)) await Load(previous);
    }
    private async void NextClick(object? sender, RoutedEventArgs e)
    {
        history.Push(offset);
        await Load(offset + count);
    }

    private Task Find()
    {
        term = Search.Text?.Trim() ?? "";
        history.Clear();
        return Load(0);
    }

    private async Task Load(int start)
    {
        if (reader is null || Modules.SelectedItem is not Module module) return;
        current?.Cancel();
        using var source = new CancellationTokenSource();
        current = source;
        offset = start;
        Prev.IsEnabled = Next.IsEnabled = false;
        Busy.IsVisible = true;
        Status.Text = $"正在讀取{module.Title}…";
        Position.Text = "";
        Rows.Children.Clear();
        Scroller.Offset = Vector.Zero;
        try
        {
            var page = await reader.ReadAsync(module, term, start, source.Token);
            if (current != source) return;
            count = page.Rows.Length;
            foreach (var item in page.Rows) AddRow(item);
            var total = page.Total is long number ? $"共 {number:N0} 筆" : $"本頁 {count} 筆";
            Status.Text = count == 0
                ? term == "" ? "沒有可見資料。若預期有資料，請確認 RLS 讀取政策。" : "沒有符合的資料，請修改搜尋詞。"
                : $"{module.Title}　{total}　點選一筆查看明細";
            Position.Text = count == 0 ? "無資料" : $"{start+1} – {start+count}";
            Next.IsEnabled = count > 0 && (page.Total is long n ? start+count < n : count == Reader.PageSize);
        }
        catch (Exception ex)
        {
            if (current != source) return;
            Status.Text = ex switch
            {
                OperationCanceledException => "讀取逾時，請重新整理。",
                InvalidOperationException => ex.Message,
                _ => "無法取得資料，請確認網路及專案網址後重試。"
            };
        }
        finally
        {
            if (current == source)
            {
                current = null;
                Busy.IsVisible = false;
                Prev.IsEnabled = history.Count > 0;
            }
        }
    }

    private void AddRow(Entry entry)
    {
        var text = new StackPanel { Spacing = 5 };
        text.Children.Add(new TextBlock { Text = entry.Title, FontWeight = OperatingSystem.IsAndroid() ? FontWeight.Normal : FontWeight.SemiBold,
            FontSize = 16, TextTrimming = TextTrimming.CharacterEllipsis });
        text.Children.Add(new TextBlock { Text = entry.Summary, Classes = { "hint" },
            TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 2 });
        var button = new Button { HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch, Content = text, Padding = new Thickness(14,12) };
        button.Click += (_, _) =>
        {
            Heading.Text = entry.Title;
            Body.Text = entry.Detail.Length > 0 ? entry.Detail : "這筆資料只有名稱。";
            Browser.IsVisible = false;
            Detail.IsVisible = true;
            DetailScroll.Offset = Vector.Zero;
        };
        Rows.Children.Add(button);
    }
}
