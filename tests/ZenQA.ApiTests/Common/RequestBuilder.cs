
using RestSharp;

namespace ZenQA.Common;

public class RequestBuilder
{
    private string _resource = "/";
    private Method _method = Method.Get;
    private readonly Dictionary<string,string> _headers = new();
    private readonly Dictionary<string,string> _query = new();
    private object? _body;

    public RequestBuilder For(string resource) { _resource = resource; return this; }
    public RequestBuilder WithMethod(Method method) { _method = method; return this; }
    public RequestBuilder WithHeader(string key, string value) { _headers[key] = value; return this; }
    public RequestBuilder WithQuery(string key, string value) { _query[key] = value; return this; }
    public RequestBuilder WithJsonBody(object body) { _body = body; return this; }

    public async Task<RestResponse> Send(ApiClient client, IDictionary<string,string>? defaults = null)
    {
        var headers = TestConfig.MergedHeaders(defaults);
        foreach (var kv in _headers) headers[kv.Key] = kv.Value;
        return await client.SendAsync(_resource, _method, _body, headers, _query);
    }
}
