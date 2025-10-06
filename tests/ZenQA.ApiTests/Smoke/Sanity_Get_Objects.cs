
using NUnit.Framework;
using FluentAssertions;
using ZenQA.Common;
using RestSharp;

namespace ZenQA.Api.Smoke;

public class Sanity_Get_Objects : TestBase
{
    [Test]
    public async Task list_endpoint_should_be_up()
    {
        var resp = await new RequestBuilder().For("/objects").Send(Client);
        ((int)resp.StatusCode).Should().BeGreaterOrEqualTo(200);
        ((int)resp.StatusCode).Should().BeLessThan(400);
    }
}
