using System.Net;
using StockSentinel.Api.Tests.TestHelpers;

namespace StockSentinel.Api.Tests;

public class ApiStartupTests
{
    [Fact]
    public async Task HostStartsWithoutApplyingMigrations()
    {
        using var factory = new ApiWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
