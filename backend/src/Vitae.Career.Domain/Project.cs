namespace Vitae.Career.Domain;

/// <summary>
/// A concrete project delivered within an <see cref="Experience"/>. See
/// docs/domain-model.md ("Project"). MUST belong to exactly one Experience —
/// enforced by requiring a non-null <see cref="Experience"/> at creation.
/// </summary>
public sealed class Project
{
    private readonly List<Responsibility> _responsibilities = [];
    private readonly List<Achievement> _achievements = [];
    private readonly List<ProjectTechnology> _technologies = [];

    public Guid Id { get; }
    public Experience Experience { get; }
    public string Name { get; }
    public string? Description { get; private set; }
    public string? BusinessProblem { get; private set; }
    public string? Solution { get; private set; }

    /// <summary>Free-text field — design.md decision #3 (not a lookup entity).</summary>
    public string? Architecture { get; private set; }

    public string? BusinessImpact { get; private set; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public string? Repository { get; private set; }
    public string? Demo { get; private set; }
    public string? Status { get; private set; }

    public IReadOnlyList<Responsibility> Responsibilities => _responsibilities;
    public IReadOnlyList<Achievement> Achievements => _achievements;
    public IReadOnlyList<ProjectTechnology> Technologies => _technologies;

    /// <summary>
    /// EF Core materialization-only constructor — see the equivalent remark
    /// on <see cref="Experience"/>'s parameterless constructor. EF Core
    /// cannot bind a constructor parameter to the <see cref="Experience"/>
    /// navigation, so this parameterless constructor is what EF selects;
    /// every property (including <see cref="Experience"/>) is then set via
    /// backing-field reflection.
    /// </summary>
    private Project()
    {
        Experience = null!;
        Name = null!;
    }

    private Project(
        Guid id,
        Experience experience,
        string name,
        string? description,
        string? businessProblem,
        string? solution,
        string? architecture,
        string? businessImpact,
        DateOnly? startDate,
        DateOnly? endDate,
        string? repository,
        string? demo,
        string? status)
    {
        Id = id;
        Experience = experience;
        Name = name;
        Description = description;
        BusinessProblem = businessProblem;
        Solution = solution;
        Architecture = architecture;
        BusinessImpact = businessImpact;
        StartDate = startDate;
        EndDate = endDate;
        Repository = repository;
        Demo = demo;
        Status = status;
    }

    public static Project Create(
        Experience experience,
        string name,
        string? description = null,
        string? businessProblem = null,
        string? solution = null,
        string? architecture = null,
        string? businessImpact = null,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? repository = null,
        string? demo = null,
        string? status = null)
    {
        Guard.AgainstNull(experience, "Project.Experience");
        Guard.AgainstNullOrWhiteSpace(name, "Project.Name");

        var project = new Project(
            Guid.NewGuid(),
            experience,
            name,
            description,
            businessProblem,
            solution,
            architecture,
            businessImpact,
            startDate,
            endDate,
            repository,
            demo,
            status);

        experience.AddProject(project);
        return project;
    }

    /// <summary>
    /// Updates the mutable fields in place. The natural key
    /// (Experience + Name) is never changed here. Additive support for
    /// idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(
        string? description,
        string? businessProblem,
        string? solution,
        string? architecture,
        string? businessImpact,
        DateOnly? startDate,
        DateOnly? endDate,
        string? repository,
        string? demo,
        string? status)
    {
        Description = description;
        BusinessProblem = businessProblem;
        Solution = solution;
        Architecture = architecture;
        BusinessImpact = businessImpact;
        StartDate = startDate;
        EndDate = endDate;
        Repository = repository;
        Demo = demo;
        Status = status;
    }

    internal void AddResponsibility(Responsibility responsibility)
    {
        Guard.AgainstNull(responsibility, nameof(responsibility));
        _responsibilities.Add(responsibility);
    }

    internal void AddAchievement(Achievement achievement)
    {
        Guard.AgainstNull(achievement, nameof(achievement));
        _achievements.Add(achievement);
    }

    public void AddTechnology(
        Technology technology,
        int? yearsUsed = null,
        string? role = null,
        string? level = null,
        string? notes = null)
    {
        Guard.AgainstNull(technology, nameof(technology));

        if (_technologies.Any(link => link.TechnologyId == technology.Id))
        {
            throw new DomainValidationException(
                $"Project already has a Technology link for TechnologyId '{technology.Id}'.");
        }

        _technologies.Add(new ProjectTechnology(Id, technology.Id, yearsUsed, role, level, notes));
    }
}
