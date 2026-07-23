using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Version-Controlled Schema Evolution — "Schema rebuilt from
/// history" scenario from career-persistence-schema/spec.md. The fixture
/// already applies the full migration history to a clean container in
/// <c>InitializeAsync</c> (not <c>EnsureCreated</c>) — every other test in
/// this project already relies on that. This class asserts, explicitly and
/// directly, that the applied history is exactly the versioned migration
/// set and that the current C# model has zero drift from it.
/// </summary>
public sealed class MigrationHistoryTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task AppliedMigrations_AfterMigratingCleanDatabase_ContainsInitialCreateWithNoPending()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        IEnumerable<string> applied = await context.Database.GetAppliedMigrationsAsync();
        IEnumerable<string> pending = await context.Database.GetPendingMigrationsAsync();

        Assert.Contains(applied, name => name.EndsWith("_InitialCreate", StringComparison.Ordinal));
        Assert.Empty(pending);
    }

    [Fact]
    public async Task CurrentModel_AfterApplyingHistory_HasNoUnmigratedChanges()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        // Reproduces the schema from a clean database via the versioned
        // migration history (fixture setup), then confirms the resulting
        // schema matches the current C# model exactly — i.e. the migration
        // history is complete and nothing was hand-edited out of sync.
        bool hasPendingModelChanges = context.Database.HasPendingModelChanges();

        Assert.False(hasPendingModelChanges);
    }
}
