using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Skill"/> — see <see cref="CompanyConfiguration"/> remarks.</summary>
public sealed class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Name).IsRequired();
        builder.Property(s => s.Category);
        builder.Property(s => s.Description);
    }
}
