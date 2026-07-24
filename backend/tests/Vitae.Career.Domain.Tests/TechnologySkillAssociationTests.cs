namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Technology and Skill Associations With Metadata —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// </summary>
public class TechnologySkillAssociationTests
{
    private static Project CreateProject()
    {
        Experience experience = Experience.Create(
            Company.Create("Acme Corp"),
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: true);

        return Project.Create(experience, "Platform Rebuild");
    }

    private static Experience CreateExperience() =>
        Experience.Create(
            Company.Create("Acme Corp"),
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: true);

    [Fact]
    public void AddTechnology_DistinctTechnology_IsAccepted()
    {
        Project project = CreateProject();
        Technology dotnet = Technology.Create(".NET", category: "Framework");
        Technology postgres = Technology.Create("PostgreSQL", category: "Database");

        project.AddTechnology(dotnet, yearsUsed: 5, role: "Primary backend language");
        project.AddTechnology(postgres, yearsUsed: 3, role: "Primary datastore");

        Assert.Equal(2, project.Technologies.Count);
        Assert.Contains(project.Technologies, link => link.TechnologyId == dotnet.Id);
        Assert.Contains(project.Technologies, link => link.TechnologyId == postgres.Id);
    }

    [Fact]
    public void AddTechnology_DuplicatePair_IsRejected()
    {
        Project project = CreateProject();
        Technology dotnet = Technology.Create(".NET");

        project.AddTechnology(dotnet, yearsUsed: 5);

        DomainValidationException exception = Assert.Throws<DomainValidationException>(() =>
            project.AddTechnology(dotnet, yearsUsed: 6));

        Assert.Single(project.Technologies);
        Assert.Contains(dotnet.Id.ToString(), exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AddSkill_DistinctSkill_IsAccepted()
    {
        Experience experience = CreateExperience();
        Skill leadership = Skill.Create("Technical Leadership");
        Skill architecture = Skill.Create("System Architecture");

        experience.AddSkill(leadership, level: "Expert", years: 6);
        experience.AddSkill(architecture, level: "Advanced", years: 4);

        Assert.Equal(2, experience.Skills.Count);
    }

    [Fact]
    public void AddSkill_DuplicatePair_IsRejected()
    {
        Experience experience = CreateExperience();
        Skill leadership = Skill.Create("Technical Leadership");

        experience.AddSkill(leadership, level: "Expert", years: 6);

        Assert.Throws<DomainValidationException>(() =>
            experience.AddSkill(leadership, level: "Expert", years: 7));

        Assert.Single(experience.Skills);
    }
}
