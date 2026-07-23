namespace Vitae.Career.Domain;

/// <summary>
/// Many-to-many join between <see cref="Project"/> and <see cref="Technology"/>
/// with metadata. See docs/domain-model.md ("ProjectTechnology"). Created
/// exclusively via <see cref="Project.AddTechnology"/>, which enforces the
/// "MUST NOT permit a duplicate pair" invariant from the career domain model
/// spec (Requirement: Technology and Skill Associations With Metadata).
/// </summary>
public sealed class ProjectTechnology
{
    public Guid ProjectId { get; }
    public Guid TechnologyId { get; }
    public int? YearsUsed { get; }
    public string? Role { get; }
    public string? Level { get; }
    public string? Notes { get; }

    internal ProjectTechnology(
        Guid projectId,
        Guid technologyId,
        int? yearsUsed,
        string? role,
        string? level,
        string? notes)
    {
        ProjectId = projectId;
        TechnologyId = technologyId;
        YearsUsed = yearsUsed;
        Role = role;
        Level = level;
        Notes = notes;
    }
}
