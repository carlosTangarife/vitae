using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Vitae.Api.Integration.Tests;

/// <summary>
/// Batch-1 scaffolding sanity check proving the Minimal API host boots end to
/// end under <see cref="WebApplicationFactory{TEntryPoint}"/>. Real endpoint
/// tests (`GET /api/profile`, 404, OpenAPI contract) are added in Phase 4 of
/// openspec/changes/career-context-foundation/tasks.md.
/// </summary>
public class HealthEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GetHealth_ReturnsOkWithHealthyStatus()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/health");
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"status\":\"Healthy\"", body);
    }

    [Fact]
    public async Task GetUnknownRoute_ReturnsNotFound()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/this-route-does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
