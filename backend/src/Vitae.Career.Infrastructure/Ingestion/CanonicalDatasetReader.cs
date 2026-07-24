using System.Text.Json;

namespace Vitae.Career.Infrastructure.Ingestion;

/// <summary>
/// Deserializes the canonical Career source data into a <see cref="CanonicalDataset"/>.
/// Property matching is case-insensitive so the camelCase JSON (e.g.
/// <c>companyKey</c>, <c>officialWebsite</c>) binds to the PascalCase DTO
/// members without per-property attributes. <c>DateOnly</c> / <c>DateOnly?</c>
/// are read natively by System.Text.Json on .NET 10 (ISO <c>yyyy-MM-dd</c>).
/// </summary>
public static class CanonicalDatasetReader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static CanonicalDataset ReadFromJson(string json) =>
        JsonSerializer.Deserialize<CanonicalDataset>(json, Options) ?? new CanonicalDataset();

    public static CanonicalDataset ReadFromFile(string path) =>
        ReadFromJson(File.ReadAllText(path));
}
