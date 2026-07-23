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
    public string? Category { get; }
    public string? Description { get; }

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
}
