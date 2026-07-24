namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Employment History Modeling —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// </summary>
public class ExperienceTests
{
    private static Company CreateCompany() => Company.Create("Acme Corp", industry: "Software");

    [Fact]
    public void Create_ReferencingExistingCompany_IsAccepted()
    {
        Company company = CreateCompany();

        Experience experience = Experience.Create(
            company,
            title: "Senior Engineer",
            startDate: new DateOnly(2020, 1, 1),
            current: true);

        Assert.Same(company, experience.Company);
        Assert.Equal("Senior Engineer", experience.Title);
    }

    [Fact]
    public void Create_ReferencingNoCompany_IsRejected()
    {
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() =>
            Experience.Create(
                company: null!,
                title: "Senior Engineer",
                startDate: new DateOnly(2020, 1, 1),
                current: true));

        Assert.Contains("Company", exception.Message, StringComparison.Ordinal);
    }
}
