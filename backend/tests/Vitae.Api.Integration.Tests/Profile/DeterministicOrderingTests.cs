using System.Net;
using System.Net.Http.Json;
using Vitae.Career.Application;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: Deterministic Ordering — collections with an explicit
/// domain ordering (e.g. <c>Responsibility.Order</c>) MUST be returned in that
/// order, ready to render without client-side re-sorting. Scenario:
/// responsibilities returned in defined order.
///
/// The graph inserts responsibilities out of order (2, 0, 1); the response
/// MUST present them sorted by Order ascending (0, 1, 2).
///
/// RED: deserializing into <see cref="ProfileResponse"/> (absent) makes this
/// file fail to compile (CS0246) — the intended RED signal.
/// </summary>
public sealed class DeterministicOrderingTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task GetProfile_ReturnsResponsibilitiesSortedByOrderAscending()
    {
        await ProfileSeeder.SeedAsync(Fixture, ordering: ResponsibilityOrdering.OutOfOrder);

        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        ProfileResponse? profile = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(profile);

        var experience = Assert.Single(profile.Experiences);
        var project = Assert.Single(experience.Projects);

        List<int> returnedOrders = project.Responsibilities.Select(responsibility => responsibility.Order).ToList();

        Assert.Equal([0, 1, 2], returnedOrders);
        Assert.Equal(returnedOrders.OrderBy(order => order), returnedOrders);
    }
}
