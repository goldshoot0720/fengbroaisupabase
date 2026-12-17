using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SupabaseReader;

public record Module(string Title, string Table, string Spec, string Order = "id.desc")
{
    public override string ToString() => Title;
    public readonly string[][] Fields = Spec.Split(',').Select(x => x.Split(':')).ToArray();
    public static readonly Module[] All =
    [
        new("訂閱", "subscription", "name:名稱,nextdate:下次付款,price:價格,currency:幣別,iscontinue:續訂,site:網站,note:備註", "nextdate.asc.nullslast,id.asc"),
        new("食品", "food", "name:名稱,todate:到期日,amount:數量,shop:商店,price:價格", "todate.asc.nullslast,id.asc"),
        new("筆記", "article", "title:標題,category:分類,newdate:日期,content:內容,ref:參考"),
        new("例行事項", "routine", "name:名稱,lastdate1:執行日期一,lastdate2:執行日期二,lastdate3:執行日期三,note:備註"),
        new("購物清單", "shoppinglist", "name:名稱,planneddate:預購日,price:價格,currency:幣別,quantity:數量,shop:商店,pickupmethod:取貨方式,note:備註"),
        new("試用與首購", "trialpurchase", "name:名稱,eventdate:活動日期,trialstatus:試用狀態,purchasestatus:購買狀態,firstpurchaseprice:首購價,regularprice:原價,note:備註"),
        new("額度", "quota", "name:名稱,servicetype:服務類型,quotaremaining:剩餘額度,quotaratio:比例,quotaexpiry:額度期限,note:備註"),
        new("重灌軟體", "reinstall", "name:名稱,system:系統,softwaretype:軟體類型,licensetype:授權類型,site:網站"),
        new("Udemy 課程", "udemy", "name:名稱,instructor:講師,watchedlectures:已看堂數,totallectures:總堂數,completed:已完成,language:語言,framework:框架"),
        new("銀行", "bank", "name:名稱,deposit:存款或點數,address:地址,site:網站"),
        new("常用帳號", "commonaccount", "name:名稱"),
        new("文件", "commondocument", "name:名稱,category:分類,ref:參考,note:備註"),
        new("圖片", "image", "name:名稱,category:分類,filetype:格式,ref:參考,note:備註"),
        new("音樂", "music", "name:名稱,language:語言,category:分類,filetype:格式,note:備註,lyrics:歌詞"),
        new("影片", "video", "name:名稱,category:分類,filetype:格式,ref:參考,note:備註"),
        new("播客", "podcast", "name:名稱,category:分類,filetype:格式,ref:參考,note:備註"),
        new("金融指標", "financeinstrument", "name:名稱,symbol:代號,provider:來源,region:地區,subtitle:說明")
    ];
}

public record Entry(string Title, string Summary, string Detail);
public record Page(Entry[] Rows, long? Total);

public sealed class Reader
{
    private static readonly HttpClient Client = new(new HttpClientHandler { AllowAutoRedirect = false })
        { Timeout = TimeSpan.FromSeconds(25) };
    private readonly HttpClient client;
    private readonly string key;
    public string Host { get; }
    public const int PageSize = 40;

    public Reader(string url, string apiKey, HttpClient? http = null)
    {
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            uri.Scheme != "https" || !uri.IsDefaultPort || uri.UserInfo != "" || uri.PathAndQuery != "/" ||
            uri.Fragment != "" || !Regex.IsMatch(uri.Host, @"^[a-z0-9-]+\.supabase\.co$"))
            throw new ArgumentException("請輸入 https://專案代碼.supabase.co 格式的專案網址。");
        Host = uri.Host;
        key = apiKey.Trim();
        if (!Regex.IsMatch(key, @"^sb_publishable_[A-Za-z0-9_-]+$") && !IsAnon(key))
            throw new ArgumentException("請使用 publishable 或 anon 公開金鑰，勿使用伺服器密鑰。");
        client = http ?? Client;
    }

    private static bool IsAnon(string value)
    {
        if (!Regex.IsMatch(value, @"^[\w-]+\.[\w-]+\.[\w-]+$")) return false;
        try
        {
            var data = value.Split('.')[1].Replace('-', '+').Replace('_', '/');
            using var json = JsonDocument.Parse(Convert.FromBase64String(data.PadRight((data.Length+3)/4*4, '=')));
            return json.RootElement.ValueKind == JsonValueKind.Object &&
                json.RootElement.TryGetProperty("role", out var role) && role.ToString() == "anon";
        }
        catch (Exception ex) when (ex is FormatException or JsonException) { return false; }
    }

    public async Task<Page> ReadAsync(Module module, string query, int offset, CancellationToken cancel)
    {
        var columns = string.Join(",", module.Fields.Select(f => f[0]));
        string url = $"https://{Host}/rest/v1/{module.Table}?select={columns}&order={module.Order}&limit={PageSize}&offset={offset}";
        if (query.Trim() is { Length: > 0 } term)
        {
            var pattern = term.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            url += $"&{module.Fields[0][0]}=ilike.{Uri.EscapeDataString("%"+pattern+"%")}";
        }
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("apikey", key);
        if (!key.StartsWith("sb_publishable_")) request.Headers.Add("Authorization", "Bearer " + key);
        request.Headers.Add("Prefer", "count=exact");
        using var response = await client.SendAsync(request, cancel);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "金鑰無效或過期，請重新連線。",
                HttpStatusCode.Forbidden => "沒有讀取權限，請檢查資料表權限及 RLS 政策。",
                HttpStatusCode.NotFound => $"找不到 {module.Table} 資料表，請確認專案或切換模組。",
                HttpStatusCode.BadRequest => "查詢失敗，請確認資料表欄位與網站版本一致。",
                _ => $"讀取失敗（HTTP {(int)response.StatusCode}），請重新整理。"
            });
        using var json = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(cancel));
        // PostgREST sends "0-39/83" without the HTTP byte range unit.
        var range = response.Content.Headers.NonValidated.TryGetValues("Content-Range", out var raw) ? raw.ToString() : "";
        long? total = range.Contains('/') && long.TryParse(range.Split('/')[^1], out var n) ? n : null;
        return new Page(json.RootElement.EnumerateArray().Select(row => Format(module, row)).ToArray(),
            total);
    }

    private static Entry Format(Module module, JsonElement row)
    {
        string Value(string field) => !row.TryGetProperty(field, out var value) ? "" :
            value.ValueKind switch { JsonValueKind.True => "是", JsonValueKind.False => "否", _ => value.ToString() };
        var title = Value(module.Fields[0][0]);
        var fields = module.Fields.Skip(1).Select(f => (Key:f[0], Label:f[1], Text:Value(f[0])))
            .Where(x => !string.IsNullOrWhiteSpace(x.Text)).ToList();
        var summary = string.Join("　", fields.Where(f => f.Key is not ("content" or "note" or "lyrics"))
            .Take(3).Select(f => $"{f.Label} {f.Text}"));
        return new(string.IsNullOrWhiteSpace(title) ? "未命名" : title,
            summary.Length == 0 ? "查看明細" : summary,
            string.Join("\n\n", fields.Select(f => $"{f.Label}\n{f.Text}")));
    }
}
