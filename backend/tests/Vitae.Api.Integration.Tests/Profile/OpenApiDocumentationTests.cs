using System.Net;
using System.Text.Json;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: OpenAPI Documentation — the API MUST publish OpenAPI
/// documentation describing every read endpoint and its response schema.
///
/// The .NET 10 <c>MapOpenApi</c> endpoint is Development-only, so the test host
/// is forced to the <c>Development</c> environment (see <see cref="ProfileApiFactory"/>);
/// the generated document is fetched from <c>/openapi/v1.json</c>.
///
/// This class does not reference the (absent) <c>ProfileResponse</c> DTO, so it
/// compiles today; at RED it would fail only at run time because
/// <c>GET /api/profile</c> is not yet mapped. GREEN maps the endpoint so the
/// path appears in the document.
/// </summary>
public sealed class OpenApiDocumentationTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task OpenApiDocument_ListsGetProfileEndpoint_WithAResponseSchema()
    {
        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await using Stream stream = await response.Content.ReadAsStreamAsync();
        using JsonDocument document = await JsonDocument.ParseAsync(stream);

        JsonElement paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.TryGetProperty("/api/profile", out JsonElement profilePath),
            "The OpenAPI document must list the '/api/profile' path.");

        Assert.True(profilePath.TryGetProperty("get", out JsonElement getOperation),
            "The '/api/profile' path must document a GET operation.");

        // The GET operation must declare a response with a schema.
        JsonElement responses = getOperation.GetProperty("responses");
        Assert.True(responses.TryGetProperty("200", out JsonElement okResponse),
            "The GET /api/profile operation must document a 200 response.");

        JsonElement content = okResponse.GetProperty("content");
        JsonElement json = content.GetProperty("application/json");
        Assert.True(json.TryGetProperty("schema", out _),
            "The 200 response must carry a JSON response schema.");
    }
}
