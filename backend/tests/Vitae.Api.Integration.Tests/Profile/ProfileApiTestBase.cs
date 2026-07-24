namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Shared base for every profile-read-api integration test: resets the
/// (shared, container-backed) database to empty before each test method so
/// tests never leak state into one another, without re-creating the
/// Testcontainers PostgreSQL instance per test. Mirrors the
/// <c>IntegrationTestBase</c> pattern from Vitae.Career.Infrastructure.Tests.
/// </summary>
[Collection(ProfileApiCollection.Name)]
public abstract class ProfileApiTestBase(ProfileApiFixture fixture) : IAsyncLifetime
{
    protected ProfileApiFixture Fixture { get; } = fixture;

    public Task InitializeAsync() => Fixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
