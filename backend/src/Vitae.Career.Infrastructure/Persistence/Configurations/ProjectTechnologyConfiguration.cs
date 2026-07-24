using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProjectTechnology"/>, the Project↔Technology join with
/// metadata. The composite primary key (ProjectId, TechnologyId) IS the
/// uniqueness constraint required by career-persistence-schema's
/// "Uniqueness and Identity Constraints" requirement — a second insert for
/// the same pair is rejected as a primary-key violation. This entity has
/// scalar FK properties already (no shadow properties needed) but no
/// navigation back to either side, so both relationships are configured via
/// the navigation-less <c>HasOne&lt;TRelated&gt;()</c> overload.
/// Project owns the association (cascade on Project delete); Technology is a
/// shared reference entity, so deleting a Technology still linked to a
/// Project is restricted.
/// </summary>
public sealed class ProjectTechnologyConfiguration : IEntityTypeConfiguration<ProjectTechnology>
{
    public void Configure(EntityTypeBuilder<ProjectTechnology> builder)
    {
        builder.HasKey(pt => new { pt.ProjectId, pt.TechnologyId });

        builder.Property(pt => pt.YearsUsed);
        builder.Property(pt => pt.Role);
        builder.Property(pt => pt.Level);
        builder.Property(pt => pt.Notes);

        builder.HasOne<Project>()
            .WithMany(p => p.Technologies)
            .HasForeignKey(pt => pt.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Technology>()
            .WithMany()
            .HasForeignKey(pt => pt.TechnologyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
