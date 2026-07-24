using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: No AI-Context Schema Objects — "Schema inspection finds no
/// vector objects" scenario from career-persistence-schema/spec.md. Inspects
/// the REAL migrated schema (not just the C# model) for the pgvector
/// extension, any <c>vector</c>-typed column, and any AI/Resume-context
/// table name.
/// </summary>
public sealed class NoAiContextSchemaObjectsTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Schema_HasNoPgvectorExtensionInstalled()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        List<string> installedExtensions = await context.Database
            .SqlQuery<string>($"SELECT extname AS \"Value\" FROM pg_extension")
            .ToListAsync();

        Assert.DoesNotContain(installedExtensions, name => name.Equals("vector", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Schema_HasNoVectorTypedColumn()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        List<string> vectorColumns = await context.Database
            .SqlQuery<string>(
                $"""
                SELECT table_name || '.' || column_name AS "Value"
                FROM information_schema.columns
                WHERE table_schema = 'public' AND udt_name = 'vector'
                """)
            .ToListAsync();

        Assert.Empty(vectorColumns);
    }

    [Fact]
    public async Task Schema_HasNoAiOrResumeContextTables()
    {
        string[] forbiddenTableNameFragments = ["embedding", "conversation", "knowledgenode", "resumematch", "jobdescription", "prompttemplate"];

        await using CareerDbContext context = Fixture.CreateContext();

        List<string> tableNames = await context.Database
            .SqlQuery<string>(
                $"""
                SELECT table_name AS "Value" FROM information_schema.tables
                WHERE table_schema = 'public' AND table_name <> '__EFMigrationsHistory'
                """)
            .ToListAsync();

        Assert.NotEmpty(tableNames);

        foreach (string forbiddenFragment in forbiddenTableNameFragments)
        {
            Assert.DoesNotContain(
                tableNames,
                tableName => tableName.Contains(forbiddenFragment, StringComparison.OrdinalIgnoreCase));
        }
    }
}
