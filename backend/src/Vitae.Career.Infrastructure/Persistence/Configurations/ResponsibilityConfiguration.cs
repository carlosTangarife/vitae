using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Responsibility"/>. Requires exactly one <see cref="Project"/>
/// (shadow "ProjectId" FK, cascade delete — a Responsibility has no life
/// independent of its Project).
/// </summary>
public sealed class ResponsibilityConfiguration : IEntityTypeConfiguration<Responsibility>
{
    public void Configure(EntityTypeBuilder<Responsibility> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Description).IsRequired();
        builder.Property(r => r.Category);
        builder.Property(r => r.Order).IsRequired();

        builder.HasOne(r => r.Project)
            .WithMany(p => p.Responsibilities)
            .HasForeignKey("ProjectId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
