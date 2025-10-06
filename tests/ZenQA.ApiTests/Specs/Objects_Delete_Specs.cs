
using NUnit.Framework;
using FluentAssertions;
using ZenQA.Common;
using RestSharp;
using Newtonsoft.Json.Linq;

namespace ZenQA.Api.Specs;

[TestFixture]
[Category("Delete")]
public class Objects_Delete_Specs : TestBase
{
    private async Task<string> MakeAsync(string name = "to-delete")
    {
        var r = await new RequestBuilder().For("/objects").WithMethod(Method.Post).WithJsonBody(new { name }).Send(Client);
        return JObject.Parse(r.Content!)["id"]!.ToString();
    }

    [Test]
    public async Task delete_then_get_should_fail_with_404()
    {
        var id = await MakeAsync();
        var del = await new RequestBuilder().For($"/objects/{id}").WithMethod(Method.Delete).Send(Client);
        del.IsSuccessful.Should().BeTrue();

        var get = await new RequestBuilder().For($"/objects/{id}").Send(Client);
        ((int)get.StatusCode).Should().Be(404);
    }

    [Test]
    public async Task deleting_nonexistent_should_be_404()
    {
        var del = await new RequestBuilder().For("/objects/nonexistent").WithMethod(Method.Delete).Send(Client);
        ((int)del.StatusCode).Should().Be(404);
    }
}
