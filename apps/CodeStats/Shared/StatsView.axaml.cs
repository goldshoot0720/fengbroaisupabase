using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace CodeStats;

public partial class StatsView : UserControl
{
    private readonly IProject project = App.Project;
    private Report? report;
    private bool IsRemote => project is GitHubProject;

    public StatsView()
    {
        InitializeComponent();
        ProjectLabel.Text = IsRemote ? "fengbroaisupabase / GitHub main" : "fengbroaisupabase / 本機 → GitHub main";
        Loaded += RefreshClick;
    }

    private async void RefreshClick(object? sender, RoutedEventArgs args) => await Run(false);
    private async void PublishClick(object? sender, RoutedEventArgs args) => await Run(true);

    private async Task Run(bool publish)
    {
        if (Busy.IsVisible) return;
        Busy.IsVisible = true;
        Refresh.IsEnabled = Publish.IsEnabled = false;
        Status.Foreground = ColorFor("Muted");
        Status.Text = publish ? "正在核對版本並推送統計…" :
            IsRemote ? "正在下載 GitHub main 的原始碼並統計…" : "正在統計本機原始碼…";
        var token = Token.Text ?? "";
        Token.Clear();
        Credentials.IsVisible = false;
        try
        {
            if (!publish)
            {
                report = null;
                report = await Task.Run(project.ScanAsync);
                ShowReport(report);
            }
            if (report is null) return;
            if (publish)
            {
                if (!IsRemote && (await Task.Run(project.ScanAsync)).Json != report.Json)
                    throw new InvalidOperationException("行數已變更，請重新統計。");
                Status.Text = await Task.Run(() => project.PublishAsync(report, token));
                report = IsRemote ? report with { Previous = report.Json } : await Task.Run(project.ScanAsync);
                Status.Foreground = ColorFor("Accent");
            }
            else
            {
                Status.Text = report.Changed ? "統計有更新，將只提交 codebase-stats.json。" :
                    IsRemote ? $"與 GitHub main 的統計相同（{report.Revision[..7]}）。" :
                    "與本機快照相同，可核對 GitHub 同步狀態。";
            }
        }
        catch (Exception error)
        {
            Status.Text = error.Message;
            Status.Foreground = ColorFor("Error");
        }
        finally
        {
            Busy.IsVisible = false;
            Refresh.IsEnabled = true;
            Credentials.IsVisible = IsRemote && report?.Changed == true;
            Publish.IsEnabled = report is not null && (!IsRemote || report.Changed);
            Publish.Content = report?.Changed == false
                ? IsRemote ? "GitHub 統計已同步" : "核對並同步至 GitHub"
                : "提交統計並推送至 GitHub";
        }
    }

    private IBrush ColorFor(string key) => (IBrush)Resources[key]!;
    private static string Format(long count) => count.ToString("N0", CultureInfo.InvariantCulture);

    private void ShowReport(Report result)
    {
        var stats = result.Stats;
        DateLabel.Text = stats.SnapshotDate;
        Total.Text = Format(stats.TotalLines);
        FileCount.Text = $"{Format(stats.TotalFiles)} 個檔案";
        Detail.Text = $"產品 {Format(stats.TotalLines - result.TestLines)} 行　測試 {Format(result.TestLines)} 行";
        Rows.Children.Clear();
        Distribution.Children.Clear();
        Distribution.ColumnDefinitions.Clear();

        foreach (var language in stats.Breakdown)
        {
            var brush = ColorFor(language.Label == "ES Module" ? "Modules" : language.Label);
            var segment = new Border { Background = brush };
            Grid.SetColumn(segment, Distribution.ColumnDefinitions.Count);
            Distribution.ColumnDefinitions.Add(new ColumnDefinition(language.Lines, GridUnitType.Star));
            Distribution.Children.Add(segment);

            var row = new Grid { Height = 43, ColumnDefinitions = new ColumnDefinitions("*,38,57,48") };
            var key = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 7 };
            key.Children.Add(new Border { Width = 9, Height = 9, Background = brush, CornerRadius = new CornerRadius(3) });
            key.Children.Add(new TextBlock { Text = language.Label, FontSize = 14 });
            row.Children.Add(key);
            var share = stats.TotalLines == 0 ? 0 : 100d * language.Lines / stats.TotalLines;
            AddValue(1, Format(language.Files));
            AddValue(2, Format(language.Lines));
            AddValue(3, $"{share:F1}%");
            Rows.Children.Add(new Border
            {
                BorderBrush = ColorFor("Rule"), BorderThickness = new Thickness(0, 1, 0, 0), Child = row
            });

            void AddValue(int column, string text)
            {
                var value = new TextBlock
                {
                    Text = text, FontSize = 14, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                    Foreground = ColorFor(column == 2 ? "Ink" : "Muted")
                };
                Grid.SetColumn(value, column);
                row.Children.Add(value);
            }
        }
    }
}
