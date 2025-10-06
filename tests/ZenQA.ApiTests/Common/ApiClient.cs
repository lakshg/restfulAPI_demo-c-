
using RestSharp;

namespace ZenQA.Common;

public class ApiClient
{
    private readonly RestClient _client;
    public ApiClient(string baseUrl) => _client = new RestClient(baseUrl);

    public async Task<RestResponse> SendAsync(string resource, Method method, object? body = null,
        IDictionary<string,string>? headers = null, IDictionary<string,string>? query = null)
    {
        var req = new RestRequest(resource, method);

        if (headers is not null)
            foreach (var h in headers) req.AddHeader(h.Key, h.Value);

        if (query is not null)
            foreach (var q in query) req.AddQueryParameter(q.Key, q.Value);

        if (body is not null)
            req.AddJsonBody(body);

        return await _client.ExecuteAsync(req);
    }
}
