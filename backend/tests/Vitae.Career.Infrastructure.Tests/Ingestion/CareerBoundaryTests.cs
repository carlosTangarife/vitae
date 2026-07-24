using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Requirement: Ingestion Stays Within the Career Boundary — "No out-of-scope
/// entities created" scenario from career-data-ingestion/spec.md. Ingestion
/// MUST NOT create any Resume &amp; Matching or AI/Conversation record.
/// <c>Document</c> is the only entity mapped in this context that bridges
/// toward the (deferred) AI/Conversation context, so a full ingestion run must
/// leave it empty and must populate only Career tables.
/// </summary>
public sealed class CareerBoundaryTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    [Fact]
    public async Task AfterFullIngest_NoOutOfScopeRecordsExist_ZeroDocumentsPersisted()
    {
        CanonicalDataset dataset = LoadDataset("full-dataset.json");

        await IngestAsync(dataset);

        await using CareerDbContext context = Fixture.CreateContext();

        // The AI-bridge entity is untouched by Career ingestion.
        Assert.Equal(0, await context.Documents.CountAsync());

        // Ingestion still populated the Career tables it is responsible for,
        // so the zero above is a real boundary signal, not an empty run.
        Assert.True(await context.PersonalProfiles.CountAsync() > 0);
        Assert.True(await context.Experiences.CountAsync() > 0);
    }
}
