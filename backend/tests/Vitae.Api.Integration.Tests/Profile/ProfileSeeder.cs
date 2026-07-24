using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// How a project's responsibilities are inserted, so ordering can be exercised.
/// </summary>
internal enum ResponsibilityOrdering
{
    /// <summary>Insert responsibilities already in ascending <c>Order</c> (0, 1, 2).</summary>
    Sequential,

    /// <summary>Insert responsibilities out of order (2, 0, 1) to prove the API sorts them.</summary>
    OutOfOrder,
}

/// <summary>
/// A fully-built (but not-yet-persisted) Career graph plus the join-target
/// entities that must be tracked explicitly. <see cref="Technology"/> and
/// <see cref="Skill"/> are reachable only through a scalar FK on the join
/// entities (<c>ProjectTechnology.TechnologyId</c> / <c>ExperienceSkill.SkillId</c>),
/// so EF Core's graph-tracking cannot auto-discover them from the profile the
/// way it discovers <c>Experience.Company</c>; they are surfaced here so the
/// persistence helper can add them explicitly, and so tests can assert the
/// in-memory name resolution the API is expected to perform.
/// </summary>
internal sealed record SeededGraph(
    PersonalProfile Profile,
    Company Company,
    Experience Experience,
    Project Project,
    Technology Technology,
    Skill Skill,
    IReadOnlyList<Document> Documents);

/// <summary>
/// Builds and persists realistic Career graphs for the profile-read-api
/// integration tests. Every entity is created through the domain
/// <c>Create(...)</c> factories so the seeded data honours the same invariants
/// production data does.
/// </summary>
internal static class ProfileSeeder
{
    /// <summary>
    /// Builds a realistic single-experience Career graph. Knobs let each
    /// requirement seed the exact shape it needs (empty optional categories,
    /// out-of-order responsibilities, an AI-context <see cref="Document"/>)
    /// without duplicating the graph across tests.
    /// </summary>
    internal static SeededGraph BuildGraph(
        bool includeTalks = true,
        bool includeArticles = true,
        bool includeDocument = false,
        ResponsibilityOrdering ordering = ResponsibilityOrdering.Sequential)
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
        profile.Touch(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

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

        AddResponsibilities(project, ordering);

        Achievement.Create(
            project,
            title: "Reduced latency",
            description: "Cut p99 latency by 40%.",
            businessImpact: "Faster quotes.",
            metrics: "40% p99 reduction");

        Technology technology = Technology.Create(
            name: "C#",
            category: "Language",
            officialWebsite: "https://dotnet.microsoft.com",
            description: ".NET language.");
        project.AddTechnology(technology, yearsUsed: 5, role: "Primary language", level: "Expert", notes: "Used throughout.");

        Skill skill = Skill.Create(
            name: "Domain-Driven Design",
            category: "Architecture",
            description: "Modeling complex domains.");
        experience.AddSkill(skill, level: "Expert", years: 6);

        profile.AddCertification(Certification.Create(
            name: "AWS Certified Solutions Architect",
            provider: "AWS",
            issueDate: new DateOnly(2019, 5, 1),
            expirationDate: new DateOnly(2022, 5, 1),
            credentialUrl: "https://aws.example.com/cert"));

        profile.AddEducation(Education.Create(
            institution: "State University",
            degree: "B.Sc. Computer Science",
            startDate: new DateOnly(2010, 1, 1),
            endDate: new DateOnly(2014, 1, 1),
            description: "Undergraduate degree."));

        profile.AddLanguage(Language.Create("English", level: "Native"));

        if (includeArticles)
        {
            profile.AddArticle(Article.Create(
                title: "Scaling Rating Engines",
                summary: "How we scaled.",
                url: "https://blog.example.com/scaling",
                publishedDate: new DateOnly(2021, 3, 1),
                topics: "Scaling, Architecture"));
        }

        if (includeTalks)
        {
            profile.AddTalk(Talk.Create(
                title: "DDD in Practice",
                conference: "DDD Conf",
                date: new DateOnly(2022, 9, 1),
                slides: "https://slides.example.com",
                recording: "https://recording.example.com"));
        }

        List<Document> documents = [];
        if (includeDocument)
        {
            // The AI-context bridge entity — its data MUST NEVER surface in the
            // Career profile response (Career-Only Response Boundary).
            documents.Add(Document.Create(
                name: "Confidential-Resume.pdf",
                type: "pdf",
                path: "/private/embeddings/resume.pdf",
                embeddingStatus: DocumentEmbeddingStatus.Completed));
        }

        return new SeededGraph(profile, company, experience, project, technology, skill, documents);
    }

    /// <summary>
    /// Persists a built graph. Technologies and Skills are tracked explicitly
    /// because the join entities carry only their FK ids (see
    /// <see cref="SeededGraph"/>); Documents are added only when the graph
    /// includes them.
    /// </summary>
    internal static async Task PersistAsync(ProfileApiFixture fixture, SeededGraph graph)
    {
        await using CareerDbContext context = fixture.CreateContext();

        context.Technologies.Add(graph.Technology);
        context.Skills.Add(graph.Skill);
        context.PersonalProfiles.Add(graph.Profile);

        if (graph.Documents.Count > 0)
        {
            context.Documents.AddRange(graph.Documents);
        }

        await context.SaveChangesAsync();
    }

    /// <summary>Builds and persists a graph in one call.</summary>
    internal static async Task<SeededGraph> SeedAsync(
        ProfileApiFixture fixture,
        bool includeTalks = true,
        bool includeArticles = true,
        bool includeDocument = false,
        ResponsibilityOrdering ordering = ResponsibilityOrdering.Sequential)
    {
        SeededGraph graph = BuildGraph(includeTalks, includeArticles, includeDocument, ordering);
        await PersistAsync(fixture, graph);
        return graph;
    }

    private static void AddResponsibilities(Project project, ResponsibilityOrdering ordering)
    {
        // Insertion sequence differs from the ascending Order the API must return.
        int[] insertionOrders = ordering == ResponsibilityOrdering.OutOfOrder
            ? [2, 0, 1]
            : [0, 1, 2];

        foreach (int order in insertionOrders)
        {
            Responsibility.Create(
                project,
                description: $"Responsibility with order {order}.",
                order: order,
                category: "Engineering");
        }
    }
}
