using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Project"/>. <see cref="Project.Experience"/> is a required
/// reference navigation with no scalar FK property, mapped as a shadow
/// "ExperienceId" FK. Project has no life independent of its Experience
/// (created exclusively via <c>Project.Create</c>, which calls
/// <c>experience.AddProject</c>) — cascade delete.
/// </summary>
public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name).IsRequired();
        builder.Property(p => p.Description);
        builder.Property(p => p.BusinessProblem);
        builder.Property(p => p.Solution);
        builder.Property(p => p.Architecture);
        builder.Property(p => p.BusinessImpact);
        builder.Property(p => p.StartDate);
        builder.Property(p => p.EndDate);
        builder.Property(p => p.Repository);
        builder.Property(p => p.Demo);
        builder.Property(p => p.Status);

        builder.HasOne(p => p.Experience)
            .WithMany(e => e.Projects)
            .HasForeignKey("ExperienceId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
