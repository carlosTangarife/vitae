namespace Vitae.Career.Domain;

/// <summary>
/// An employer or client organization referenced by one or more
/// <see cref="Experience"/> records. See docs/domain-model.md ("Company").
/// </summary>
public sealed class Company
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Industry { get; }
    public string? Country { get; }
    public string? Website { get; }
    public string? Logo { get; }
    public string? Description { get; }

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
}
