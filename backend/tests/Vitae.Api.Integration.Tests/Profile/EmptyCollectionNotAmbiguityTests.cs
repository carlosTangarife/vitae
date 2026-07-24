using System.Net;
using System.Net.Http.Json;
using Vitae.Career.Application;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: Empty Collection, Not Ambiguity — when a supporting record
/// type has no data the API MUST return an empty collection for it rather than
/// omitting the field or erroring. Scenario: zero talks recorded.
///
/// RED: deserializing into <see cref="ProfileResponse"/> (which does not exist
/// yet) makes this file fail to compile (CS0246) — the intended RED signal.
/// </summary>
public sealed class EmptyCollectionNotAmbiguityTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task GetProfile_WithZeroTalks_ReturnsPresentButEmptyTalksCollection()
    {
        // A profile with every category populated EXCEPT talks.
        await ProfileSeeder.SeedAsync(Fixture, includeTalks: false);

        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        ProfileResponse? profile = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(profile);

        // Present and empty — never null, never omitted.
        Assert.NotNull(profile.Talks);
        Assert.Empty(profile.Talks);

        // Sanity: a different populated category proves the profile itself is intact.
        Assert.NotEmpty(profile.Experiences);
    }
}
