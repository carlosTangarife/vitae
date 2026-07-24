using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Ingestion;

// ---------------------------------------------------------------------------
// Vitae ingestion CLI (PR2 "ingestion command").
//
// A .NET 10 Generic Host console app that loads the canonical Career dataset
// and persists it through CareerIngestionService. Configuration follows
// docs/conventions.md §6: the connection string value is read from
// IConfiguration (ConnectionStrings:Career) — sourced from the
// ConnectionStrings__Career environment variable in production (App Runner) or
// from user-secrets / the git-ignored appsettings.Development.json locally —
// and is NEVER hard-coded or committed.
// ---------------------------------------------------------------------------

// The connection-string key reused across the codebase (docs/conventions.md §6:
// `builder.Configuration.GetConnectionString("Career")`).
const string careerConnectionStringName = "Career";

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// Options pattern — bind the "Ingestion" section from configuration
// (config file / env vars / user-secrets), consumed below via IOptions<T>.
builder.Services.Configure<IngestionOptions>(
    builder.Configuration.GetSection(IngestionOptions.SectionName));

// Register the Career persistence gateway against PostgreSQL. The connection
// string is resolved from configuration only; a missing value fails fast with a
// clear, actionable message rather than a null-reference deep inside Npgsql.
builder.Services.AddDbContext<CareerDbContext>(options =>
{
    string? connectionString = builder.Configuration.GetConnectionString(careerConnectionStringName);
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            $"Connection string '{careerConnectionStringName}' is not configured. Provide it via the " +
            "ConnectionStrings__Career environment variable, user-secrets, or appsettings.Development.json.");
    }

    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<ICareerIngestionService, CareerIngestionService>();

using IHost host = builder.Build();

using IServiceScope scope = host.Services.CreateScope();
IServiceProvider services = scope.ServiceProvider;

IngestionOptions ingestionOptions = services.GetRequiredService<IOptions<IngestionOptions>>().Value;
CareerDbContext dbContext = services.GetRequiredService<CareerDbContext>();
ICareerIngestionService ingestionService = services.GetRequiredService<ICareerIngestionService>();

string datasetPath = ResolveDatasetPath(args, ingestionOptions);
Console.WriteLine($"Vitae ingestion — reading canonical dataset from: {datasetPath}");

CanonicalDataset dataset = CanonicalDatasetReader.ReadFromFile(datasetPath);

if (ingestionOptions.ApplyMigrations)
{
    Console.WriteLine("Applying pending EF Core migrations...");
    await dbContext.Database.MigrateAsync();
}

IngestionResult result = await ingestionService.IngestAsync(dataset);

PrintSummary(result);

return result.HasErrors ? 1 : 0;

// ---------------------------------------------------------------------------
// Local helpers.
// ---------------------------------------------------------------------------

// Resolves the dataset path: explicit positional CLI argument, then the
// configured Ingestion:DataFilePath, then the committed canonical dataset that
// is copied next to the executable at build time (Data/career-data.json).
static string ResolveDatasetPath(string[] commandLineArgs, IngestionOptions options)
{
    string? fromArgs = commandLineArgs.FirstOrDefault(arg => !arg.StartsWith('-'));
    if (!string.IsNullOrWhiteSpace(fromArgs))
    {
        return fromArgs;
    }

    if (!string.IsNullOrWhiteSpace(options.DataFilePath))
    {
        return options.DataFilePath;
    }

    return Path.Combine(AppContext.BaseDirectory, "Data", "career-data.json");
}

// Prints a clear, per-type summary of what was persisted plus any errors.
static void PrintSummary(IngestionResult ingestionResult)
{
    Console.WriteLine();
    Console.WriteLine("Ingestion summary — records persisted per type:");
    foreach ((string entityType, int count) in
             ingestionResult.PersistedCounts.OrderBy(pair => pair.Key, StringComparer.Ordinal))
    {
        Console.WriteLine($"  {entityType,-20} {count}");
    }

    Console.WriteLine($"  {"TOTAL",-20} {ingestionResult.PersistedCounts.Values.Sum()}");

    if (ingestionResult.HasErrors)
    {
        Console.WriteLine();
        Console.WriteLine($"Errors ({ingestionResult.Errors.Count}):");
        foreach (IngestionError error in ingestionResult.Errors)
        {
            Console.WriteLine($"  [{error.EntityType}] {error.Identifier}: {error.Reason}");
        }

        Console.WriteLine();
        Console.WriteLine("Ingestion completed WITH ERRORS.");
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine("Ingestion completed successfully with zero errors.");
    }
}
