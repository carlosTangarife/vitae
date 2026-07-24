namespace Vitae.Career.Application;

/// <summary>
/// The render-ready read model for <c>GET /api/profile</c> — the single
/// <c>PersonalProfile</c> aggregate flattened into an immutable, presentation
/// shaped graph. Every collection is ALWAYS present (an empty array when a
/// category has no data, never <c>null</c> and never omitted) so a client can
/// render each section unconditionally without null-checks (Requirement:
/// Empty Collection, Not Ambiguity). <c>CreatedAt</c> is intentionally
/// excluded; <see cref="UpdatedAt"/> is surfaced for freshness/SEO signals.
/// </summary>
public sealed record ProfileResponse(
    string FirstName,
    string LastName,
    string Headline,
    string Summary,
    string Email,
    string? Location,
    string? LinkedIn,
    string? GitHub,
    string? Website,
    int? YearsOfExperience,
    string? CurrentRole,
    string? ProfilePicture,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<ExperienceResponse> Experiences,
    IReadOnlyList<CertificationResponse> Certifications,
    IReadOnlyList<EducationResponse> Educations,
    IReadOnlyList<LanguageResponse> Languages,
    IReadOnlyList<ArticleResponse> Articles,
    IReadOnlyList<TalkResponse> Talks);

/// <summary>A role held at a <see cref="CompanyResponse"/>.</summary>
public sealed record ExperienceResponse(
    string Title,
    string? EmploymentType,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool Current,
    string? Summary,
    string? BusinessDomain,
    string? ArchitectureOverview,
    int? TeamSize,
    string? Methodology,
    string? AchievementsSummary,
    CompanyResponse Company,
    IReadOnlyList<ProjectResponse> Projects,
    IReadOnlyList<SkillResponse> Skills);

/// <summary>The employer/client an <see cref="ExperienceResponse"/> was held at.</summary>
public sealed record CompanyResponse(
    string Name,
    string? Industry,
    string? Country,
    string? Website,
    string? Logo,
    string? Description);

/// <summary>A project delivered within an <see cref="ExperienceResponse"/>.</summary>
public sealed record ProjectResponse(
    string Name,
    string? Description,
    string? BusinessProblem,
    string? Solution,
    string? Architecture,
    string? BusinessImpact,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Repository,
    string? Demo,
    string? Status,
    IReadOnlyList<ResponsibilityResponse> Responsibilities,
    IReadOnlyList<AchievementResponse> Achievements,
    IReadOnlyList<TechnologyResponse> Technologies);

/// <summary>
/// A responsibility owned within a <see cref="ProjectResponse"/>. Returned
/// sorted by <see cref="Order"/> ascending so the client renders it as-is
/// (Requirement: Deterministic Ordering).
/// </summary>
public sealed record ResponsibilityResponse(
    string Description,
    string? Category,
    int Order);

/// <summary>A notable achievement within a <see cref="ProjectResponse"/>.</summary>
public sealed record AchievementResponse(
    string Title,
    string? Description,
    string? BusinessImpact,
    string? Metrics);

/// <summary>
/// A technology used on a project. <see cref="Name"/> and <see cref="Category"/>
/// are resolved from the referenced <c>Technology</c> via an in-memory join
/// (the persisted join row carries only the technology id and the association
/// metadata below).
/// </summary>
public sealed record TechnologyResponse(
    string Name,
    string? Category,
    int? YearsUsed,
    string? Role,
    string? Level,
    string? Notes);

/// <summary>
/// A skill exercised in an experience. <see cref="Name"/> and
/// <see cref="Category"/> are resolved from the referenced <c>Skill</c> via an
/// in-memory join (the persisted join row carries only the skill id and the
/// association metadata below).
/// </summary>
public sealed record SkillResponse(
    string Name,
    string? Category,
    string? Level,
    int? Years);

/// <summary>A professional certification.</summary>
public sealed record CertificationResponse(
    string Name,
    string? Provider,
    DateOnly? IssueDate,
    DateOnly? ExpirationDate,
    string? CredentialUrl);

/// <summary>An education record.</summary>
public sealed record EducationResponse(
    string Institution,
    string Degree,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Description);

/// <summary>A spoken/written language and proficiency level.</summary>
public sealed record LanguageResponse(
    string Name,
    string? Level);

/// <summary>A written article or publication.</summary>
public sealed record ArticleResponse(
    string Title,
    string? Summary,
    string? Url,
    DateOnly? PublishedDate,
    string? Topics);

/// <summary>A conference talk or presentation.</summary>
public sealed record TalkResponse(
    string Title,
    string? Conference,
    DateOnly? Date,
    string? Slides,
    string? Recording);
