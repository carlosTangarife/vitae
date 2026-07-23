using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Full Entity Durability — "Round-trip of an entity with only
/// required fields" scenario from career-persistence-schema/spec.md: optional
/// fields come back absent/null, not as errors.
/// </summary>
public sealed class RequiredFieldsOnlyRoundTripTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task ProfileWithOnlyRequiredFields_PersistedThenReloaded_OptionalFieldsAreNullNotErrors()
    {
        PersonalProfile profile = PersonalProfile.Create(
            firstName: "Ada",
            lastName: "Lovelace",
            headline: "Mathematician",
            summary: "Pioneer of computing.",
            email: "ada@example.com");

        await using (CareerDbContext writeContext = Fixture.CreateContext())
        {
            writeContext.PersonalProfiles.Add(profile);
            await writeContext.SaveChangesAsync();
        }

        await using CareerDbContext readContext = Fixture.CreateContext();
        PersonalProfile? reloaded = await readContext.PersonalProfiles.SingleOrDefaultAsync(p => p.Id == profile.Id);

        Assert.NotNull(reloaded);
        Assert.Equal("Ada", reloaded.FirstName);
        Assert.Equal("Lovelace", reloaded.LastName);
        Assert.Equal("ada@example.com", reloaded.Email);
        Assert.Null(reloaded.Location);
        Assert.Null(reloaded.LinkedIn);
        Assert.Null(reloaded.GitHub);
        Assert.Null(reloaded.Website);
        Assert.Null(reloaded.YearsOfExperience);
        Assert.Null(reloaded.CurrentRole);
        Assert.Null(reloaded.ProfilePicture);
        Assert.Null(reloaded.UpdatedAt);
        Assert.Empty(reloaded.Experiences);
        Assert.Empty(reloaded.Certifications);
        Assert.Empty(reloaded.Educations);
        Assert.Empty(reloaded.Languages);
        Assert.Empty(reloaded.Articles);
        Assert.Empty(reloaded.Talks);
    }

    [Fact]
    public async Task ExperienceWithOnlyRequiredFields_PersistedThenReloaded_OptionalFieldsAreNullNotErrors()
    {
        PersonalProfile profile = PersonalProfile.Create("Grace", "Hopper", "Engineer", "Compiler pioneer.", "grace@example.com");
        Company company = Company.Create("Independent");
        Experience experience = Experience.Create(company, "Engineer", new DateOnly(2020, 1, 1), current: true);
        profile.AddExperience(experience);

        await using (CareerDbContext writeContext = Fixture.CreateContext())
        {
            writeContext.PersonalProfiles.Add(profile);
            await writeContext.SaveChangesAsync();
        }

        await using CareerDbContext readContext = Fixture.CreateContext();
        Experience reloaded = await readContext.Experiences.Include(e => e.Company).SingleAsync(e => e.Id == experience.Id);

        Assert.Equal("Engineer", reloaded.Title);
        Assert.True(reloaded.Current);
        Assert.Null(reloaded.EndDate);
        Assert.Null(reloaded.EmploymentType);
        Assert.Null(reloaded.Summary);
        Assert.Null(reloaded.BusinessDomain);
        Assert.Null(reloaded.ArchitectureOverview);
        Assert.Null(reloaded.TeamSize);
        Assert.Null(reloaded.Methodology);
        Assert.Null(reloaded.AchievementsSummary);
        Assert.Equal("Independent", reloaded.Company.Name);
        Assert.Null(reloaded.Company.Industry);
        Assert.Null(reloaded.Company.Country);
    }
}
