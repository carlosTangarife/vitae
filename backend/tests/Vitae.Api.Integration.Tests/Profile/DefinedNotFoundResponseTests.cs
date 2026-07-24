using System.Net;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: Defined Not-Found Response — requesting a resource that
/// does not exist MUST return a defined not-found response, not an unhandled
/// server error. Scenario: no profile exists.
///
/// The database is reset to empty by <see cref="ProfileApiTestBase"/> before
/// the test, so no profile exists. The singleton endpoint must answer 404
/// (never 500). This class does not reference the absent DTO, so it compiles
/// today and would pass once GREEN maps the endpoint with the 404 branch.
/// </summary>
public sealed class DefinedNotFoundResponseTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task GetProfile_WhenNoProfileExists_ReturnsNotFound()
    {
        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
