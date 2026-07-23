namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Personal Profile Root Identity —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// </summary>
public class PersonalProfileTests
{
    [Fact]
    public void Create_WithAllRequiredAndOptionalFields_IsAccepted()
    {
        PersonalProfile profile = PersonalProfile.Create(
            firstName: "Carlos",
            lastName: "Tangarife",
            headline: "Senior Software Engineer",
            summary: "Builds resilient, well-tested systems.",
            email: "carlos@example.com",
            location: "Bogotá, Colombia",
            linkedIn: "https://linkedin.com/in/carlostangarife",
            gitHub: "https://github.com/carlostangarife",
            website: "https://carlostangarife.com",
            yearsOfExperience: 10,
            currentRole: "Staff Engineer",
            profilePicture: "profile.jpg");

        Assert.Equal("Carlos", profile.FirstName);
        Assert.Equal("Tangarife", profile.LastName);
        Assert.Equal("carlos@example.com", profile.Email);
        Assert.Equal(10, profile.YearsOfExperience);
        Assert.Equal("https://linkedin.com/in/carlostangarife", profile.LinkedIn);
    }

    [Fact]
    public void Create_MissingEmail_IsRejected()
    {
        DomainValidationException exception = Assert.Throws<DomainValidationException>(() =>
            PersonalProfile.Create(
                firstName: "Carlos",
                lastName: "Tangarife",
                headline: "Senior Software Engineer",
                summary: "Builds resilient, well-tested systems.",
                email: string.Empty));

        Assert.Contains("Email", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_MissingHeadline_IsRejected(string headline)
    {
        Assert.Throws<DomainValidationException>(() =>
            PersonalProfile.Create(
                firstName: "Carlos",
                lastName: "Tangarife",
                headline: headline,
                summary: "Builds resilient, well-tested systems.",
                email: "carlos@example.com"));
    }
}
