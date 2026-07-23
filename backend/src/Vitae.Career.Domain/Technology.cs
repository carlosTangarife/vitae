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
    public string? Category { get; }
    public string? OfficialWebsite { get; }
    public string? Description { get; }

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
}
