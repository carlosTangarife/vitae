namespace Vitae.Career.Domain;

/// <summary>
/// A responsibility owned within a <see cref="Project"/>. See
/// docs/domain-model.md ("Responsibility"). MUST belong to exactly one
/// Project — enforced by requiring a non-null <see cref="Project"/> at
/// creation. Carries a display <see cref="Order"/>.
/// </summary>
public sealed class Responsibility
{
    public Guid Id { get; }
    public Project Project { get; }
    public string Description { get; private set; }
    public string? Category { get; private set; }
    public int Order { get; }

    /// <summary>
    /// EF Core materialization-only constructor — see the equivalent remark
    /// on <see cref="Experience"/>'s parameterless constructor. EF Core
    /// cannot bind a constructor parameter to the <see cref="Project"/>
    /// navigation.
    /// </summary>
    private Responsibility()
    {
        Project = null!;
        Description = null!;
    }

    private Responsibility(Guid id, Project project, string description, string? category, int order)
    {
        Id = id;
        Project = project;
        Description = description;
        Category = category;
        Order = order;
    }

    public static Responsibility Create(Project project, string description, int order, string? category = null)
    {
        Guard.AgainstNull(project, "Responsibility.Project");
        Guard.AgainstNullOrWhiteSpace(description, "Responsibility.Description");
        Guard.AgainstNegative(order, "Responsibility.Order");

        var responsibility = new Responsibility(Guid.NewGuid(), project, description, category, order);
        project.AddResponsibility(responsibility);
        return responsibility;
    }

    /// <summary>
    /// Updates the mutable fields in place, re-validating the required
    /// <see cref="Description"/> exactly as <see cref="Create"/> does. The
    /// natural key (Project + Order) is never changed here. Additive support
    /// for idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(string description, string? category)
    {
        Guard.AgainstNullOrWhiteSpace(description, "Responsibility.Description");

        Description = description;
        Category = category;
    }
}
