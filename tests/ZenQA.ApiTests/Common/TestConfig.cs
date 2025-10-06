
using System.Text.Json.Nodes;

namespace ZenQA.Common;

public static class TestConfig
{
    private static readonly JsonObject _root;

    static TestConfig()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        _root = JsonNode.Parse(json)!.AsObject();
    }

    public static string Env => Environment.GetEnvironmentVariable("TEST_ENV") ?? _root["environment"]?.ToString() ?? "DEV";

    public static string BaseUrl => Environment.GetEnvironmentVariable("API_BASE_URL")
        ?? _root[Env]?["baseUrl"]?.ToString()
        ?? throw new InvalidOperationException("baseUrl not set");

    public static IDictionary<string,string> DefaultHeaders =>
        _root[Env]?["defaultHeaders"]?.AsObject()?.ToDictionary(kv => kv.Key, kv => kv.Value!.ToString())
        ?? new Dictionary<string,string>();

    public static IDictionary<string, string> MergedHeaders(IDictionary<string,string>? extra = null)
    {
        var dict = new Dictionary<string,string>(DefaultHeaders, StringComparer.OrdinalIgnoreCase)
        {
            ["User-Agent"] = "ZenQA-ApiTests/1.0"
        };
        if (extra is not null)
            foreach (var kv in extra) dict[kv.Key] = kv.Value;
        return dict;
    }
}
