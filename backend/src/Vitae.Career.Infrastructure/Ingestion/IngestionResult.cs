namespace Vitae.Career.Infrastructure.Ingestion;

/// <summary>
/// Outcome of a single ingestion run. <see cref="PersistedCounts"/> reports, per
/// entity type, how many source records were successfully validated and
/// persisted (created or updated in place); records skipped because they
/// violated a domain invariant are NOT counted and instead appear in
/// <see cref="Errors"/>.
/// </summary>
public sealed class IngestionResult(
    IReadOnlyDictionary<string, int> persistedCounts,
    IReadOnlyList<IngestionError> errors)
{
    public IReadOnlyDictionary<string, int> PersistedCounts { get; } = persistedCounts;

    public IReadOnlyList<IngestionError> Errors { get; } = errors;

    public bool HasErrors => Errors.Count > 0;
}

/// <summary>
/// A single source record that could not be ingested because it violated a
/// Career domain invariant. The offending record was skipped; the run
/// continued.
/// </summary>
public sealed record IngestionError(string EntityType, string Identifier, string Reason);
