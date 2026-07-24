using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ExperienceSkill"/>, the Experience↔Skill join with
/// metadata — mirrors <see cref="ProjectTechnologyConfiguration"/>. The
/// composite primary key (ExperienceId, SkillId) enforces the "no duplicate
/// pair" uniqueness requirement. Experience owns the association (cascade);
/// Skill is a shared reference entity (restrict).
/// </summary>
public sealed class ExperienceSkillConfiguration : IEntityTypeConfiguration<ExperienceSkill>
{
    public void Configure(EntityTypeBuilder<ExperienceSkill> builder)
    {
        builder.HasKey(es => new { es.ExperienceId, es.SkillId });

        builder.Property(es => es.Level);
        builder.Property(es => es.Years);

        builder.HasOne<Experience>()
            .WithMany(e => e.Skills)
            .HasForeignKey(es => es.ExperienceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Skill>()
            .WithMany()
            .HasForeignKey(es => es.SkillId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
