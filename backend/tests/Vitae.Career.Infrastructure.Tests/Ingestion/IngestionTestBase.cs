using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Shared base for the Career-data ingestion integration tests. Reuses the
/// container-backed <see cref="PostgresContainerFixture"/> and the
/// reset-between-tests behavior of <see cref="IntegrationTestBase"/> (same
/// collection, one shared container) and adds two conveniences: loading a
/// synthetic fixture into a <c>CanonicalDataset</c> and running the ingestion
/// service against a fresh <see cref="CareerDbContext"/>.
/// </summary>
public abstract class IngestionTestBase(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    protected static CanonicalDataset LoadDataset(string fixtureFileName) =>
        CanonicalDatasetReader.ReadFromFile(IngestionFixtures.Resolve(fixtureFileName));

    protected static CanonicalDataset LoadDatasetFromJson(string fixtureFileName) =>
        CanonicalDatasetReader.ReadFromJson(File.ReadAllText(IngestionFixtures.Resolve(fixtureFileName)));

    /// <summary>
    /// Runs the ingestion service against a fresh context (each run gets its
    /// own <see cref="CareerDbContext"/>, so re-run tests exercise real
    /// cross-context idempotency, not first-level-cache identity).
    /// </summary>
    protected async Task<IngestionResult> IngestAsync(CanonicalDataset dataset)
    {
        await using CareerDbContext context = Fixture.CreateContext();
        ICareerIngestionService service = new CareerIngestionService(context);
        return await service.IngestAsync(dataset);
    }
}
