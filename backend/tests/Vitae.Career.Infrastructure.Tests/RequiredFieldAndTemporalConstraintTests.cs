using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Required-Field and Temporal Constraints —
/// both scenarios from career-persistence-schema/spec.md, enforced at the
/// storage layer independently of the domain's own constructor guards
/// (<c>Guard.AgainstNullOrWhiteSpace</c>, <c>Experience.Create</c>'s temporal
/// checks). Both tests bypass the domain via a raw-SQL insert so the
/// database constraint — not the C# guard clause — is what is exercised.
/// </summary>
public sealed class RequiredFieldAndTemporalConstraintTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task InsertPersonalProfile_MissingRequiredEmail_IsRejectedByNotNullConstraint()
    {
        await using CareerDbContext context = Fixture.CreateContext();

        PostgresException exception = await Assert.ThrowsAsync<PostgresException>(() =>
            context.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO "PersonalProfiles"
                    ("Id", "FirstName", "LastName", "Headline", "Summary", "Email", "CreatedAt")
                VALUES
                    ({Guid.NewGuid()}, 'No', 'Email', 'Headline', 'Summary', NULL, {DateTimeOffset.UtcNow})
                """));

        Assert.Equal("23502", exception.SqlState);
    }

    [Fact]
    public async Task InsertExperience_CurrentTrueWithNonNullEndDate_IsRejectedByCheckConstraint()
    {
        Company company = Company.Create("Temporal Co");
        PersonalProfile profile = PersonalProfile.Create("Temporal", "Test", "Engineer", "Summary.", "temporal@example.com");

        await using CareerDbContext context = Fixture.CreateContext();
        context.Companies.Add(company);
        context.PersonalProfiles.Add(profile);
        await context.SaveChangesAsync();

        PostgresException exception = await Assert.ThrowsAsync<PostgresException>(() =>
            context.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO "Experiences" ("Id", "CompanyId", "PersonalProfileId", "Title", "StartDate", "EndDate", "Current")
                VALUES ({Guid.NewGuid()}, {company.Id}, {profile.Id}, 'Contradictory Role', {new DateOnly(2020, 1, 1)}, {new DateOnly(2021, 1, 1)}, true)
                """));

        Assert.Equal("23514", exception.SqlState);
        Assert.Equal("CK_Experiences_TemporalInvariant", exception.ConstraintName);
    }
}
