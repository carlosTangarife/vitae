using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Parent-Before-Child Ordering — "Dependent entity created
/// after its parent" scenario from career-data-ingestion/spec.md. Verified by
/// its observable effect: after ingestion, the child <c>Project</c> exists and
/// its foreign key resolves to the parent <c>Experience</c> without a
/// referential-integrity violation.
/// </summary>
public sealed class ParentBeforeChildOrderingTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    [Fact]
    public async Task ProjectUnderExperience_BothPersist_AndProjectForeignKeyResolvesToItsExperience()
    {
        CanonicalDataset dataset = LoadDataset("full-dataset.json");

        IngestionResult result = await IngestAsync(dataset);

        Assert.False(result.HasErrors);

        await using CareerDbContext context = Fixture.CreateContext();

        Experience experience = await context.Experiences
            .SingleAsync(e => e.Title == "Principal Engineer");

        Project project = await context.Projects
            .Include(p => p.Experience)
            .SingleAsync(p => p.Name == "Platform Rebuild");

        // The parent existed before the child insert executed, so the child's
        // FK resolves to it rather than dangling / throwing.
        Assert.Equal(experience.Id, project.Experience.Id);
    }
}
