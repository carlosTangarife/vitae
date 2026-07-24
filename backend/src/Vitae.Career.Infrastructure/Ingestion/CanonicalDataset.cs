namespace Vitae.Career.Infrastructure.Ingestion;

/// <summary>
/// Transport shapes for the canonical Career source data (the "organized career
/// data" ingested in iteration 1). These are deliberately dumb DTOs: they carry
/// exactly what the JSON holds and perform NO validation — every invariant is
/// enforced by the Career domain factories at ingestion time, so an invalid
/// source record surfaces as a reported <see cref="IngestionError"/> rather than
/// a malformed entity.
///
/// Every collection is guaranteed non-null (an absent or explicitly-null JSON
/// array deserializes to an empty list) so downstream ingestion code never has
/// to null-check a collection before enumerating it.
/// </summary>
public sealed record CanonicalDataset
{
    private readonly IReadOnlyList<CanonicalCompany> _companies = [];
    private readonly IReadOnlyList<CanonicalTechnology> _technologies = [];
    private readonly IReadOnlyList<CanonicalSkill> _skills = [];
    private readonly CanonicalProfile _profile = new();

    public IReadOnlyList<CanonicalCompany> Companies
    {
        get => _companies;
        init => _companies = value ?? [];
    }

    public IReadOnlyList<CanonicalTechnology> Technologies
    {
        get => _technologies;
        init => _technologies = value ?? [];
    }

    public IReadOnlyList<CanonicalSkill> Skills
    {
        get => _skills;
        init => _skills = value ?? [];
    }

    public CanonicalProfile Profile
    {
        get => _profile;
        init => _profile = value ?? new();
    }
}

/// <summary>Source company (catalog entity; natural key = <c>Name</c>).</summary>
public sealed record CanonicalCompany
{
    public string? Key { get; init; }
    public string? Name { get; init; }
    public string? Industry { get; init; }
    public string? Country { get; init; }
    public string? Website { get; init; }
    public string? Logo { get; init; }
    public string? Description { get; init; }
}

/// <summary>Source technology (catalog entity; natural key = <c>Name</c>).</summary>
public sealed record CanonicalTechnology
{
    public string? Key { get; init; }
    public string? Name { get; init; }
    public string? Category { get; init; }
    public string? OfficialWebsite { get; init; }
    public string? Description { get; init; }
}

/// <summary>Source skill (catalog entity; natural key = <c>Name</c>).</summary>
public sealed record CanonicalSkill
{
    public string? Key { get; init; }
    public string? Name { get; init; }
    public string? Category { get; init; }
    public string? Description { get; init; }
}

/// <summary>Source personal profile (aggregate root; natural key = <c>Email</c>).</summary>
public sealed record CanonicalProfile
{
    private readonly IReadOnlyList<CanonicalExperience> _experiences = [];
    private readonly IReadOnlyList<CanonicalCertification> _certifications = [];
    private readonly IReadOnlyList<CanonicalEducation> _educations = [];
    private readonly IReadOnlyList<CanonicalLanguage> _languages = [];
    private readonly IReadOnlyList<CanonicalArticle> _articles = [];
    private readonly IReadOnlyList<CanonicalTalk> _talks = [];

    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Headline { get; init; }
    public string? Summary { get; init; }
    public string? Email { get; init; }
    public string? Location { get; init; }
    public string? LinkedIn { get; init; }
    public string? GitHub { get; init; }
    public string? Website { get; init; }
    public int? YearsOfExperience { get; init; }
    public string? CurrentRole { get; init; }
    public string? ProfilePicture { get; init; }

    public IReadOnlyList<CanonicalExperience> Experiences
    {
        get => _experiences;
        init => _experiences = value ?? [];
    }

    public IReadOnlyList<CanonicalCertification> Certifications
    {
        get => _certifications;
        init => _certifications = value ?? [];
    }

    public IReadOnlyList<CanonicalEducation> Educations
    {
        get => _educations;
        init => _educations = value ?? [];
    }

    public IReadOnlyList<CanonicalLanguage> Languages
    {
        get => _languages;
        init => _languages = value ?? [];
    }

    public IReadOnlyList<CanonicalArticle> Articles
    {
        get => _articles;
        init => _articles = value ?? [];
    }

    public IReadOnlyList<CanonicalTalk> Talks
    {
        get => _talks;
        init => _talks = value ?? [];
    }
}

/// <summary>
/// Source experience. Natural key = (resolved Company + <c>Title</c> +
/// <c>StartDate</c>). References a catalog company by <c>CompanyKey</c>.
/// </summary>
public sealed record CanonicalExperience
{
    private readonly IReadOnlyList<CanonicalExperienceSkill> _skills = [];
    private readonly IReadOnlyList<CanonicalProject> _projects = [];

    public string? CompanyKey { get; init; }
    public string? Title { get; init; }
    public DateOnly StartDate { get; init; }
    public bool Current { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? EmploymentType { get; init; }
    public string? Summary { get; init; }
    public string? BusinessDomain { get; init; }
    public string? ArchitectureOverview { get; init; }
    public int? TeamSize { get; init; }
    public string? Methodology { get; init; }
    public string? AchievementsSummary { get; init; }

    public IReadOnlyList<CanonicalExperienceSkill> Skills
    {
        get => _skills;
        init => _skills = value ?? [];
    }

    public IReadOnlyList<CanonicalProject> Projects
    {
        get => _projects;
        init => _projects = value ?? [];
    }
}

/// <summary>Source project. Natural key = (parent Experience + <c>Name</c>).</summary>
public sealed record CanonicalProject
{
    private readonly IReadOnlyList<CanonicalResponsibility> _responsibilities = [];
    private readonly IReadOnlyList<CanonicalAchievement> _achievements = [];
    private readonly IReadOnlyList<CanonicalProjectTechnology> _technologies = [];

    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? BusinessProblem { get; init; }
    public string? Solution { get; init; }
    public string? Architecture { get; init; }
    public string? BusinessImpact { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? Repository { get; init; }
    public string? Demo { get; init; }
    public string? Status { get; init; }

    public IReadOnlyList<CanonicalResponsibility> Responsibilities
    {
        get => _responsibilities;
        init => _responsibilities = value ?? [];
    }

    public IReadOnlyList<CanonicalAchievement> Achievements
    {
        get => _achievements;
        init => _achievements = value ?? [];
    }

    public IReadOnlyList<CanonicalProjectTechnology> Technologies
    {
        get => _technologies;
        init => _technologies = value ?? [];
    }
}

/// <summary>Source responsibility. Natural key = (parent Project + <c>Order</c>).</summary>
public sealed record CanonicalResponsibility
{
    public string? Description { get; init; }
    public int Order { get; init; }
    public string? Category { get; init; }
}

/// <summary>Source achievement. Natural key = (parent Project + <c>Title</c>).</summary>
public sealed record CanonicalAchievement
{
    public string? Title { get; init; }
    public string? Description { get; init; }
    public string? BusinessImpact { get; init; }
    public string? Metrics { get; init; }
}

/// <summary>Source Experience↔Skill association (references a catalog skill by <c>SkillKey</c>).</summary>
public sealed record CanonicalExperienceSkill
{
    public string? SkillKey { get; init; }
    public string? Level { get; init; }
    public int? Years { get; init; }
}

/// <summary>Source Project↔Technology association (references a catalog technology by <c>TechKey</c>).</summary>
public sealed record CanonicalProjectTechnology
{
    public string? TechKey { get; init; }
    public int? YearsUsed { get; init; }
    public string? Role { get; init; }
    public string? Level { get; init; }
    public string? Notes { get; init; }
}

/// <summary>Source certification. Natural key = (Profile + <c>Name</c>).</summary>
public sealed record CanonicalCertification
{
    public string? Name { get; init; }
    public string? Provider { get; init; }
    public string? CredentialUrl { get; init; }
    public DateOnly? IssueDate { get; init; }
    public DateOnly? ExpirationDate { get; init; }
}

/// <summary>Source education. Natural key = (Profile + <c>Institution</c> + <c>Degree</c>).</summary>
public sealed record CanonicalEducation
{
    public string? Institution { get; init; }
    public string? Degree { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? Description { get; init; }
}

/// <summary>Source language. Natural key = <c>Name</c>.</summary>
public sealed record CanonicalLanguage
{
    public string? Name { get; init; }
    public string? Level { get; init; }
}

/// <summary>Source article. Natural key = (Profile + <c>Title</c>).</summary>
public sealed record CanonicalArticle
{
    public string? Title { get; init; }
    public string? Summary { get; init; }
    public string? Url { get; init; }
    public DateOnly? PublishedDate { get; init; }
    public string? Topics { get; init; }
}

/// <summary>Source talk. Natural key = (Profile + <c>Title</c>).</summary>
public sealed record CanonicalTalk
{
    public string? Title { get; init; }
    public string? Conference { get; init; }
    public DateOnly? Date { get; init; }
    public string? Slides { get; init; }
    public string? Recording { get; init; }
}
