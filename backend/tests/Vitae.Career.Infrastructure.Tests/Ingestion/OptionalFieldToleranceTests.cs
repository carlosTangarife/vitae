using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Optional-Field Tolerance — "Current experience without an end
/// date" scenario from career-data-ingestion/spec.md, exercised alongside a
/// company that has no website. Missing optional fields MUST NOT fail
/// ingestion.
/// </summary>
public sealed class OptionalFieldToleranceTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    [Fact]
    public async Task CurrentExperienceWithNullEndDate_AndCompanyWithoutWebsite_AreAcceptedAndPersisted()
    {
        // Exercises the JSON-string reader entry point in addition to the file one.
        CanonicalDataset dataset = LoadDatasetFromJson("optional-missing.json");

        IngestionResult result = await IngestAsync(dataset);

        Assert.False(result.HasErrors);

        await using CareerDbContext context = Fixture.CreateContext();

        Experience experience = await context.Experiences.SingleAsync();
        Assert.True(experience.Current);
        Assert.Null(experience.EndDate);

        Company company = await context.Companies.SingleAsync();
        Assert.Null(company.Website);
    }
}
