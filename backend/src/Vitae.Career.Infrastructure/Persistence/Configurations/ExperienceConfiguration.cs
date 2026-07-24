using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Experience"/>. <see cref="Experience.Company"/> is a
/// required reference navigation with no scalar FK property in the domain
/// model, so it is mapped as a shadow "CompanyId" FK. <c>Company</c> is a
/// shared/referenced entity (not owned by any single Experience — the same
/// company can back multiple roles), so its delete behavior is
/// <see cref="DeleteBehavior.Restrict"/>: deleting a Company that still has
/// Experience rows referencing it is rejected rather than silently
/// cascading or orphaning (Requirement: Referential Integrity).
///
/// The Experience temporal invariant (Current ⇒ EndDate null; !Current ⇒
/// EndDate required and StartDate ≤ EndDate) is enforced a second time here,
/// at the storage layer, via a CHECK constraint — independent of the domain
/// constructor guard in <c>Experience.Create</c> (Requirement: Required-Field
/// and Temporal Constraints).
/// </summary>
public sealed class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Title).IsRequired();
        builder.Property(e => e.EmploymentType);
        builder.Property(e => e.StartDate).IsRequired();
        builder.Property(e => e.EndDate);
        builder.Property(e => e.Current).IsRequired();
        builder.Property(e => e.Summary);
        builder.Property(e => e.BusinessDomain);
        builder.Property(e => e.ArchitectureOverview);
        builder.Property(e => e.TeamSize);
        builder.Property(e => e.Methodology);
        builder.Property(e => e.AchievementsSummary);

        builder.HasOne(e => e.Company)
            .WithMany()
            .HasForeignKey("CompanyId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Experiences_TemporalInvariant",
            """("Current" = TRUE AND "EndDate" IS NULL) OR ("Current" = FALSE AND "EndDate" IS NOT NULL AND "StartDate" <= "EndDate")"""));
    }
}
