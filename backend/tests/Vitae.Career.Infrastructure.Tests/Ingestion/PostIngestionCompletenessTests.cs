using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Post-Ingestion Completeness Verification — "Retrieval confirms
/// no data loss" scenario from career-data-ingestion/spec.md. The full dataset
/// contains only valid records, so the retrieved count for every entity type
/// MUST equal that type's source record count (computed from the parsed
/// dataset, not hard-coded).
/// </summary>
public sealed class PostIngestionCompletenessTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    [Fact]
    public async Task AfterFullIngest_EachEntityTypeCountMatchesTheSourceRecordCount()
    {
        CanonicalDataset dataset = LoadDataset("full-dataset.json");

        int expectedCompanies = dataset.Companies.Count;
        int expectedTechnologies = dataset.Technologies.Count;
        int expectedSkills = dataset.Skills.Count;
        int expectedExperiences = dataset.Profile.Experiences.Count;
        int expectedProjects = dataset.Profile.Experiences.Sum(e => e.Projects.Count);
        int expectedResponsibilities = dataset.Profile.Experiences
            .SelectMany(e => e.Projects).Sum(p => p.Responsibilities.Count);
        int expectedAchievements = dataset.Profile.Experiences
            .SelectMany(e => e.Projects).Sum(p => p.Achievements.Count);
        int expectedProjectTechnologies = dataset.Profile.Experiences
            .SelectMany(e => e.Projects).Sum(p => p.Technologies.Count);
        int expectedExperienceSkills = dataset.Profile.Experiences.Sum(e => e.Skills.Count);
        int expectedCertifications = dataset.Profile.Certifications.Count;
        int expectedEducations = dataset.Profile.Educations.Count;
        int expectedLanguages = dataset.Profile.Languages.Count;
        int expectedArticles = dataset.Profile.Articles.Count;
        int expectedTalks = dataset.Profile.Talks.Count;

        await IngestAsync(dataset);

        await using CareerDbContext context = Fixture.CreateContext();
        Assert.Equal(1, await context.PersonalProfiles.CountAsync());
        Assert.Equal(expectedCompanies, await context.Companies.CountAsync());
        Assert.Equal(expectedTechnologies, await context.Technologies.CountAsync());
        Assert.Equal(expectedSkills, await context.Skills.CountAsync());
        Assert.Equal(expectedExperiences, await context.Experiences.CountAsync());
        Assert.Equal(expectedProjects, await context.Projects.CountAsync());
        Assert.Equal(expectedResponsibilities, await context.Responsibilities.CountAsync());
        Assert.Equal(expectedAchievements, await context.Achievements.CountAsync());
        Assert.Equal(expectedProjectTechnologies, await context.ProjectTechnologies.CountAsync());
        Assert.Equal(expectedExperienceSkills, await context.ExperienceSkills.CountAsync());
        Assert.Equal(expectedCertifications, await context.Certifications.CountAsync());
        Assert.Equal(expectedEducations, await context.Educations.CountAsync());
        Assert.Equal(expectedLanguages, await context.Languages.CountAsync());
        Assert.Equal(expectedArticles, await context.Articles.CountAsync());
        Assert.Equal(expectedTalks, await context.Talks.CountAsync());
    }
}
