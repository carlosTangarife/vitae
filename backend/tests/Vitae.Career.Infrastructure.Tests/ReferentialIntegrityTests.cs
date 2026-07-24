using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vitae.Career.Domain;
using Vitae.Career.Infrastructure.Persistence;

namespace Vitae.Career.Infrastructure.Tests;

/// <summary>
/// Requirement: Referential Integrity — both scenarios from
/// career-persistence-schema/spec.md: an insert referencing a missing parent
/// is rejected, and deleting a referenced parent is constrained rather than
/// silently orphaning children.
/// </summary>
public sealed class ReferentialIntegrityTests(PostgresContainerFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task InsertExperience_ReferencingMissingCompany_IsRejected()
    {
        PersonalProfile profile = PersonalProfile.Create("Missing", "Parent", "Engineer", "Summary.", "missing@example.com");

        await using CareerDbContext context = Fixture.CreateContext();
        context.PersonalProfiles.Add(profile);
        await context.SaveChangesAsync();

        Guid nonExistentCompanyId = Guid.NewGuid();

        // Current = true / EndDate = NULL satisfies the temporal CHECK
        // constraint so the insert fails for exactly one reason — the
        // missing CompanyId — isolating the FK violation this test targets.
        PostgresException exception = await Assert.ThrowsAsync<PostgresException>(() =>
            context.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO "Experiences" ("Id", "CompanyId", "PersonalProfileId", "Title", "StartDate", "EndDate", "Current")
                VALUES ({Guid.NewGuid()}, {nonExistentCompanyId}, {profile.Id}, 'Ghost Role', {new DateOnly(2020, 1, 1)}, NULL, true)
                """));

        Assert.Equal("23503", exception.SqlState);
    }

    [Fact]
    public async Task DeleteCompany_StillReferencedByExperience_IsRejectedNotSilentlyOrphaned()
    {
        Company company = Company.Create("Referenced Co");
        PersonalProfile profile = PersonalProfile.Create("Referenced", "Parent", "Engineer", "Summary.", "referenced@example.com");
        Experience experience = Experience.Create(company, "Engineer", new DateOnly(2020, 1, 1), current: true);
        profile.AddExperience(experience);

        await using CareerDbContext writeContext = Fixture.CreateContext();
        writeContext.PersonalProfiles.Add(profile);
        await writeContext.SaveChangesAsync();

        await using CareerDbContext deleteContext = Fixture.CreateContext();
        Company trackedCompany = await deleteContext.Companies.SingleAsync(c => c.Id == company.Id);
        deleteContext.Companies.Remove(trackedCompany);

        DbUpdateException exception = await Assert.ThrowsAsync<DbUpdateException>(() => deleteContext.SaveChangesAsync());

        PostgresException postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal("23503", postgresException.SqlState);

        await using CareerDbContext verifyContext = Fixture.CreateContext();
        Assert.True(await verifyContext.Companies.AnyAsync(c => c.Id == company.Id));
        Assert.True(await verifyContext.Experiences.AnyAsync(e => e.Id == experience.Id));
    }
}
