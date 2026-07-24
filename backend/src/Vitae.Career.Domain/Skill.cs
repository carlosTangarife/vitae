namespace Vitae.Career.Domain;

/// <summary>
/// A professional skill (technical or otherwise). See docs/domain-model.md
/// ("Skill"). Linked to <see cref="Experience"/> via
/// <see cref="ExperienceSkill"/>.
/// </summary>
public sealed class Skill
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Category { get; private set; }
    public string? Description { get; private set; }

    private Skill(Guid id, string name, string? category, string? description)
    {
        Id = id;
        Name = name;
        Category = category;
        Description = description;
    }

    public static Skill Create(string name, string? category = null, string? description = null)
    {
        Guard.AgainstNullOrWhiteSpace(name, "Skill.Name");

        return new Skill(Guid.NewGuid(), name, category, description);
    }

    /// <summary>
    /// Updates the mutable descriptive fields in place. <see cref="Name"/> is
    /// the natural key and is never changed here. Additive support for
    /// idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(string? category, string? description)
    {
        Category = category;
        Description = description;
    }
}
