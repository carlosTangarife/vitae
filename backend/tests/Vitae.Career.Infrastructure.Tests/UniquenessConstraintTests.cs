using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Uniqueness and Identity Constraints — "Duplicate join row
/// rejected at the database level" scenario from
/// career-persistence-schema/spec.md, for both join tables
/// (<see cref="ProjectTechnology"/>, <see cref="ExperienceSkill"/>). The
/// domain layer already refuses to build a duplicate in-memory
/// (<c>Project.AddTechnology</c> / <c>Experience.AddSkill</c>), so these
/// tests bypass the domain guard with a direct raw-SQL insert to prove the
/// database's composite-key uniqueness constraint independently enforces it.
/// </summary>
public sealed class UniquenessConstraintTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task DuplicateProjectTechnologyPair_SecondInsert_IsRejectedByUniqueConstraint()
    {
        Company company = Company.Create("Acme");
        PersonalProfile profile = PersonalProfile.Create("Dup", "Tech", "Engineer", "Summary.", "dup.tech@example.com");
        Experience experience = Experience.Create(company, "Engineer", new DateOnly(2020, 1, 1), current: true);
        profile.AddExperience(experience);
        Project project = Project.Create(experience, "Project X");
        Technology technology = Technology.Create("Go");
        project.AddTechnology(technology, yearsUsed: 2);

        await using CareerDbContext writeContext = Fixture.CreateContext();
        writeContext.PersonalProfiles.Add(profile);
        writeContext.Technologies.Add(technology);
        await writeContext.SaveChangesAsync();

        PostgresException exception = await Assert.ThrowsAsync<PostgresException>(() =>
            writeContext.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO "ProjectTechnologies" ("ProjectId", "TechnologyId", "YearsUsed", "Role", "Level", "Notes")
                VALUES ({project.Id}, {technology.Id}, 3, NULL, NULL, NULL)
                """));

        Assert.Equal("23505", exception.SqlState);
    }

    [Fact]
    public async Task DuplicateExperienceSkillPair_SecondInsert_IsRejectedByUniqueConstraint()
    {
        Company company = Company.Create("Acme");
        PersonalProfile profile = PersonalProfile.Create("Dup", "Skill", "Engineer", "Summary.", "dup.skill@example.com");
        Experience experience = Experience.Create(company, "Engineer", new DateOnly(2020, 1, 1), current: true);
        profile.AddExperience(experience);
        Skill skill = Skill.Create("Testing");
        experience.AddSkill(skill, level: "Expert");

        await using CareerDbContext writeContext = Fixture.CreateContext();
        writeContext.PersonalProfiles.Add(profile);
        writeContext.Skills.Add(skill);
        await writeContext.SaveChangesAsync();

        PostgresException exception = await Assert.ThrowsAsync<PostgresException>(() =>
            writeContext.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO "ExperienceSkills" ("ExperienceId", "SkillId", "Level", "Years")
                VALUES ({experience.Id}, {skill.Id}, 'Beginner', NULL)
                """));

        Assert.Equal("23505", exception.SqlState);
    }
}
