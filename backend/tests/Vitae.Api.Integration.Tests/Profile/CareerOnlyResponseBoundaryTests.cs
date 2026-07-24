using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Vitae.Career.Application;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: Career-Only Response Boundary — read endpoints MUST return
/// JSON built solely from Career data; no embedding, vector, or conversation
/// lookup may be triggered. Here a <see cref="Vitae.Career.Domain.Document"/>
/// row (the AI-context bridge entity) is seeded alongside the profile; the
/// response must be 200, must contain none of that document's data, and must
/// leave the Documents table untouched.
///
/// RED: deserializing into <see cref="ProfileResponse"/> (absent) makes this
/// file fail to compile (CS0246) — the intended RED signal.
/// </summary>
public sealed class CareerOnlyResponseBoundaryTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task GetProfile_ReturnsCareerDataOnly_AndDoesNotSurfaceOrTouchAiContextDocuments()
    {
        SeededGraph seeded = await ProfileSeeder.SeedAsync(Fixture, includeDocument: true);
        var seededDocument = Assert.Single(seeded.Documents);

        int documentsBefore = await CountDocumentsAsync();

        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        string json = await response.Content.ReadAsStringAsync();

        // No AI-context / document data leaks into the Career response.
        Assert.DoesNotContain(seededDocument.Name, json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(seededDocument.Path!, json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("embedding", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("vector", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("conversation", json, StringComparison.OrdinalIgnoreCase);

        // The body still deserializes as a valid Career profile response.
        ProfileResponse? profile = JsonSerializer.Deserialize<ProfileResponse>(
            json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(profile);
        Assert.NotEmpty(profile.Experiences);

        // The read left the Documents table completely unchanged.
        int documentsAfter = await CountDocumentsAsync();
        Assert.Equal(documentsBefore, documentsAfter);
        Assert.Equal(1, documentsAfter);
    }

    private async Task<int> CountDocumentsAsync()
    {
        await using CareerDbContext context = Fixture.CreateContext();
        return await context.Documents.CountAsync();
    }
}
