using System.Net;
using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: Read-Only Guarantee — endpoints under this capability MUST
/// NOT create, modify, or delete persisted state. Scenario: repeated identical
/// requests produce no side effects.
///
/// The endpoint is called several times and the per-table row counts are
/// compared before and after; any create/update/delete would change a count.
/// This class does not reference the absent DTO, so it compiles today and would
/// fail only at run time until GREEN maps the endpoint.
/// </summary>
public sealed class ReadOnlyGuaranteeTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task RepeatedGetProfile_LeavesPersistedRowCountsUnchanged()
    {
        await ProfileSeeder.SeedAsync(Fixture, includeDocument: true);

        IReadOnlyDictionary<string, int> before = await CountAllTablesAsync();

        HttpClient client = Fixture.CreateClient();
        for (int i = 0; i < 3; i++)
        {
            HttpResponseMessage response = await client.GetAsync("/api/profile");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        IReadOnlyDictionary<string, int> after = await CountAllTablesAsync();

        Assert.Equal(before, after);
    }

    private async Task<IReadOnlyDictionary<string, int>> CountAllTablesAsync()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        return new Dictionary<string, int>
        {
            ["PersonalProfiles"] = await context.PersonalProfiles.CountAsync(),
            ["Companies"] = await context.Companies.CountAsync(),
            ["Experiences"] = await context.Experiences.CountAsync(),
            ["Projects"] = await context.Projects.CountAsync(),
            ["Responsibilities"] = await context.Responsibilities.CountAsync(),
            ["Achievements"] = await context.Achievements.CountAsync(),
            ["Technologies"] = await context.Technologies.CountAsync(),
            ["Skills"] = await context.Skills.CountAsync(),
            ["ProjectTechnologies"] = await context.ProjectTechnologies.CountAsync(),
            ["ExperienceSkills"] = await context.ExperienceSkills.CountAsync(),
            ["Certifications"] = await context.Certifications.CountAsync(),
            ["Educations"] = await context.Educations.CountAsync(),
            ["Languages"] = await context.Languages.CountAsync(),
            ["Articles"] = await context.Articles.CountAsync(),
            ["Talks"] = await context.Talks.CountAsync(),
            ["Documents"] = await context.Documents.CountAsync(),
        };
    }
}
