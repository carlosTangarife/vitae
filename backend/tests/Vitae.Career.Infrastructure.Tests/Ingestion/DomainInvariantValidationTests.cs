using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Validation Against Domain Invariants — both scenarios from
/// career-data-ingestion/spec.md. An invalid record MUST be surfaced as a
/// reported error and skipped, never silently dropped and never allowed to
/// crash the whole run.
/// </summary>
public sealed class DomainInvariantValidationTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    // Scenario: Invalid record is reported and skipped (required-field violation).
    [Fact]
    public async Task ExperienceWithEmptyTitle_IsReportedInErrorsAndSkipped_WhileValidRecordsPersist()
    {
        CanonicalDataset dataset = LoadDataset("invalid-required-title.json");

        IngestionResult result = await IngestAsync(dataset);

        Assert.True(result.HasErrors);
        Assert.Contains(result.Errors, error => error.EntityType == "Experience");

        await using CareerDbContext context = Fixture.CreateContext();

        // The invalid experience was skipped; the valid one still persisted.
        Assert.Equal(1, await context.Experiences.CountAsync());
        Experience persisted = await context.Experiences.SingleAsync();
        Assert.Equal("Principal Engineer", persisted.Title);
    }

    // Scenario: Temporal invariant violation reported (StartDate after EndDate).
    [Fact]
    public async Task ExperienceWithStartDateAfterEndDate_IsReportedInErrors()
    {
        CanonicalDataset dataset = LoadDataset("invalid-temporal.json");

        IngestionResult result = await IngestAsync(dataset);

        Assert.True(result.HasErrors);
        Assert.Contains(result.Errors, error => error.EntityType == "Experience");

        await using CareerDbContext context = Fixture.CreateContext();

        // The invalid experience was rejected; the valid one still persisted.
        Assert.Equal(1, await context.Experiences.CountAsync());
    }
}
