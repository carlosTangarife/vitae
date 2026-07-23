using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Starts ONE real PostgreSQL container (pinned <c>postgres:17-alpine</c> —
/// a STANDARD image, deliberately not a pgvector image: this iteration's
/// schema has no AI-context objects) for the whole test collection, applies
/// the full EF Core migration history to it once, and exposes a helper to
/// reset table data between tests so each test starts from an empty schema
/// (Requirement: Empty-State Queryability) without paying container-startup
/// cost per test.
/// </summary>
public sealed class PostgresContainerFixture : IAsyncLifetime
{
    private PostgreSqlContainer _container = null!;

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("vitae_career_test")
            .WithUsername("vitae")
            .WithPassword("vitae")
            .Build();

        await _container.StartAsync();

        await using CareerDbContext context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    public CareerDbContext CreateContext()
    {
        DbContextOptionsBuilder<CareerDbContext> optionsBuilder = new();
        optionsBuilder.UseNpgsql(ConnectionString);

        return new CareerDbContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Truncates every application table (everything except EF's own
    /// <c>__EFMigrationsHistory</c> bookkeeping table) so each test starts
    /// from a clean, empty schema without re-provisioning the container.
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
public sealed class PostgresCollection : ICollectionFixture<PostgresContainerFixture>
{
    public const string Name = "Postgres collection";
}
