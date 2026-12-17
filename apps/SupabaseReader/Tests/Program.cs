using SupabaseReader;
using System.Net;

if (SiteView.Start.AbsoluteUri != "https://fengbroaisupabase.netlify.app/?page=home")
    throw new Exception("App must start on the homepage");
const string host = "https://example.supabase.co";
foreach (var (url, key) in new[] { (host, "sb_secret_test"), ("https://example.supabase.co.invalid", "sb_publishable_test"),
    (host, "a.eyJyb2xlIjoic2VydmljZV9yb2xlIn0.c"), ("http://example.supabase.co", "sb_publishable_test") })
{
    try { _ = new Reader(url, key); throw new Exception("Invalid credentials accepted"); }
    catch (ArgumentException) { }
}
var mock = new Backend();
using var client = new HttpClient(mock);
var reader = new Reader(host, "sb_publishable_test", client);
foreach (var module in Module.All)
{
    var page = await reader.ReadAsync(module, "茶&水", 40, default);
    if (page.Total != 83 || page.Rows.Single().Title != "茶" ||
        !mock.Query.Contains(module.Fields[0][0]+"=ilike.%25%E8%8C%B6%26%E6%B0%B4%25") ||
        !mock.Query.Contains("offset=40")) throw new Exception(mock.Query);
    if (module.Table == "subscription" && !page.Rows[0].Detail.Contains("續訂\n否"))
        throw new Exception("Boolean field missing");
}
mock.Status = HttpStatusCode.Forbidden;
try { await reader.ReadAsync(Module.All[0], "", 0, default); throw new Exception("Permission error ignored"); }
catch (InvalidOperationException e) when (e.Message.Contains("RLS")) { }
Console.WriteLine($"Passed: {Module.All.Length} modules, search, pagination, credential checks and access errors.");

sealed class Backend : HttpMessageHandler
{
    public string Query = "";
    public HttpStatusCode Status = HttpStatusCode.PartialContent;
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        Query = request.RequestUri!.Query;
        if (request.Method != HttpMethod.Get || request.Headers.GetValues("apikey").Single() != "sb_publishable_test"
            || request.Headers.Authorization != null || Query.Contains("password") || Query.Contains("serial"))
            throw new Exception("Unexpected request");
        var body = new StringContent("""[{"name":"茶","title":"茶","iscontinue":false}]""");
        body.Headers.TryAddWithoutValidation("Content-Range", "40-40/83");
        return Task.FromResult(new HttpResponseMessage(Status) { Content = body });
    }
}
