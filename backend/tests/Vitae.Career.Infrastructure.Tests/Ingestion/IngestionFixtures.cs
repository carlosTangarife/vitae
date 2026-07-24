namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Resolves the absolute path of a synthetic JSON ingestion fixture that the
/// build copies next to the test assembly (<c>Ingestion/Fixtures/*.json</c>,
/// marked <c>CopyToOutputDirectory=PreserveNewest</c> in the .csproj). The
/// fixtures are deliberately SYNTHETIC — they are NOT the author's real CV
/// data; they exist only to exercise each ingestion requirement.
/// </summary>
internal static class IngestionFixtures
{
    public static string Resolve(string fixtureFileName) =>
        System.IO.Path.Combine(AppContext.BaseDirectory, "Ingestion", "Fixtures", fixtureFileName);
}
