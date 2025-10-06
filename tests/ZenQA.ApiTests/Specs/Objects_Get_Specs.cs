
using NUnit.Framework;
using FluentAssertions;
using ZenQA.Common;
using RestSharp;
using Newtonsoft.Json.Linq;

namespace ZenQA.Api.Specs;

[TestFixture]
[Category("Get")]
public class Objects_Get_Specs : TestBase
{
    [Test]
    public async Task list_should_return_some_items()
    {
        var resp = await new RequestBuilder().For("/objects").Send(Client);
        resp.IsSuccessful.Should().BeTrue();
        JArray.Parse(resp.Content!).Count.Should().BeGreaterThan(0);
    }

    [Test]
    public async Task invalid_id_should_yield_404()
    {
        var resp = await new RequestBuilder().For("/objects/invalid_object_id").Send(Client);
        ((int)resp.StatusCode).Should().Be(404);
    }
}
