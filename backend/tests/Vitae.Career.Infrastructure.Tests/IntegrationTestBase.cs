namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Shared base for every persistence-schema integration test: resets the
/// (shared, container-backed) database to empty before each test method so
/// tests never leak state into one another, without re-creating the
/// Testcontainers PostgreSQL instance per test.
/// </summary>
[Collection(PostgresCollection.Name)]
public abstract class IntegrationTestBase(PostgresContainerFixture fixture) : IAsyncLifetime
{
    protected PostgresContainerFixture Fixture { get; } = fixture;

    public Task InitializeAsync() => Fixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
