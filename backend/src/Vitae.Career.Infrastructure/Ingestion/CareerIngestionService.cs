using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Ingestion;

/// <summary>
/// Ingests the canonical Career source data into <see cref="CareerDbContext"/>.
///
/// <para><b>Idempotency is this service's own responsibility.</b> There are no
/// unique DB indexes on the natural keys, and each run may use a fresh context,
/// so duplicate detection cannot lean on either the database or the change
/// tracker. Every entity is therefore upserted by querying the database for an
/// existing row by its natural key: found ⇒ update the row in place through a
/// domain mutation that re-validates invariants; not found ⇒ create it via the
/// domain factory and attach it to the graph.</para>
///
/// <para>Persistence order follows the domain factory dependencies — catalogs
/// (Company/Technology/Skill) first so experiences/projects can reference a
/// single shared instance, then the profile, then experiences → projects →
/// responsibilities/achievements/links, then the standalone supporting records.
/// A single <see cref="DbContext.SaveChangesAsync(CancellationToken)"/> at the
/// end commits the whole graph; invalid records are validated and rejected
/// <i>before</i> anything is added, so they never reach that call.</para>
///
/// <para>Boundary: this service only ever touches Career entities. It never
/// creates a <see cref="Document"/> (the bridge toward the deferred
/// AI/Conversation context).</para>
/// </summary>
public sealed class CareerIngestionService(CareerDbContext db) : ICareerIngestionService
{
    private const string PersonalProfileType = "PersonalProfile";
    private const string CompanyType = "Company";
    private const string TechnologyType = "Technology";
    private const string SkillType = "Skill";
    private const string ExperienceType = "Experience";
    private const string ProjectType = "Project";
    private const string ResponsibilityType = "Responsibility";
    private const string AchievementType = "Achievement";
    private const string ProjectTechnologyType = "ProjectTechnology";
    private const string ExperienceSkillType = "ExperienceSkill";
    private const string CertificationType = "Certification";
    private const string EducationType = "Education";
    private const string LanguageType = "Language";
    private const string ArticleType = "Article";
    private const string TalkType = "Talk";

    private const string ProfileShadowForeignKey = "PersonalProfileId";

    public async Task<IngestionResult> IngestAsync(CanonicalDataset dataset, CancellationToken ct = default)
    {
        Dictionary<string, int> counts = new()
        {
            [PersonalProfileType] = 0,
            [CompanyType] = 0,
            [TechnologyType] = 0,
            [SkillType] = 0,
            [ExperienceType] = 0,
            [ProjectType] = 0,
            [ResponsibilityType] = 0,
            [AchievementType] = 0,
            [ProjectTechnologyType] = 0,
            [ExperienceSkillType] = 0,
            [CertificationType] = 0,
            [EducationType] = 0,
            [LanguageType] = 0,
            [ArticleType] = 0,
            [TalkType] = 0,
        };
        List<IngestionError> errors = [];

        Dictionary<string, Company> companyByKey = new(StringComparer.Ordinal);
        Dictionary<string, Technology> technologyByKey = new(StringComparer.Ordinal);
        Dictionary<string, Skill> skillByKey = new(StringComparer.Ordinal);

        // 1. Catalogs — resolved to a single shared instance per JSON key.
        foreach (CanonicalCompany dto in dataset.Companies)
        {
            try
            {
                Company company = await UpsertCompanyAsync(dto, ct);
                if (dto.Key is not null)
                {
                    companyByKey[dto.Key] = company;
                }

                counts[CompanyType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(CompanyType, dto.Name ?? dto.Key ?? Unknown, ex.Message));
            }
        }

        foreach (CanonicalTechnology dto in dataset.Technologies)
        {
            try
            {
                Technology technology = await UpsertTechnologyAsync(dto, ct);
                if (dto.Key is not null)
                {
                    technologyByKey[dto.Key] = technology;
                }

                counts[TechnologyType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(TechnologyType, dto.Name ?? dto.Key ?? Unknown, ex.Message));
            }
        }

        foreach (CanonicalSkill dto in dataset.Skills)
        {
            try
            {
                Skill skill = await UpsertSkillAsync(dto, ct);
                if (dto.Key is not null)
                {
                    skillByKey[dto.Key] = skill;
                }

                counts[SkillType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(SkillType, dto.Name ?? dto.Key ?? Unknown, ex.Message));
            }
        }

        // 2. Profile (singleton root). Without a valid profile there is nothing
        // to attach the rest of the graph to, so a profile-level violation ends
        // the run after committing the catalogs already validated above.
        PersonalProfile profile;
        try
        {
            profile = await UpsertProfileAsync(dataset.Profile, ct);
            counts[PersonalProfileType]++;
        }
        catch (DomainValidationException ex)
        {
            errors.Add(new IngestionError(PersonalProfileType, dataset.Profile.Email ?? Unknown, ex.Message));
            await db.SaveChangesAsync(ct);
            return new IngestionResult(counts, errors);
        }

        // 3. Experiences → Projects → Responsibilities/Achievements + links.
        foreach (CanonicalExperience expDto in dataset.Profile.Experiences)
        {
            try
            {
                Company company = ResolveCatalog(
                    companyByKey, expDto.CompanyKey, CompanyType, "companyKey");

                Experience experience = await UpsertExperienceAsync(profile, company, expDto, ct);
                counts[ExperienceType]++;

                foreach (CanonicalProject projDto in expDto.Projects)
                {
                    try
                    {
                        Project project = await UpsertProjectAsync(experience, projDto, ct);
                        counts[ProjectType]++;

                        foreach (CanonicalResponsibility respDto in projDto.Responsibilities)
                        {
                            try
                            {
                                await UpsertResponsibilityAsync(project, respDto, ct);
                                counts[ResponsibilityType]++;
                            }
                            catch (DomainValidationException ex)
                            {
                                errors.Add(new IngestionError(
                                    ResponsibilityType, $"{projDto.Name}#{respDto.Order}", ex.Message));
                            }
                        }

                        foreach (CanonicalAchievement achDto in projDto.Achievements)
                        {
                            try
                            {
                                await UpsertAchievementAsync(project, achDto, ct);
                                counts[AchievementType]++;
                            }
                            catch (DomainValidationException ex)
                            {
                                errors.Add(new IngestionError(
                                    AchievementType, achDto.Title ?? Unknown, ex.Message));
                            }
                        }

                        foreach (CanonicalProjectTechnology techDto in projDto.Technologies)
                        {
                            try
                            {
                                Technology technology = ResolveCatalog(
                                    technologyByKey, techDto.TechKey, TechnologyType, "techKey");

                                if (await UpsertProjectTechnologyAsync(project, technology, techDto, ct))
                                {
                                    counts[ProjectTechnologyType]++;
                                }
                            }
                            catch (DomainValidationException ex)
                            {
                                errors.Add(new IngestionError(
                                    ProjectTechnologyType, $"{projDto.Name}:{techDto.TechKey}", ex.Message));
                            }
                        }
                    }
                    catch (DomainValidationException ex)
                    {
                        errors.Add(new IngestionError(ProjectType, projDto.Name ?? Unknown, ex.Message));
                    }
                }

                foreach (CanonicalExperienceSkill skillDto in expDto.Skills)
                {
                    try
                    {
                        Skill skill = ResolveCatalog(
                            skillByKey, skillDto.SkillKey, SkillType, "skillKey");

                        if (await UpsertExperienceSkillAsync(experience, skill, skillDto, ct))
                        {
                            counts[ExperienceSkillType]++;
                        }
                    }
                    catch (DomainValidationException ex)
                    {
                        errors.Add(new IngestionError(
                            ExperienceSkillType, $"{expDto.Title}:{skillDto.SkillKey}", ex.Message));
                    }
                }
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(
                    ExperienceType, $"{expDto.CompanyKey}/{expDto.Title}", ex.Message));
            }
        }

        // 4. Standalone supporting records.
        foreach (CanonicalCertification dto in dataset.Profile.Certifications)
        {
            try
            {
                await UpsertCertificationAsync(profile, dto, ct);
                counts[CertificationType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(CertificationType, dto.Name ?? Unknown, ex.Message));
            }
        }

        foreach (CanonicalEducation dto in dataset.Profile.Educations)
        {
            try
            {
                await UpsertEducationAsync(profile, dto, ct);
                counts[EducationType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(
                    EducationType, $"{dto.Institution}:{dto.Degree}", ex.Message));
            }
        }

        foreach (CanonicalLanguage dto in dataset.Profile.Languages)
        {
            try
            {
                await UpsertLanguageAsync(profile, dto, ct);
                counts[LanguageType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(LanguageType, dto.Name ?? Unknown, ex.Message));
            }
        }

        foreach (CanonicalArticle dto in dataset.Profile.Articles)
        {
            try
            {
                await UpsertArticleAsync(profile, dto, ct);
                counts[ArticleType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(ArticleType, dto.Title ?? Unknown, ex.Message));
            }
        }

        foreach (CanonicalTalk dto in dataset.Profile.Talks)
        {
            try
            {
                await UpsertTalkAsync(profile, dto, ct);
                counts[TalkType]++;
            }
            catch (DomainValidationException ex)
            {
                errors.Add(new IngestionError(TalkType, dto.Title ?? Unknown, ex.Message));
            }
        }

        await db.SaveChangesAsync(ct);
        return new IngestionResult(counts, errors);
    }

    private const string Unknown = "(unknown)";

    private static TEntity ResolveCatalog<TEntity>(
        Dictionary<string, TEntity> catalog, string? key, string entityType, string referenceName)
    {
        if (key is not null && catalog.TryGetValue(key, out TEntity? entity))
        {
            return entity;
        }

        throw new DomainValidationException(
            $"{entityType} references unknown {referenceName} '{key}'.");
    }

    private async Task<Company> UpsertCompanyAsync(CanonicalCompany dto, CancellationToken ct)
    {
        string name = dto.Name ?? string.Empty;
        Company? existing = await db.Companies.FirstOrDefaultAsync(c => c.Name == name, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Industry, dto.Country, dto.Website, dto.Logo, dto.Description);
            return existing;
        }

        Company created = Company.Create(name, dto.Industry, dto.Country, dto.Website, dto.Logo, dto.Description);
        db.Companies.Add(created);
        return created;
    }

    private async Task<Technology> UpsertTechnologyAsync(CanonicalTechnology dto, CancellationToken ct)
    {
        string name = dto.Name ?? string.Empty;
        Technology? existing = await db.Technologies.FirstOrDefaultAsync(t => t.Name == name, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Category, dto.OfficialWebsite, dto.Description);
            return existing;
        }

        Technology created = Technology.Create(name, dto.Category, dto.OfficialWebsite, dto.Description);
        db.Technologies.Add(created);
        return created;
    }

    private async Task<Skill> UpsertSkillAsync(CanonicalSkill dto, CancellationToken ct)
    {
        string name = dto.Name ?? string.Empty;
        Skill? existing = await db.Skills.FirstOrDefaultAsync(s => s.Name == name, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Category, dto.Description);
            return existing;
        }

        Skill created = Skill.Create(name, dto.Category, dto.Description);
        db.Skills.Add(created);
        return created;
    }

    private async Task<PersonalProfile> UpsertProfileAsync(CanonicalProfile dto, CancellationToken ct)
    {
        string email = dto.Email ?? string.Empty;
        PersonalProfile? existing = await db.PersonalProfiles.FirstOrDefaultAsync(p => p.Email == email, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(
                dto.FirstName ?? string.Empty,
                dto.LastName ?? string.Empty,
                dto.Headline ?? string.Empty,
                dto.Summary ?? string.Empty,
                dto.Location,
                dto.LinkedIn,
                dto.GitHub,
                dto.Website,
                dto.YearsOfExperience,
                dto.CurrentRole,
                dto.ProfilePicture);
            return existing;
        }

        PersonalProfile created = PersonalProfile.Create(
            dto.FirstName ?? string.Empty,
            dto.LastName ?? string.Empty,
            dto.Headline ?? string.Empty,
            dto.Summary ?? string.Empty,
            email,
            dto.Location,
            dto.LinkedIn,
            dto.GitHub,
            dto.Website,
            dto.YearsOfExperience,
            dto.CurrentRole,
            dto.ProfilePicture);
        db.PersonalProfiles.Add(created);
        return created;
    }

    private async Task<Experience> UpsertExperienceAsync(
        PersonalProfile profile, Company company, CanonicalExperience dto, CancellationToken ct)
    {
        string title = dto.Title ?? string.Empty;
        Experience? existing = await db.Experiences.FirstOrDefaultAsync(
            e => e.Company.Id == company.Id && e.Title == title && e.StartDate == dto.StartDate, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(
                dto.Current,
                dto.EndDate,
                dto.EmploymentType,
                dto.Summary,
                dto.BusinessDomain,
                dto.ArchitectureOverview,
                dto.TeamSize,
                dto.Methodology,
                dto.AchievementsSummary);
            return existing;
        }

        Experience created = Experience.Create(
            company,
            title,
            dto.StartDate,
            dto.Current,
            dto.EndDate,
            dto.EmploymentType,
            dto.Summary,
            dto.BusinessDomain,
            dto.ArchitectureOverview,
            dto.TeamSize,
            dto.Methodology,
            dto.AchievementsSummary);
        profile.AddExperience(created);
        return created;
    }

    private async Task<Project> UpsertProjectAsync(
        Experience experience, CanonicalProject dto, CancellationToken ct)
    {
        string name = dto.Name ?? string.Empty;
        Project? existing = await db.Projects.FirstOrDefaultAsync(
            p => p.Experience.Id == experience.Id && p.Name == name, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(
                dto.Description,
                dto.BusinessProblem,
                dto.Solution,
                dto.Architecture,
                dto.BusinessImpact,
                dto.StartDate,
                dto.EndDate,
                dto.Repository,
                dto.Demo,
                dto.Status);
            return existing;
        }

        // Project.Create wires itself into experience.Projects.
        Project created = Project.Create(
            experience,
            name,
            dto.Description,
            dto.BusinessProblem,
            dto.Solution,
            dto.Architecture,
            dto.BusinessImpact,
            dto.StartDate,
            dto.EndDate,
            dto.Repository,
            dto.Demo,
            dto.Status);
        return created;
    }

    private async Task UpsertResponsibilityAsync(
        Project project, CanonicalResponsibility dto, CancellationToken ct)
    {
        Responsibility? existing = await db.Responsibilities.FirstOrDefaultAsync(
            r => r.Project.Id == project.Id && r.Order == dto.Order, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Description ?? string.Empty, dto.Category);
            return;
        }

        // Responsibility.Create wires itself into project.Responsibilities.
        Responsibility.Create(project, dto.Description ?? string.Empty, dto.Order, dto.Category);
    }

    private async Task UpsertAchievementAsync(
        Project project, CanonicalAchievement dto, CancellationToken ct)
    {
        string title = dto.Title ?? string.Empty;
        Achievement? existing = await db.Achievements.FirstOrDefaultAsync(
            a => a.Project.Id == project.Id && a.Title == title, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Description, dto.BusinessImpact, dto.Metrics);
            return;
        }

        // Achievement.Create wires itself into project.Achievements.
        Achievement.Create(project, title, dto.Description, dto.BusinessImpact, dto.Metrics);
    }

    private async Task<bool> UpsertProjectTechnologyAsync(
        Project project, Technology technology, CanonicalProjectTechnology dto, CancellationToken ct)
    {
        bool exists = await db.ProjectTechnologies.AnyAsync(
            pt => pt.ProjectId == project.Id && pt.TechnologyId == technology.Id, ct);
        if (exists)
        {
            // Composite (ProjectId, TechnologyId) already present — skip the duplicate pair.
            return false;
        }

        project.AddTechnology(technology, dto.YearsUsed, dto.Role, dto.Level, dto.Notes);
        return true;
    }

    private async Task<bool> UpsertExperienceSkillAsync(
        Experience experience, Skill skill, CanonicalExperienceSkill dto, CancellationToken ct)
    {
        bool exists = await db.ExperienceSkills.AnyAsync(
            es => es.ExperienceId == experience.Id && es.SkillId == skill.Id, ct);
        if (exists)
        {
            // Composite (ExperienceId, SkillId) already present — skip the duplicate pair.
            return false;
        }

        experience.AddSkill(skill, dto.Level, dto.Years);
        return true;
    }

    private async Task UpsertCertificationAsync(
        PersonalProfile profile, CanonicalCertification dto, CancellationToken ct)
    {
        string name = dto.Name ?? string.Empty;
        Certification? existing = await db.Certifications.FirstOrDefaultAsync(
            c => c.Name == name && EF.Property<Guid>(c, ProfileShadowForeignKey) == profile.Id, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Provider, dto.IssueDate, dto.ExpirationDate, dto.CredentialUrl);
            return;
        }

        Certification created = Certification.Create(
            name, dto.Provider, dto.IssueDate, dto.ExpirationDate, dto.CredentialUrl);
        profile.AddCertification(created);
    }

    private async Task UpsertEducationAsync(
        PersonalProfile profile, CanonicalEducation dto, CancellationToken ct)
    {
        string institution = dto.Institution ?? string.Empty;
        string degree = dto.Degree ?? string.Empty;
        Education? existing = await db.Educations.FirstOrDefaultAsync(
            e => e.Institution == institution
                && e.Degree == degree
                && EF.Property<Guid>(e, ProfileShadowForeignKey) == profile.Id,
            ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.StartDate, dto.EndDate, dto.Description);
            return;
        }

        Education created = Education.Create(institution, degree, dto.StartDate, dto.EndDate, dto.Description);
        profile.AddEducation(created);
    }

    private async Task UpsertLanguageAsync(
        PersonalProfile profile, CanonicalLanguage dto, CancellationToken ct)
    {
        string name = dto.Name ?? string.Empty;
        Language? existing = await db.Languages.FirstOrDefaultAsync(
            l => l.Name == name && EF.Property<Guid>(l, ProfileShadowForeignKey) == profile.Id, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Level);
            return;
        }

        Language created = Language.Create(name, dto.Level);
        profile.AddLanguage(created);
    }

    private async Task UpsertArticleAsync(
        PersonalProfile profile, CanonicalArticle dto, CancellationToken ct)
    {
        string title = dto.Title ?? string.Empty;
        Article? existing = await db.Articles.FirstOrDefaultAsync(
            a => a.Title == title && EF.Property<Guid>(a, ProfileShadowForeignKey) == profile.Id, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Summary, dto.Url, dto.PublishedDate, dto.Topics);
            return;
        }

        Article created = Article.Create(title, dto.Summary, dto.Url, dto.PublishedDate, dto.Topics);
        profile.AddArticle(created);
    }

    private async Task UpsertTalkAsync(
        PersonalProfile profile, CanonicalTalk dto, CancellationToken ct)
    {
        string title = dto.Title ?? string.Empty;
        Talk? existing = await db.Talks.FirstOrDefaultAsync(
            t => t.Title == title && EF.Property<Guid>(t, ProfileShadowForeignKey) == profile.Id, ct);
        if (existing is not null)
        {
            existing.UpdateDetails(dto.Conference, dto.Date, dto.Slides, dto.Recording);
            return;
        }

        Talk created = Talk.Create(title, dto.Conference, dto.Date, dto.Slides, dto.Recording);
        profile.AddTalk(created);
    }
}
