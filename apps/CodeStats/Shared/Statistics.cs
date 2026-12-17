using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeStats;

public record Language(string Label, int Files, long Lines);

public record Snapshot(string SnapshotDate, int TotalFiles, long TotalLines, string Scope,
    long TestLines, Language[] Breakdown);

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Snapshot))]
internal partial class StatsJson : JsonSerializerContext { }

public record Report(Snapshot Stats, long TestLines, string Previous, string Revision)
{
    public const string FileName = "codebase-stats.json";
    public const string Repository = "goldshoot0720/fengbroaisupabase";
    public string Json => JsonSerializer.Serialize(Stats, StatsJson.Default.Snapshot) + "\n";
    public bool Changed => Previous.ReplaceLineEndings("\n") != Json;
    public string Message => $"chore(stats): 更新 {Stats.SnapshotDate} 程式碼統計（{Stats.TotalLines} 行）";
}

public interface IProject
{
    Task<Report> ScanAsync();
    Task<string> PublishAsync(Report report, string token);
}

// Keep this in sync with utils/repoStats.js, including its 2 MiB limit.
public sealed class Counter
{
    private readonly Dictionary<string, Language> languages = new();
    private long testLines;
    public static bool SkipFolder(string name) => name.StartsWith('.') ||
        name is "node_modules" or "dist" or "docs" or "public" or "scripts" or "face-api-models";

    public void Count(string path, long bytes, Func<Stream> open)
    {
        if (bytes > 2 * 1024 * 1024 || Path.GetFileName(path).StartsWith('.') ||
            Path.GetFileName(path) == "fix-duplicates.cjs") return;
        var label = Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".vue" => "Vue",
            ".ts" => "TypeScript",
            ".js" or ".cjs" => "JavaScript",
            ".mjs" => "ES Module",
            ".css" or ".scss" => "CSS",
            _ => null
        };
        if (label is null) return;
        using var reader = new StreamReader(open());
        long lines = 0;
        while (reader.ReadLine() is { } line)
            if (!string.IsNullOrWhiteSpace(line)) lines++;
        var group = languages.GetValueOrDefault(label) ?? new Language(label, 0, 0);
        languages[label] = group with { Files = group.Files + 1, Lines = group.Lines + lines };
        if (path.StartsWith("tests/", StringComparison.Ordinal)) testLines += lines;
    }

    public Report Finish(string previous, string revision)
    {
        var groups = languages.Values.OrderByDescending(item => item.Lines).ThenBy(item => item.Label, StringComparer.Ordinal).ToArray();
        if (groups.Length == 0) throw new InvalidDataException("找不到專案原始碼，請確認來源。");
        var stats = new Snapshot(DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)).ToString("yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture), groups.Sum(item => item.Files),
            groups.Sum(item => item.Lines), "non-empty-web-source", testLines, groups);
        return new Report(stats, testLines, previous, revision);
    }
}
