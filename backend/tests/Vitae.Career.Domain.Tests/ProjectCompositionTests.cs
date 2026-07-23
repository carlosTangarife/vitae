namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Project Composition Chain —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// </summary>
public class ProjectCompositionTests
{
    private static Experience CreateExperience() =>
        Experience.Create(
            Company.Create("Acme Corp"),
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: true);

    [Fact]
    public void AddResponsibilityAndAchievement_ReferenceExactProject()
    {
        Experience experience = CreateExperience();
        Project project = Project.Create(experience, "Platform Rebuild", architecture: "Event-driven microservices");

        Responsibility responsibility = Responsibility.Create(project, "Owned the checkout service", order: 0);
        Achievement achievement = Achievement.Create(project, "Cut checkout latency by 40%");

        Assert.Same(project, responsibility.Project);
        Assert.Same(project, achievement.Project);
        Assert.Contains(responsibility, project.Responsibilities);
        Assert.Contains(achievement, project.Achievements);
    }

    [Fact]
    public void Create_ProjectWithoutExperience_IsRejected()
    {
        Assert.Throws<DomainValidationException>(() =>
            Project.Create(experience: null!, name: "Orphan Project"));
    }

    [Fact]
    public void Create_ResponsibilityWithoutProject_IsRejected()
    {
        Assert.Throws<DomainValidationException>(() =>
            Responsibility.Create(project: null!, description: "Orphan responsibility", order: 0));
    }

    [Fact]
    public void Create_AchievementWithoutProject_IsRejected()
    {
        Assert.Throws<DomainValidationException>(() =>
            Achievement.Create(project: null!, title: "Orphan achievement"));
    }

    [Fact]
    public void Create_Responsibility_PreservesDisplayOrder()
    {
        Experience experience = CreateExperience();
        Project project = Project.Create(experience, "Platform Rebuild");

        Responsibility first = Responsibility.Create(project, "First", order: 0);
        Responsibility second = Responsibility.Create(project, "Second", order: 1);

        Assert.Equal(0, first.Order);
        Assert.Equal(1, second.Order);
    }

    [Fact]
    public void Create_ResponsibilityWithNegativeOrder_IsRejected()
    {
        Experience experience = CreateExperience();
        Project project = Project.Create(experience, "Platform Rebuild");

        Assert.Throws<DomainValidationException>(() =>
            Responsibility.Create(project, "Invalid order", order: -1));
    }

    [Fact]
    public void Project_Architecture_IsExposedAsFreeText()
    {
        Experience experience = Experience.Create(
            Company.Create("Acme Corp"),
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: true,
            businessDomain: "Insurance underwriting");

        Project project = Project.Create(
            experience,
            "Platform Rebuild",
            architecture: "Event-driven microservices on Kubernetes");

        Assert.Equal("Event-driven microservices on Kubernetes", project.Architecture);
        Assert.Equal("Insurance underwriting", experience.BusinessDomain);
        Assert.IsType<string>(project.Architecture);
    }
}
