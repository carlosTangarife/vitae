using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Testcontainers.PostgreSql;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// A <see cref="WebApplicationFactory{TEntryPoint}"/> that boots the real
/// Minimal-API host for the profile-read-api integration tests with two
/// deliberate overrides:
/// <list type="number">
///   <item>the hosting environment is forced to <c>Development</c> so the
///   .NET 10 <c>MapOpenApi</c> endpoint (Development-only) is mapped — exercised
///   by the OpenAPI Documentation requirement; and</item>
///   <item>the Testcontainers connection string is injected into configuration
///   under the <c>ConnectionStrings:Career</c> key via an in-memory source, so
///   the host resolves the database through the exact
///   <c>Configuration.GetConnectionString("Career")</c> path
///   (docs/conventions.md §6) that task 4.2 will wire up — no environment
///   variables, no committed secrets.</item>
/// </list>
/// </summary>
public sealed class ProfileApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            // Added last so it wins over appsettings.json / appsettings.Development.json.
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Career"] = connectionString,
            });
        });
    }
}

/// <summary>
/// Starts ONE real PostgreSQL container (pinned <c>postgres:17-alpine</c> — the
/// same STANDARD, non-pgvector image the PR1/PR2 persistence tests use, since
/// this iteration's schema has no AI-context objects) for the whole test
/// collection, applies the full EF Core migration history to it once (the
/// read-only API never migrates, so the test owns schema creation), and hosts a
/// single <see cref="ProfileApiFactory"/> bound to that container. A per-test
/// reset helper truncates application data so each test starts from an empty
/// schema without paying container-startup cost per test.
/// </summary>
public sealed class ProfileApiFixture : IAsyncLifetime
{
    private PostgreSqlContainer _container = null!;
    private ProfileApiFactory _factory = null!;

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("vitae_api_test")
            .WithUsername("vitae")
            .WithPassword("vitae")
            .Build();

        await _container.StartAsync();

        // The read-only API does not migrate — the test provisions the schema.
        await using CareerDbContext context = CreateContext();
        await context.Database.MigrateAsync();

        _factory = new ProfileApiFactory(ConnectionString);
    }

    public async Task DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    /// <summary>An HTTP client wired to the container-backed, Development host.</summary>
    public HttpClient CreateClient() => _factory.CreateClient();

    public CareerDbContext CreateContext()
    {
        DbContextOptionsBuilder<CareerDbContext> optionsBuilder = new();
        optionsBuilder.UseNpgsql(ConnectionString);

        return new CareerDbContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Truncates every application table (everything except EF's own
    /// <c>__EFMigrationsHistory</c> bookkeeping table) so each test starts from
    /// a clean, empty schema without re-provisioning the container.
    /// </summary>
    public async Task ResetDatabaseAsync()
    {
        await using NpgsqlConnection connection = new(ConnectionString);
        await connection.OpenAsync();

        List<string> tableNames = [];
        await using (NpgsqlCommand listTables = new(
            """
            SELECT table_name FROM information_schema.tables
            WHERE table_schema = 'public' AND table_name <> '__EFMigrationsHistory'
            """,
            connection))
        await using (var reader = await listTables.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                tableNames.Add(reader.GetString(0));
            }
        }

        if (tableNames.Count == 0)
        {
            return;
        }

        string quotedTables = string.Join(", ", tableNames.Select(name => $"\"{name}\""));
        await using NpgsqlCommand truncate = new($"TRUNCATE TABLE {quotedTables} RESTART IDENTITY CASCADE;", connection);
        await truncate.ExecuteNonQueryAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class ProfileApiCollection : ICollectionFixture<ProfileApiFixture>
{
    public const string Name = "Profile API collection";
}
