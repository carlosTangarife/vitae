namespace Vitae.Career.Domain;

/// <summary>
/// A role held at a <see cref="Company"/>. See docs/domain-model.md
/// ("Experience"). Enforces the Experience Temporal Invariants requirement:
/// <c>EndDate</c> null when <c>Current</c> is true; <c>Current = false</c>
/// requires <c>EndDate</c> set; when both dates are present, <c>StartDate</c>
/// MUST NOT be after <c>EndDate</c>.
/// </summary>
public sealed class Experience
{
    private readonly List<Project> _projects = [];
    private readonly List<ExperienceSkill> _skills = [];

    public Guid Id { get; }
    public Company Company { get; }
    public string Title { get; }
    public string? EmploymentType { get; private set; }
    public DateOnly StartDate { get; }
    public DateOnly? EndDate { get; private set; }
    public bool Current { get; private set; }
    public string? Summary { get; private set; }

    /// <summary>Free-text field — design.md decision #3 (not a lookup entity).</summary>
    public string? BusinessDomain { get; private set; }

    public string? ArchitectureOverview { get; private set; }
    public int? TeamSize { get; private set; }
    public string? Methodology { get; private set; }
    public string? AchievementsSummary { get; private set; }

    public IReadOnlyList<Project> Projects => _projects;
    public IReadOnlyList<ExperienceSkill> Skills => _skills;

    /// <summary>
    /// EF Core materialization-only constructor. EF Core's constructor-binding
    /// convention cannot bind a constructor parameter to a navigation
    /// property (<see cref="Company"/>) — confirmed empirically via
    /// `dotnet ef migrations add`, which failed against the single
    /// all-scalar-plus-navigation constructor below with "Cannot bind
    /// 'company' ... Navigations to related entities ... cannot be bound."
    /// This parameterless constructor is never called by domain code (there
    /// is no public/internal factory that uses it); EF Core selects it and
    /// then sets every property — including <see cref="Company"/> — via
    /// reflection on each auto-property's backing field, exactly as it does
    /// for any other property without a matching constructor parameter.
    /// </summary>
    private Experience()
    {
        Company = null!;
        Title = null!;
    }

    private Experience(
        Guid id,
        Company company,
        string title,
        string? employmentType,
        DateOnly startDate,
        DateOnly? endDate,
        bool current,
        string? summary,
        string? businessDomain,
        string? architectureOverview,
        int? teamSize,
        string? methodology,
        string? achievementsSummary)
    {
        Id = id;
        Company = company;
        Title = title;
        EmploymentType = employmentType;
        StartDate = startDate;
        EndDate = endDate;
        Current = current;
        Summary = summary;
        BusinessDomain = businessDomain;
        ArchitectureOverview = architectureOverview;
        TeamSize = teamSize;
        Methodology = methodology;
        AchievementsSummary = achievementsSummary;
    }

    public static Experience Create(
        Company company,
        string title,
        DateOnly startDate,
        bool current,
        DateOnly? endDate = null,
        string? employmentType = null,
        string? summary = null,
        string? businessDomain = null,
        string? architectureOverview = null,
        int? teamSize = null,
        string? methodology = null,
        string? achievementsSummary = null)
    {
        Guard.AgainstNull(company, "Experience.Company");
        Guard.AgainstNullOrWhiteSpace(title, "Experience.Title");

        if (current && endDate is not null)
        {
            throw new DomainValidationException("A current Experience must not have an EndDate.");
        }

        if (!current && endDate is null)
        {
            throw new DomainValidationException("A non-current Experience requires an EndDate.");
        }

        if (endDate is not null && startDate > endDate.Value)
        {
            throw new DomainValidationException("Experience.StartDate must not be after EndDate.");
        }

        return new Experience(
            Guid.NewGuid(),
            company,
            title,
            employmentType,
            startDate,
            endDate,
            current,
            summary,
            businessDomain,
            architectureOverview,
            teamSize,
            methodology,
            achievementsSummary);
    }

    /// <summary>
    /// Updates the mutable fields in place, re-validating the Experience
    /// temporal invariant against the (immutable) <see cref="StartDate"/>
    /// exactly as <see cref="Create"/> does — the natural key
    /// (Company + Title + StartDate) is never changed here. Additive support
    /// for idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(
        bool current,
        DateOnly? endDate,
        string? employmentType,
        string? summary,
        string? businessDomain,
        string? architectureOverview,
        int? teamSize,
        string? methodology,
        string? achievementsSummary)
    {
        if (current && endDate is not null)
        {
            throw new DomainValidationException("A current Experience must not have an EndDate.");
        }

        if (!current && endDate is null)
        {
            throw new DomainValidationException("A non-current Experience requires an EndDate.");
        }

        if (endDate is not null && StartDate > endDate.Value)
        {
            throw new DomainValidationException("Experience.StartDate must not be after EndDate.");
        }

        Current = current;
        EndDate = endDate;
        EmploymentType = employmentType;
        Summary = summary;
        BusinessDomain = businessDomain;
        ArchitectureOverview = architectureOverview;
        TeamSize = teamSize;
        Methodology = methodology;
        AchievementsSummary = achievementsSummary;
    }

    internal void AddProject(Project project)
    {
        Guard.AgainstNull(project, nameof(project));
        _projects.Add(project);
    }

    public void AddSkill(Skill skill, string? level = null, int? years = null)
    {
        Guard.AgainstNull(skill, nameof(skill));

        if (_skills.Any(link => link.SkillId == skill.Id))
        {
            throw new DomainValidationException(
                $"Experience already has a Skill link for SkillId '{skill.Id}'.");
        }

        _skills.Add(new ExperienceSkill(Id, skill.Id, level, years));
    }
}
