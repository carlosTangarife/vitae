using Microsoft.EntityFrameworkCore;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Empty-State Queryability — "Query against an empty database"
/// scenario from career-persistence-schema/spec.md: every table returns an
/// empty collection, never an error, when nothing has been ingested yet.
/// </summary>
public sealed class EmptyStateQueryabilityTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task EveryDbSet_OnEmptyDatabase_ReturnsEmptyCollectionNotError()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        Assert.Empty(await context.PersonalProfiles.ToListAsync());
        Assert.Empty(await context.Companies.ToListAsync());
        Assert.Empty(await context.Experiences.ToListAsync());
        Assert.Empty(await context.Projects.ToListAsync());
        Assert.Empty(await context.Responsibilities.ToListAsync());
        Assert.Empty(await context.Achievements.ToListAsync());
        Assert.Empty(await context.Technologies.ToListAsync());
        Assert.Empty(await context.Skills.ToListAsync());
        Assert.Empty(await context.ProjectTechnologies.ToListAsync());
        Assert.Empty(await context.ExperienceSkills.ToListAsync());
        Assert.Empty(await context.Certifications.ToListAsync());
        Assert.Empty(await context.Educations.ToListAsync());
        Assert.Empty(await context.Languages.ToListAsync());
        Assert.Empty(await context.Articles.ToListAsync());
        Assert.Empty(await context.Talks.ToListAsync());
        Assert.Empty(await context.Documents.ToListAsync());
    }

    [Fact]
    public async Task FullProfileGraphQuery_OnEmptyDatabase_ReturnsEmptyCollectionNotError()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        List<Domain.PersonalProfile> profiles = await context.PersonalProfiles
            .Include(p => p.Experiences).ThenInclude(e => e.Company)
            .Include(p => p.Experiences).ThenInclude(e => e.Projects).ThenInclude(pr => pr.Responsibilities)
            .Include(p => p.Certifications)
            .ToListAsync();

        Assert.Empty(profiles);
    }
}
