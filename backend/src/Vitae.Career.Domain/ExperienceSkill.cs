namespace Vitae.Career.Domain;

/// <summary>
/// Many-to-many join between <see cref="Experience"/> and <see cref="Skill"/>
/// with metadata. See docs/domain-model.md ("ExperienceSkill"). Created
/// exclusively via <see cref="Experience.AddSkill"/>, which enforces the
/// "MUST NOT permit a duplicate pair" invariant from the career domain model
/// spec (Requirement: Technology and Skill Associations With Metadata).
/// </summary>
public sealed class ExperienceSkill
{
    public Guid ExperienceId { get; }
    public Guid SkillId { get; }
    public string? Level { get; }
    public int? Years { get; }

    internal ExperienceSkill(Guid experienceId, Guid skillId, string? level, int? years)
    {
        ExperienceId = experienceId;
        SkillId = skillId;
        Level = level;
        Years = years;
    }
}
