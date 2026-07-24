using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Achievement"/>. Requires exactly one <see cref="Project"/>
/// (shadow "ProjectId" FK, cascade delete — an Achievement has no life
/// independent of its Project).
/// </summary>
public sealed class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Title).IsRequired();
        builder.Property(a => a.Description);
        builder.Property(a => a.BusinessImpact);
        builder.Property(a => a.Metrics);

        builder.HasOne(a => a.Project)
            .WithMany(p => p.Achievements)
            .HasForeignKey("ProjectId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
