
using NUnit.Framework;

namespace ZenQA.Common;

public class TestBase
{
    protected ApiClient Client = null!;

    [SetUp]
    public void SetUp() => Client = new ApiClient(TestConfig.BaseUrl);
}
