using System.Net;
using System.Net.Http.Json;
using Vitae.Career.Application;

namespace Vitae.Api.Integration.Tests.Profile;

/// <summary>
/// Spec Requirement: Complete Data Exposure — the API MUST expose every
/// category of persisted Career data through the read endpoint, including the
/// empty-collection-for-unpopulated-category behaviour of the "partially
/// populated data set" scenario.
///
/// RED: deserialization targets the typed <see cref="ProfileResponse"/> DTO
/// (namespace Vitae.Career.Application), which does not exist yet — so this
/// file fails to compile (CS0246), which is the intended RED signal for
/// task 4.1. GREEN (task 4.2) adds the DTO + the GET /api/profile endpoint.
/// </summary>
public sealed class CompleteDataExposureTests(ProfileApiFixture fixture) : ProfileApiTestBase(fixture)
{
    [Fact]
    public async Task GetProfile_WithFullyPopulatedData_ReturnsEveryCategoryWithItsData()
    {
        SeededGraph seeded = await ProfileSeeder.SeedAsync(Fixture);

        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        ProfileResponse? profile = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(profile);

        // Root profile scalars.
        Assert.Equal(seeded.Profile.FirstName, profile.FirstName);
        Assert.Equal(seeded.Profile.LastName, profile.LastName);
        Assert.Equal(seeded.Profile.Headline, profile.Headline);
        Assert.Equal(seeded.Profile.Summary, profile.Summary);
        Assert.Equal(seeded.Profile.Email, profile.Email);
        Assert.Equal(seeded.Profile.Location, profile.Location);
        Assert.Equal(seeded.Profile.LinkedIn, profile.LinkedIn);
        Assert.Equal(seeded.Profile.GitHub, profile.GitHub);
        Assert.Equal(seeded.Profile.Website, profile.Website);
        Assert.Equal(seeded.Profile.YearsOfExperience, profile.YearsOfExperience);
        Assert.Equal(seeded.Profile.CurrentRole, profile.CurrentRole);
        Assert.Equal(seeded.Profile.ProfilePicture, profile.ProfilePicture);

        // Experience -> Company.
        var experience = Assert.Single(profile.Experiences);
        Assert.Equal(seeded.Experience.Title, experience.Title);
        Assert.Equal(seeded.Experience.EmploymentType, experience.EmploymentType);
        Assert.Equal(seeded.Experience.StartDate, experience.StartDate);
        Assert.Equal(seeded.Experience.EndDate, experience.EndDate);
        Assert.Equal(seeded.Experience.Current, experience.Current);
        Assert.Equal(seeded.Experience.BusinessDomain, experience.BusinessDomain);
        Assert.Equal(seeded.Company.Name, experience.Company.Name);
        Assert.Equal(seeded.Company.Industry, experience.Company.Industry);
        Assert.Equal(seeded.Company.Country, experience.Company.Country);

        // Experience -> Project -> responsibilities / achievements / technologies.
        var project = Assert.Single(experience.Projects);
        Assert.Equal(seeded.Project.Name, project.Name);
        Assert.Equal(seeded.Project.BusinessProblem, project.BusinessProblem);
        Assert.NotEmpty(project.Responsibilities);
        Assert.NotEmpty(project.Achievements);

        var achievement = Assert.Single(project.Achievements);
        Assert.Equal("Reduced latency", achievement.Title);

        var technology = Assert.Single(project.Technologies);
        // Name is resolved via an in-memory join (the join entity carries only TechnologyId).
        Assert.Equal(seeded.Technology.Name, technology.Name);
        Assert.Equal(seeded.Technology.Category, technology.Category);
        Assert.Equal("Primary language", technology.Role);

        // Experience -> skills (name resolved via an in-memory join on SkillId).
        var skill = Assert.Single(experience.Skills);
        Assert.Equal(seeded.Skill.Name, skill.Name);
        Assert.Equal("Expert", skill.Level);
        Assert.Equal(6, skill.Years);

        // Standalone supporting categories.
        var certification = Assert.Single(profile.Certifications);
        Assert.Equal("AWS Certified Solutions Architect", certification.Name);

        var education = Assert.Single(profile.Educations);
        Assert.Equal("State University", education.Institution);
        Assert.Equal("B.Sc. Computer Science", education.Degree);

        var language = Assert.Single(profile.Languages);
        Assert.Equal("English", language.Name);
        Assert.Equal("Native", language.Level);

        var article = Assert.Single(profile.Articles);
        Assert.Equal("Scaling Rating Engines", article.Title);

        var talk = Assert.Single(profile.Talks);
        Assert.Equal("DDD in Practice", talk.Title);
    }

    [Fact]
    public async Task GetProfile_WithAnOptionalCategoryEmpty_ReturnsPopulatedCategoriesAndAnEmptyCollection()
    {
        // Articles left empty; every other category is populated.
        await ProfileSeeder.SeedAsync(Fixture, includeArticles: false);

        HttpClient client = Fixture.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        ProfileResponse? profile = await response.Content.ReadFromJsonAsync<ProfileResponse>();
        Assert.NotNull(profile);

        // The unpopulated category is present and empty (not null, not omitted).
        Assert.NotNull(profile.Articles);
        Assert.Empty(profile.Articles);

        // Populated categories still come back with their data.
        Assert.NotEmpty(profile.Experiences);
        Assert.NotEmpty(profile.Certifications);
        Assert.NotEmpty(profile.Languages);
        Assert.NotEmpty(profile.Talks);
    }
}
