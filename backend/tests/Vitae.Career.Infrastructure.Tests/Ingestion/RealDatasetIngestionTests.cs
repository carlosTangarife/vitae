using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Ingestion;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Tests;

namespace Vitae.Career.Infrastructure.Tests.Ingestion;

/// <summary>
/// Reproducible end-to-end ingestion of the REAL canonical career dataset
/// (<c>backend/data/career-data.json</c>, linked into this test assembly's
/// output as <c>Data/career-data.json</c>). Unlike the synthetic fixtures in
/// <c>Ingestion/Fixtures/</c>, this is the author's actual normalized career
/// data. The test proves two things at once:
/// <list type="number">
/// <item>the real data satisfies every Career domain invariant — the run
/// completes with <see cref="IngestionResult.HasErrors"/> false and an empty
/// <see cref="IngestionResult.Errors"/> list; and</item>
/// <item>ingestion is complete and stays within the Career boundary — every
/// entity type's persisted row count equals the count parsed from the source
/// file (no data loss), the fixed cardinalities hold (7 experiences,
/// 7 companies, 2 languages), and zero <c>Document</c> rows are created.</item>
/// </list>
/// </summary>
public sealed class RealDatasetIngestionTests(PostgresContainerFixture fixture) : IngestionTestBase(fixture)
{
    private static string RealDatasetPath =>
        System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "career-data.json");

    [Fact]
    public async Task RealCareerDataset_IngestsWithZeroErrors_AndPersistsEverySourceRecord()
    {
        CanonicalDataset dataset = CanonicalDatasetReader.ReadFromFile(RealDatasetPath);

        // Counts derived from the parsed source (completeness — no data loss).
        int sourceCompanies = dataset.Companies.Count;
        int sourceTechnologies = dataset.Technologies.Count;
        int sourceSkills = dataset.Skills.Count;
        int sourceExperiences = dataset.Profile.Experiences.Count;
        int sourceProjects = dataset.Profile.Experiences.Sum(e => e.Projects.Count);
        int sourceResponsibilities = dataset.Profile.Experiences
            .SelectMany(e => e.Projects).Sum(p => p.Responsibilities.Count);
        int sourceAchievements = dataset.Profile.Experiences
            .SelectMany(e => e.Projects).Sum(p => p.Achievements.Count);
        int sourceProjectTechnologies = dataset.Profile.Experiences
            .SelectMany(e => e.Projects).Sum(p => p.Technologies.Count);
        int sourceExperienceSkills = dataset.Profile.Experiences.Sum(e => e.Skills.Count);
        int sourceCertifications = dataset.Profile.Certifications.Count;
        int sourceEducations = dataset.Profile.Educations.Count;
        int sourceLanguages = dataset.Profile.Languages.Count;
        int sourceArticles = dataset.Profile.Articles.Count;
        int sourceTalks = dataset.Profile.Talks.Count;

        // The real data must reflect the LOCKED authoring contract exactly, so
        // the source itself is asserted against fixed expected cardinalities
        // (a corrupted or partially-edited data file fails here, before ingest).
        Assert.Equal(7, sourceCompanies);
        Assert.Equal(64, sourceTechnologies);
        Assert.Equal(75, sourceSkills);
        Assert.Equal(7, sourceExperiences);
        Assert.Equal(12, sourceProjects);
        Assert.Equal(46, sourceResponsibilities);
        Assert.Equal(19, sourceAchievements);
        Assert.Equal(97, sourceProjectTechnologies);
        Assert.Equal(61, sourceExperienceSkills);
        Assert.Equal(5, sourceCertifications);
        Assert.Equal(2, sourceEducations);
        Assert.Equal(2, sourceLanguages);
        Assert.Equal(0, sourceArticles);
        Assert.Equal(0, sourceTalks);

        IngestionResult result = await IngestAsync(dataset);

        // (1) Every real record satisfies its domain invariants.
        Assert.False(result.HasErrors);
        Assert.Empty(result.Errors);

        // (2) Completeness — persisted counts equal the source counts.
        await using CareerDbContext context = Fixture.CreateContext();

        Assert.Equal(1, await context.PersonalProfiles.CountAsync());
        Assert.Equal(sourceCompanies, await context.Companies.CountAsync());
        Assert.Equal(sourceTechnologies, await context.Technologies.CountAsync());
        Assert.Equal(sourceSkills, await context.Skills.CountAsync());
        Assert.Equal(sourceExperiences, await context.Experiences.CountAsync());
        Assert.Equal(sourceProjects, await context.Projects.CountAsync());
        Assert.Equal(sourceResponsibilities, await context.Responsibilities.CountAsync());
        Assert.Equal(sourceAchievements, await context.Achievements.CountAsync());
        Assert.Equal(sourceProjectTechnologies, await context.ProjectTechnologies.CountAsync());
        Assert.Equal(sourceExperienceSkills, await context.ExperienceSkills.CountAsync());
        Assert.Equal(sourceCertifications, await context.Certifications.CountAsync());
        Assert.Equal(sourceEducations, await context.Educations.CountAsync());
        Assert.Equal(sourceLanguages, await context.Languages.CountAsync());
        Assert.Equal(sourceArticles, await context.Articles.CountAsync());
        Assert.Equal(sourceTalks, await context.Talks.CountAsync());

        // Fixed cardinalities called out explicitly by the ingestion contract.
        Assert.Equal(7, await context.Experiences.CountAsync());
        Assert.Equal(7, await context.Companies.CountAsync());
        Assert.Equal(2, await context.Languages.CountAsync());

        // (3) Career boundary — no AI-bridge Document rows created.
        Assert.Equal(0, await context.Documents.CountAsync());
    }
}
