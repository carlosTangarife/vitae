using Microsoft.EntityFrameworkCore;
using Vitae.Career.Application;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Profile;

/// <summary>
/// EF Core adapter implementing <see cref="IProfileReader"/>. Loads the single
/// Career aggregate as a read-only, split-query graph and projects it into a
/// render-ready <see cref="ProfileResponse"/>.
/// </summary>
/// <remarks>
/// <para>
/// The read is strictly Career-only: it queries none of the AI-context tables
/// (Documents/embeddings/vectors/conversations), honouring the Career-Only
/// Response Boundary. It never writes — <see cref="EntityFrameworkQueryableExtensions.AsNoTracking{TEntity}"/>
/// guarantees no change tracking and no <c>SaveChanges</c>.
/// </para>
/// <para>
/// Technology and Skill names are resolved via an in-memory join: the persisted
/// join rows (<see cref="ProjectTechnology"/> / <see cref="ExperienceSkill"/>)
/// carry only a scalar FK id and association metadata — they hold no navigation
/// to <see cref="Technology"/> / <see cref="Skill"/> — so the referenced rows
/// are loaded separately by id and matched during projection.
/// </para>
/// </remarks>
internal sealed class ProfileReader(CareerDbContext dbContext) : IProfileReader
{
    private readonly CareerDbContext _dbContext = dbContext;

    public async Task<ProfileResponse?> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        PersonalProfile? profile = await _dbContext.PersonalProfiles
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Experiences).ThenInclude(e => e.Company)
            .Include(p => p.Experiences).ThenInclude(e => e.Projects).ThenInclude(pr => pr.Responsibilities)
            .Include(p => p.Experiences).ThenInclude(e => e.Projects).ThenInclude(pr => pr.Achievements)
            .Include(p => p.Experiences).ThenInclude(e => e.Projects).ThenInclude(pr => pr.Technologies)
            .Include(p => p.Experiences).ThenInclude(e => e.Skills)
            .Include(p => p.Certifications)
            .Include(p => p.Educations)
            .Include(p => p.Languages)
            .Include(p => p.Articles)
            .Include(p => p.Talks)
            .FirstOrDefaultAsync(cancellationToken);

        if (profile is null)
        {
            return null;
        }

        IReadOnlyDictionary<Guid, Technology> technologiesById =
            await LoadTechnologiesAsync(profile, cancellationToken);
        IReadOnlyDictionary<Guid, Skill> skillsById =
            await LoadSkillsAsync(profile, cancellationToken);

        return MapProfile(profile, technologiesById, skillsById);
    }

    private async Task<IReadOnlyDictionary<Guid, Technology>> LoadTechnologiesAsync(
        PersonalProfile profile, CancellationToken cancellationToken)
    {
        List<Guid> technologyIds = profile.Experiences
            .SelectMany(experience => experience.Projects)
            .SelectMany(project => project.Technologies)
            .Select(link => link.TechnologyId)
            .Distinct()
            .ToList();

        if (technologyIds.Count == 0)
        {
            return new Dictionary<Guid, Technology>();
        }

        return await _dbContext.Technologies
            .AsNoTracking()
            .Where(technology => technologyIds.Contains(technology.Id))
            .ToDictionaryAsync(technology => technology.Id, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, Skill>> LoadSkillsAsync(
        PersonalProfile profile, CancellationToken cancellationToken)
    {
        List<Guid> skillIds = profile.Experiences
            .SelectMany(experience => experience.Skills)
            .Select(link => link.SkillId)
            .Distinct()
            .ToList();

        if (skillIds.Count == 0)
        {
            return new Dictionary<Guid, Skill>();
        }

        return await _dbContext.Skills
            .AsNoTracking()
            .Where(skill => skillIds.Contains(skill.Id))
            .ToDictionaryAsync(skill => skill.Id, cancellationToken);
    }

    private static ProfileResponse MapProfile(
        PersonalProfile profile,
        IReadOnlyDictionary<Guid, Technology> technologiesById,
        IReadOnlyDictionary<Guid, Skill> skillsById)
    {
        return new ProfileResponse(
            profile.FirstName,
            profile.LastName,
            profile.Headline,
            profile.Summary,
            profile.Email,
            profile.Location,
            profile.LinkedIn,
            profile.GitHub,
            profile.Website,
            profile.YearsOfExperience,
            profile.CurrentRole,
            profile.ProfilePicture,
            profile.UpdatedAt,
            // Experiences: most-recent role first.
            profile.Experiences
                .OrderByDescending(experience => experience.StartDate)
                .Select(experience => MapExperience(experience, technologiesById, skillsById))
                .ToList(),
            profile.Certifications.Select(MapCertification).ToList(),
            profile.Educations.Select(MapEducation).ToList(),
            profile.Languages.Select(MapLanguage).ToList(),
            profile.Articles.Select(MapArticle).ToList(),
            profile.Talks.Select(MapTalk).ToList());
    }

    private static ExperienceResponse MapExperience(
        Experience experience,
        IReadOnlyDictionary<Guid, Technology> technologiesById,
        IReadOnlyDictionary<Guid, Skill> skillsById)
    {
        return new ExperienceResponse(
            experience.Title,
            experience.EmploymentType,
            experience.StartDate,
            experience.EndDate,
            experience.Current,
            experience.Summary,
            experience.BusinessDomain,
            experience.ArchitectureOverview,
            experience.TeamSize,
            experience.Methodology,
            experience.AchievementsSummary,
            MapCompany(experience.Company),
            // Projects: most-recent first, undated projects last.
            experience.Projects
                .OrderBy(project => project.StartDate is null)
                .ThenByDescending(project => project.StartDate)
                .Select(project => MapProject(project, technologiesById))
                .ToList(),
            experience.Skills.Select(link => MapSkill(link, skillsById)).ToList());
    }

    private static CompanyResponse MapCompany(Company company) =>
        new(company.Name, company.Industry, company.Country, company.Website, company.Logo, company.Description);

    private static ProjectResponse MapProject(
        Project project, IReadOnlyDictionary<Guid, Technology> technologiesById)
    {
        return new ProjectResponse(
            project.Name,
            project.Description,
            project.BusinessProblem,
            project.Solution,
            project.Architecture,
            project.BusinessImpact,
            project.StartDate,
            project.EndDate,
            project.Repository,
            project.Demo,
            project.Status,
            // Responsibilities: spec-mandated ascending Order.
            project.Responsibilities
                .OrderBy(responsibility => responsibility.Order)
                .Select(MapResponsibility)
                .ToList(),
            project.Achievements.Select(MapAchievement).ToList(),
            project.Technologies.Select(link => MapTechnology(link, technologiesById)).ToList());
    }

    private static ResponsibilityResponse MapResponsibility(Responsibility responsibility) =>
        new(responsibility.Description, responsibility.Category, responsibility.Order);

    private static AchievementResponse MapAchievement(Achievement achievement) =>
        new(achievement.Title, achievement.Description, achievement.BusinessImpact, achievement.Metrics);

    private static TechnologyResponse MapTechnology(
        ProjectTechnology link, IReadOnlyDictionary<Guid, Technology> technologiesById)
    {
        technologiesById.TryGetValue(link.TechnologyId, out Technology? technology);

        return new TechnologyResponse(
            technology?.Name ?? string.Empty,
            technology?.Category,
            link.YearsUsed,
            link.Role,
            link.Level,
            link.Notes);
    }

    private static SkillResponse MapSkill(
        ExperienceSkill link, IReadOnlyDictionary<Guid, Skill> skillsById)
    {
        skillsById.TryGetValue(link.SkillId, out Skill? skill);

        return new SkillResponse(
            skill?.Name ?? string.Empty,
            skill?.Category,
            link.Level,
            link.Years);
    }

    private static CertificationResponse MapCertification(Certification certification) =>
        new(certification.Name, certification.Provider, certification.IssueDate,
            certification.ExpirationDate, certification.CredentialUrl);

    private static EducationResponse MapEducation(Education education) =>
        new(education.Institution, education.Degree, education.StartDate, education.EndDate, education.Description);

    private static LanguageResponse MapLanguage(Language language) =>
        new(language.Name, language.Level);

    private static ArticleResponse MapArticle(Article article) =>
        new(article.Title, article.Summary, article.Url, article.PublishedDate, article.Topics);

    private static TalkResponse MapTalk(Talk talk) =>
        new(talk.Title, talk.Conference, talk.Date, talk.Slides, talk.Recording);
}
