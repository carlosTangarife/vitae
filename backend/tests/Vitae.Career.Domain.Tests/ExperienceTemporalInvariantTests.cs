namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Experience Temporal Invariants —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// </summary>
public class ExperienceTemporalInvariantTests
{
    private static Company CreateCompany() => Company.Create("Acme Corp");

    [Fact]
    public void Create_CurrentWithEndDate_IsRejected()
    {
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() =>
            Experience.Create(
                CreateCompany(),
                title: "Senior Engineer",
                startDate: new DateOnly(2020, 1, 1),
                current: true,
                endDate: new DateOnly(2021, 1, 1)));

        Assert.Contains("EndDate", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Create_CurrentWithoutEndDate_IsAccepted()
    {
        Experience experience = Experience.Create(
            CreateCompany(),
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: true);

        Assert.Null(experience.EndDate);
    }

    [Fact]
    public void Create_NotCurrentWithoutEndDate_IsRejected()
    {
        Assert.Throws<DomainValidationException>(() =>
            Experience.Create(
                CreateCompany(),
                title: "Senior Engineer",
                startDate: new DateOnly(2020, 1, 1),
                current: false));
    }

    [Fact]
    public void Create_NotCurrentWithEndDate_IsAccepted()
    {
        Experience experience = Experience.Create(
            CreateCompany(),
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: false,
            endDate: new DateOnly(2022, 6, 30));

        Assert.Equal(new DateOnly(2022, 6, 30), experience.EndDate);
    }

    [Fact]
    public void Create_EndDateBeforeStartDate_IsRejected()
    {
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() =>
            Experience.Create(
                CreateCompany(),
                title: "Senior Engineer",
                startDate: new DateOnly(2022, 1, 1),
                current: false,
                endDate: new DateOnly(2021, 1, 1)));

        Assert.Contains("StartDate", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Create_StartDateEqualsEndDate_IsAccepted()
    {
        DateOnly sameDay = new(2022, 1, 1);

        Experience experience = Experience.Create(
            CreateCompany(),
            title: "Contractor",
            startDate: sameDay,
            current: false,
            endDate: sameDay);

        Assert.Equal(sameDay, experience.StartDate);
        Assert.Equal(sameDay, experience.EndDate);
    }
}
