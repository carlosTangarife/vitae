using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Full Entity Durability — "Round-trip of a full entity graph"
/// scenario from career-persistence-schema/spec.md.
/// </summary>
public sealed class FullEntityGraphRoundTripTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task FullGraph_PersistedThenReloaded_ReturnsEveryFieldAndRelationshipUnchanged()
    {
        PersonalProfile profile = PersonalProfile.Create(
            firstName: "Carlos",
            lastName: "Tangarife",
            headline: "Software Engineer",
            summary: "Builds things.",
            email: "carlos@example.com",
            location: "Bogotá, Colombia",
            linkedIn: "https://linkedin.com/in/carlos",
            gitHub: "https://github.com/carlos",
            website: "https://carlostangarife.com",
            yearsOfExperience: 10,
            currentRole: "Staff Engineer",
            profilePicture: "https://example.com/pic.png");

        Company company = Company.Create(
            name: "Acme Corp",
            industry: "Software",
            country: "USA",
            website: "https://acme.example.com",
            logo: "https://acme.example.com/logo.png",
            description: "A software company.");

        Experience experience = Experience.Create(
            company: company,
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: false,
            endDate: new DateOnly(2023, 6, 30),
            employmentType: "Full-time",
            summary: "Led backend platform work.",
            businessDomain: "Insurance",
            architectureOverview: "Event-driven microservices.",
            teamSize: 8,
            methodology: "Scrum",
            achievementsSummary: "Shipped the rating engine.");
        profile.AddExperience(experience);

        Project project = Project.Create(
            experience: experience,
            name: "Rating Engine",
            description: "Core rating engine.",
            businessProblem: "Manual rating was slow.",
            solution: "Built an automated rating engine.",
            architecture: "Clean Architecture + DDD.",
            businessImpact: "Cut rating time by 90%.",
            startDate: new DateOnly(2020, 2, 1),
            endDate: new DateOnly(2021, 1, 1),
            repository: "https://github.com/acme/rating-engine",
            demo: "https://demo.acme.example.com",
            status: "Completed");

        Responsibility responsibility = Responsibility.Create(project, "Design the domain model.", 0, category: "Architecture");
        Achievement achievement = Achievement.Create(project, "Reduced latency", "Cut p99 latency by 40%.", "Faster quotes.", "40% p99 reduction");

        Technology technology = Technology.Create("C#", category: "Language", officialWebsite: "https://dotnet.microsoft.com", description: ".NET language.");
        project.AddTechnology(technology, yearsUsed: 5, role: "Primary language", level: "Expert", notes: "Used throughout.");

        Skill skill = Skill.Create("Domain-Driven Design", category: "Architecture", description: "Modeling complex domains.");
        experience.AddSkill(skill, level: "Expert", years: 6);

        Certification certification = Certification.Create(
            "AWS Certified Solutions Architect", provider: "AWS",
            issueDate: new DateOnly(2019, 5, 1), expirationDate: new DateOnly(2022, 5, 1),
            credentialUrl: "https://aws.example.com/cert");
        profile.AddCertification(certification);

        Education education = Education.Create(
            "State University", "B.Sc. Computer Science",
            startDate: new DateOnly(2010, 1, 1), endDate: new DateOnly(2014, 1, 1),
            description: "Undergraduate degree.");
        profile.AddEducation(education);

        Language language = Language.Create("English", level: "Native");
        profile.AddLanguage(language);

        Article article = Article.Create(
            "Scaling Rating Engines", summary: "How we scaled.",
            url: "https://blog.example.com/scaling", publishedDate: new DateOnly(2021, 3, 1),
            topics: "Scaling, Architecture");
        profile.AddArticle(article);

        Talk talk = Talk.Create(
            "DDD in Practice", conference: "DDD Conf", date: new DateOnly(2022, 9, 1),
            slides: "https://slides.example.com", recording: "https://recording.example.com");
        profile.AddTalk(talk);

        await using (CareerDbContext writeContext = Fixture.CreateContext())
        {
            // Technology/Skill are reachable only via a scalar FK
            // (ProjectTechnology.TechnologyId / ExperienceSkill.SkillId) —
            // there is no navigation property from the join entity back to
            // either, so EF Core's graph-tracking cannot auto-discover them
            // from `profile` the way it auto-discovers Experience.Company
            // (a real navigation). They must be tracked explicitly.
            writeContext.Technologies.Add(technology);
            writeContext.Skills.Add(skill);
            writeContext.PersonalProfiles.Add(profile);
            await writeContext.SaveChangesAsync();
        }

        await using CareerDbContext readContext = Fixture.CreateContext();
        PersonalProfile? reloaded = await readContext.PersonalProfiles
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
            .SingleOrDefaultAsync(p => p.Id == profile.Id);

        Assert.NotNull(reloaded);
        Assert.Equal(profile.FirstName, reloaded.FirstName);
        Assert.Equal(profile.LastName, reloaded.LastName);
        Assert.Equal(profile.Headline, reloaded.Headline);
        Assert.Equal(profile.Summary, reloaded.Summary);
        Assert.Equal(profile.Email, reloaded.Email);
        Assert.Equal(profile.Location, reloaded.Location);
        Assert.Equal(profile.LinkedIn, reloaded.LinkedIn);
        Assert.Equal(profile.GitHub, reloaded.GitHub);
        Assert.Equal(profile.Website, reloaded.Website);
        Assert.Equal(profile.YearsOfExperience, reloaded.YearsOfExperience);
        Assert.Equal(profile.CurrentRole, reloaded.CurrentRole);
        Assert.Equal(profile.ProfilePicture, reloaded.ProfilePicture);

        Experience reloadedExperience = Assert.Single(reloaded.Experiences);
        Assert.Equal(experience.Title, reloadedExperience.Title);
        Assert.Equal(experience.EmploymentType, reloadedExperience.EmploymentType);
        Assert.Equal(experience.StartDate, reloadedExperience.StartDate);
        Assert.Equal(experience.EndDate, reloadedExperience.EndDate);
        Assert.Equal(experience.Current, reloadedExperience.Current);
        Assert.Equal(experience.Summary, reloadedExperience.Summary);
        Assert.Equal(experience.BusinessDomain, reloadedExperience.BusinessDomain);
        Assert.Equal(experience.ArchitectureOverview, reloadedExperience.ArchitectureOverview);
        Assert.Equal(experience.TeamSize, reloadedExperience.TeamSize);
        Assert.Equal(experience.Methodology, reloadedExperience.Methodology);
        Assert.Equal(experience.AchievementsSummary, reloadedExperience.AchievementsSummary);
        Assert.Equal(company.Id, reloadedExperience.Company.Id);
        Assert.Equal(company.Name, reloadedExperience.Company.Name);
        Assert.Equal(company.Industry, reloadedExperience.Company.Industry);
        Assert.Equal(company.Country, reloadedExperience.Company.Country);
        Assert.Equal(company.Website, reloadedExperience.Company.Website);
        Assert.Equal(company.Logo, reloadedExperience.Company.Logo);
        Assert.Equal(company.Description, reloadedExperience.Company.Description);

        ExperienceSkill reloadedExperienceSkill = Assert.Single(reloadedExperience.Skills);
        Assert.Equal(skill.Id, reloadedExperienceSkill.SkillId);
        Assert.Equal("Expert", reloadedExperienceSkill.Level);
        Assert.Equal(6, reloadedExperienceSkill.Years);

        Project reloadedProject = Assert.Single(reloadedExperience.Projects);
        Assert.Equal(project.Name, reloadedProject.Name);
        Assert.Equal(project.Description, reloadedProject.Description);
        Assert.Equal(project.BusinessProblem, reloadedProject.BusinessProblem);
        Assert.Equal(project.Solution, reloadedProject.Solution);
        Assert.Equal(project.Architecture, reloadedProject.Architecture);
        Assert.Equal(project.BusinessImpact, reloadedProject.BusinessImpact);
        Assert.Equal(project.StartDate, reloadedProject.StartDate);
        Assert.Equal(project.EndDate, reloadedProject.EndDate);
        Assert.Equal(project.Repository, reloadedProject.Repository);
        Assert.Equal(project.Demo, reloadedProject.Demo);
        Assert.Equal(project.Status, reloadedProject.Status);

        Responsibility reloadedResponsibility = Assert.Single(reloadedProject.Responsibilities);
        Assert.Equal(responsibility.Description, reloadedResponsibility.Description);
        Assert.Equal(responsibility.Category, reloadedResponsibility.Category);
        Assert.Equal(responsibility.Order, reloadedResponsibility.Order);

        Achievement reloadedAchievement = Assert.Single(reloadedProject.Achievements);
        Assert.Equal(achievement.Title, reloadedAchievement.Title);
        Assert.Equal(achievement.Description, reloadedAchievement.Description);
        Assert.Equal(achievement.BusinessImpact, reloadedAchievement.BusinessImpact);
        Assert.Equal(achievement.Metrics, reloadedAchievement.Metrics);

        Domain.ProjectTechnology reloadedProjectTechnology = Assert.Single(reloadedProject.Technologies);
        Assert.Equal(technology.Id, reloadedProjectTechnology.TechnologyId);
        Assert.Equal(5, reloadedProjectTechnology.YearsUsed);
        Assert.Equal("Primary language", reloadedProjectTechnology.Role);
        Assert.Equal("Expert", reloadedProjectTechnology.Level);
        Assert.Equal("Used throughout.", reloadedProjectTechnology.Notes);

        Certification reloadedCertification = Assert.Single(reloaded.Certifications);
        Assert.Equal(certification.Name, reloadedCertification.Name);
        Assert.Equal(certification.Provider, reloadedCertification.Provider);
        Assert.Equal(certification.IssueDate, reloadedCertification.IssueDate);
        Assert.Equal(certification.ExpirationDate, reloadedCertification.ExpirationDate);
        Assert.Equal(certification.CredentialUrl, reloadedCertification.CredentialUrl);

        Education reloadedEducation = Assert.Single(reloaded.Educations);
        Assert.Equal(education.Institution, reloadedEducation.Institution);
        Assert.Equal(education.Degree, reloadedEducation.Degree);
        Assert.Equal(education.StartDate, reloadedEducation.StartDate);
        Assert.Equal(education.EndDate, reloadedEducation.EndDate);
        Assert.Equal(education.Description, reloadedEducation.Description);

        Language reloadedLanguage = Assert.Single(reloaded.Languages);
        Assert.Equal(language.Name, reloadedLanguage.Name);
        Assert.Equal(language.Level, reloadedLanguage.Level);

        Article reloadedArticle = Assert.Single(reloaded.Articles);
        Assert.Equal(article.Title, reloadedArticle.Title);
        Assert.Equal(article.Summary, reloadedArticle.Summary);
        Assert.Equal(article.Url, reloadedArticle.Url);
        Assert.Equal(article.PublishedDate, reloadedArticle.PublishedDate);
        Assert.Equal(article.Topics, reloadedArticle.Topics);

        Talk reloadedTalk = Assert.Single(reloaded.Talks);
        Assert.Equal(talk.Title, reloadedTalk.Title);
        Assert.Equal(talk.Conference, reloadedTalk.Conference);
        Assert.Equal(talk.Date, reloadedTalk.Date);
        Assert.Equal(talk.Slides, reloadedTalk.Slides);
        Assert.Equal(talk.Recording, reloadedTalk.Recording);
    }
}
