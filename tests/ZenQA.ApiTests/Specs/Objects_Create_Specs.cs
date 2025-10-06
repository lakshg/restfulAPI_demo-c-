
using NUnit.Framework;
using FluentAssertions;
using ZenQA.Common;
using RestSharp;
using Newtonsoft.Json.Linq;
using System.Net;

namespace ZenQA.Api.Specs;

[TestFixture]
[Category("Create")]
public class Objects_Create_Specs : TestBase
{
    static object Body(string? name = null) => new {
        name = name ?? $"Obj-{Guid.NewGuid():N}",
        data = new { origin = "remixed", year = 2025 }
    };

    [Test]
    public async Task should_create_with_name_and_data()
    {
        var resp = await new RequestBuilder()
            .For("/objects").WithMethod(Method.Post).WithJsonBody(Body())
            .Send(Client);
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        JObject.Parse(resp.Content!)["id"].Should().NotBeNull();
    }

    [Test]
    public async Task should_accept_empty_body_with_200()
    {
        var resp = await new RequestBuilder()
            .For("/objects").WithMethod(Method.Post).WithJsonBody(new { })
            .Send(Client);
        ((int)resp.StatusCode).Should().Be(200);
        // Verify the API creates an object even with empty body
        JObject.Parse(resp.Content!)["id"].Should().NotBeNull();
    }

    [Test]
    public async Task should_accept_when_missing_name_field()
    {
        var resp = await new RequestBuilder()
            .For("/objects").WithMethod(Method.Post).WithJsonBody(new { object_name = "value" })
            .Send(Client);
        ((int)resp.StatusCode).Should().Be(200);
        // Verify the API creates an object even without the expected 'name' field
        JObject.Parse(resp.Content!)["id"].Should().NotBeNull();
    }
}
