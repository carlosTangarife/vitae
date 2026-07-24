namespace Vitae.Career.Infrastructure.Ingestion;

/// <summary>
/// Ingests a <see cref="CanonicalDataset"/> into the Career persistence store.
/// The operation is idempotent: re-running with unchanged source data creates
/// no duplicate rows, and re-running with a changed non-key field updates the
/// existing row in place (dedupe is by natural key, resolved against the
/// database — there are no unique DB indexes to rely on).
/// </summary>
public interface ICareerIngestionService
{
    Task<IngestionResult> IngestAsync(CanonicalDataset dataset, CancellationToken ct = default);
}
