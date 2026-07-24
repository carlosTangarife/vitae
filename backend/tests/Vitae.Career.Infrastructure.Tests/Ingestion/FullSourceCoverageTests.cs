using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Full Source Coverage — both scenarios from
/// career-data-ingestion/spec.md.
/// </summary>
public sealed class FullSourceCoverageTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    // Scenario: Full ingestion run — a persisted record exists for every source record.
    [Fact]
    public async Task FullWellFormedDataset_PersistsARecordForEverySourceEntityType()
    {
        CanonicalDataset dataset = LoadDataset("full-dataset.json");

        IngestionResult result = await IngestAsync(dataset);

        Assert.False(result.HasErrors);

        // Every source entity type reports at least one persisted record.
        Assert.True(result.PersistedCounts["PersonalProfile"] > 0);
        Assert.True(result.PersistedCounts["Company"] > 0);
        Assert.True(result.PersistedCounts["Experience"] > 0);
        Assert.True(result.PersistedCounts["Project"] > 0);
        Assert.True(result.PersistedCounts["Responsibility"] > 0);
        Assert.True(result.PersistedCounts["Achievement"] > 0);
        Assert.True(result.PersistedCounts["Technology"] > 0);
        Assert.True(result.PersistedCounts["Skill"] > 0);
        Assert.True(result.PersistedCounts["Certification"] > 0);
        Assert.True(result.PersistedCounts["Education"] > 0);
        Assert.True(result.PersistedCounts["Language"] > 0);

        // And the same is observable in the database itself.
        await using CareerDbContext context = Fixture.CreateContext();
        Assert.True(await context.PersonalProfiles.CountAsync() > 0);
        Assert.True(await context.Companies.CountAsync() > 0);
        Assert.True(await context.Experiences.CountAsync() > 0);
        Assert.True(await context.Projects.CountAsync() > 0);
        Assert.True(await context.Responsibilities.CountAsync() > 0);
        Assert.True(await context.Achievements.CountAsync() > 0);
        Assert.True(await context.Technologies.CountAsync() > 0);
        Assert.True(await context.Skills.CountAsync() > 0);
        Assert.True(await context.ProjectTechnologies.CountAsync() > 0);
        Assert.True(await context.ExperienceSkills.CountAsync() > 0);
        Assert.True(await context.Certifications.CountAsync() > 0);
        Assert.True(await context.Educations.CountAsync() > 0);
        Assert.True(await context.Languages.CountAsync() > 0);
    }

    // Scenario: Source data with an entity type absent — completes with zero of that type persisted.
    [Fact]
    public async Task DatasetWithOptionalTypeAbsent_CompletesWithZeroOfThatTypePersisted()
    {
        CanonicalDataset dataset = LoadDataset("absent-certifications.json");

        IngestionResult result = await IngestAsync(dataset);

        Assert.False(result.HasErrors);

        await using CareerDbContext context = Fixture.CreateContext();
        Assert.Equal(0, await context.Certifications.CountAsync());

        // The rest of the source data still persisted.
        Assert.True(await context.Experiences.CountAsync() > 0);
        Assert.True(await context.Educations.CountAsync() > 0);
    }
}
