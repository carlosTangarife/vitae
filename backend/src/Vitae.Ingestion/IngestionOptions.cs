namespace Vitae.Ingestion;

/// <summary>
/// Strongly-typed options for the ingestion CLI, bound from the
/// "<see cref="SectionName"/>" configuration section via the Options pattern
/// (<c>builder.Services.Configure&lt;IngestionOptions&gt;(...)</c>). Values are
/// supplied by configuration — environment variables, user-secrets, or the
/// git-ignored appsettings.Development.json — never hard-coded (see
/// docs/conventions.md §6).
/// </summary>
public sealed class IngestionOptions
{
    public const string SectionName = "Ingestion";

    /// <summary>
    /// Optional override for the canonical dataset path. When null or empty the
    /// CLI falls back to a positional command-line argument, and finally to the
    /// committed dataset copied next to the executable
    /// (<c>Data/career-data.json</c>).
    /// </summary>
    public string? DataFilePath { get; set; }

    /// <summary>
    /// Whether to apply pending EF Core migrations
    /// (<c>Database.MigrateAsync</c>) before ingesting. Defaults to true so a
    /// fresh database is schema-ready in one command.
    /// </summary>
    public bool ApplyMigrations { get; set; } = true;
}
