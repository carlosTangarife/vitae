namespace Vitae.Career.Domain;

/// <summary>
/// A technology (language, framework, tool, platform). See
/// docs/domain-model.md ("Technology"). Linked to <see cref="Project"/> via
/// <see cref="ProjectTechnology"/>.
/// </summary>
public sealed class Technology
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Category { get; private set; }
    public string? OfficialWebsite { get; private set; }
    public string? Description { get; private set; }

    private Technology(Guid id, string name, string? category, string? officialWebsite, string? description)
    {
        Id = id;
        Name = name;
        Category = category;
        OfficialWebsite = officialWebsite;
        Description = description;
    }

    public static Technology Create(
        string name,
        string? category = null,
        string? officialWebsite = null,
        string? description = null)
    {
        Guard.AgainstNullOrWhiteSpace(name, "Technology.Name");

        return new Technology(Guid.NewGuid(), name, category, officialWebsite, description);
    }

    /// <summary>
    /// Updates the mutable descriptive fields in place. <see cref="Name"/> is
    /// the natural key and is never changed here. Additive support for
    /// idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(string? category, string? officialWebsite, string? description)
    {
        Category = category;
        OfficialWebsite = officialWebsite;
        Description = description;
    }
}
