namespace Vitae.Career.Domain;

/// <summary>
/// A spoken/written language and proficiency level. See
/// docs/domain-model.md ("Language"). A standalone supporting record attached
/// to <see cref="PersonalProfile"/> — the profile MUST remain valid with zero
/// languages (Requirement: Supporting Profile Records Are Independently
/// Optional).
/// </summary>
public sealed class Language
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Level { get; private set; }

    private Language(Guid id, string name, string? level)
    {
        Id = id;
        Name = name;
        Level = level;
    }

    public static Language Create(string name, string? level = null)
    {
        Guard.AgainstNullOrWhiteSpace(name, "Language.Name");

        return new Language(Guid.NewGuid(), name, level);
    }

    /// <summary>
    /// Updates the mutable proficiency level in place. <see cref="Name"/> is
    /// the natural key and is never changed here. Additive support for
    /// idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(string? level) => Level = level;
}
