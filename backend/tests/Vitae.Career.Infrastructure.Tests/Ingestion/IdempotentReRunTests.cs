using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Idempotent Re-Runs — both scenarios from
/// career-data-ingestion/spec.md. Ids are client-generated Guids with no
/// unique DB index, so dedupe by natural key is the ingestion's own
/// responsibility; these tests pin that behavior.
/// </summary>
public sealed class IdempotentReRunTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    // Scenario: Re-run with unchanged source data — no duplicate records are created.
    [Fact]
    public async Task IngestingTheSameDatasetTwice_LeavesRowCountsIdentical()
    {
        CanonicalDataset dataset = LoadDataset("full-dataset.json");

        await IngestAsync(dataset);
        Dictionary<string, int> afterFirstRun = await SnapshotCountsAsync();

        await IngestAsync(dataset);
        Dictionary<string, int> afterSecondRun = await SnapshotCountsAsync();

        Assert.Equal(afterFirstRun, afterSecondRun);

        // Sanity: the first run actually persisted the expected records, so the
        // equality above is not comparing two empty snapshots.
        Assert.Equal(2, afterFirstRun["Companies"]);
        Assert.Equal(2, afterFirstRun["Experiences"]);
        Assert.Equal(2, afterFirstRun["Projects"]);
    }

    // Scenario: Re-run with an updated source field — updated value, no duplicate row.
    [Fact]
    public async Task ReRunWithOneChangedField_UpdatesPersistedValueWithoutDuplicatingTheRow()
    {
        await IngestAsync(LoadDataset("full-dataset.json"));
        await IngestAsync(LoadDataset("updated-field.json"));

        await using CareerDbContext context = Fixture.CreateContext();

        // Same natural key (Company + Title + StartDate) => still exactly one row.
        Assert.Equal(2, await context.Experiences.CountAsync());

        Experience experience = await context.Experiences
            .SingleAsync(e => e.Title == "Principal Engineer");
        Assert.Equal("Leads the platform group and the SRE guild.", experience.Summary);
    }

    private async Task<Dictionary<string, int>> SnapshotCountsAsync()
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
        };
    }
}
