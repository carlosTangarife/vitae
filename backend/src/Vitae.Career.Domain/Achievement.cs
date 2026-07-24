namespace Vitae.Career.Domain;

/// <summary>
/// A notable achievement within a <see cref="Project"/>. See
/// docs/domain-model.md ("Achievement"). MUST belong to exactly one Project —
/// enforced by requiring a non-null <see cref="Project"/> at creation.
/// </summary>
public sealed class Achievement
{
    public Guid Id { get; }
    public Project Project { get; }
    public string Title { get; }
    public string? Description { get; private set; }
    public string? BusinessImpact { get; private set; }
    public string? Metrics { get; private set; }

    /// <summary>
    /// EF Core materialization-only constructor — see the equivalent remark
    /// on <see cref="Experience"/>'s parameterless constructor. EF Core
    /// cannot bind a constructor parameter to the <see cref="Project"/>
    /// navigation (confirmed empirically: `dotnet ef migrations add` failed
    /// with "Cannot bind 'project' ... Navigations to related entities ...
    /// cannot be bound" before this constructor was added).
    /// </summary>
    private Achievement()
    {
        Project = null!;
        Title = null!;
    }

    private Achievement(
        Guid id,
        Project project,
        string title,
        string? description,
        string? businessImpact,
        string? metrics)
    {
        Id = id;
        Project = project;
        Title = title;
        Description = description;
        BusinessImpact = businessImpact;
        Metrics = metrics;
    }

    public static Achievement Create(
        Project project,
        string title,
        string? description = null,
        string? businessImpact = null,
        string? metrics = null)
    {
        Guard.AgainstNull(project, "Achievement.Project");
        Guard.AgainstNullOrWhiteSpace(title, "Achievement.Title");

        var achievement = new Achievement(Guid.NewGuid(), project, title, description, businessImpact, metrics);
        project.AddAchievement(achievement);
        return achievement;
    }

    /// <summary>
    /// Updates the mutable fields in place. The natural key (Project + Title)
    /// is never changed here. Additive support for idempotent ingestion
    /// re-runs.
    /// </summary>
    public void UpdateDetails(string? description, string? businessImpact, string? metrics)
    {
        Description = description;
        BusinessImpact = businessImpact;
        Metrics = metrics;
    }
}
