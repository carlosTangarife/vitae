namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Supporting Profile Records Are Independently Optional —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// </summary>
public class SupportingProfileRecordsTests
{
    private static PersonalProfile CreateProfile() =>
        PersonalProfile.Create(
            firstName: "Carlos",
            lastName: "Tangarife",
            headline: "Senior Software Engineer",
            summary: "Builds resilient, well-tested systems.",
            email: "carlos@example.com");

    [Fact]
    public void Profile_WithZeroTalks_IsStillValid()
    {
        PersonalProfile profile = CreateProfile();

        Assert.Empty(profile.Talks);
    }

    [Fact]
    public void Profile_WithZeroCertificationsEducationLanguagesAndArticles_IsStillValid()
    {
        PersonalProfile profile = CreateProfile();

        Assert.Empty(profile.Certifications);
        Assert.Empty(profile.Educations);
        Assert.Empty(profile.Languages);
        Assert.Empty(profile.Articles);
    }

    [Fact]
    public void Profile_WithMultipleCertifications_RetainsAllRecords()
    {
        PersonalProfile profile = CreateProfile();

        profile.AddCertification(Certification.Create("AWS Solutions Architect", provider: "Amazon"));
        profile.AddCertification(Certification.Create("Certified Kubernetes Administrator", provider: "CNCF"));
        profile.AddCertification(Certification.Create("Azure Fundamentals", provider: "Microsoft"));

        Assert.Equal(3, profile.Certifications.Count);
        Assert.Contains(profile.Certifications, c => c.Name == "AWS Solutions Architect");
        Assert.Contains(profile.Certifications, c => c.Name == "Certified Kubernetes Administrator");
        Assert.Contains(profile.Certifications, c => c.Name == "Azure Fundamentals");
    }

    [Fact]
    public void Profile_WithEducationLanguageArticleAndTalk_AttachesEachRecord()
    {
        PersonalProfile profile = CreateProfile();

        profile.AddEducation(Education.Create("Universidad Nacional", "B.Sc. Computer Science"));
        profile.AddLanguage(Language.Create("English", level: "Fluent"));
        profile.AddArticle(Article.Create("Testing Strategies for Distributed Systems"));
        profile.AddTalk(Talk.Create("Domain-Driven Design in Practice", conference: "NDC"));

        Assert.Single(profile.Educations);
        Assert.Single(profile.Languages);
        Assert.Single(profile.Articles);
        Assert.Single(profile.Talks);
    }
}
