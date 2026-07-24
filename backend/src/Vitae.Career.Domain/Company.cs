namespace Vitae.Career.Domain;

/// <summary>
/// An employer or client organization referenced by one or more
/// <see cref="Experience"/> records. See docs/domain-model.md ("Company").
/// </summary>
public sealed class Company
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Industry { get; private set; }
    public string? Country { get; private set; }
    public string? Website { get; private set; }
    public string? Logo { get; private set; }
    public string? Description { get; private set; }

    private Company(
        Guid id,
        string name,
        string? industry,
        string? country,
        string? website,
        string? logo,
        string? description)
    {
        Id = id;
        Name = name;
        Industry = industry;
        Country = country;
        Website = website;
        Logo = logo;
        Description = description;
    }

    public static Company Create(
        string name,
        string? industry = null,
        string? country = null,
        string? website = null,
        string? logo = null,
        string? description = null)
    {
        Guard.AgainstNullOrWhiteSpace(name, "Company.Name");

        return new Company(Guid.NewGuid(), name, industry, country, website, logo, description);
    }

    /// <summary>
    /// Updates the mutable descriptive fields in place. <see cref="Name"/> is
    /// the natural key and is never changed here. Additive support for
    /// idempotent ingestion re-runs (a corrected non-key field overwrites the
    /// stored value rather than creating a duplicate row).
    /// </summary>
    public void UpdateDetails(
        string? industry, string? country, string? website, string? logo, string? description)
    {
        Industry = industry;
        Country = country;
        Website = website;
        Logo = logo;
        Description = description;
    }
}
