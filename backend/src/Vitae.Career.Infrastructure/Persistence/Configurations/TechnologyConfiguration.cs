using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Technology"/> — see <see cref="CompanyConfiguration"/> remarks.</summary>
public sealed class TechnologyConfiguration : IEntityTypeConfiguration<Technology>
{
    public void Configure(EntityTypeBuilder<Technology> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.Name).IsRequired();
        builder.Property(t => t.Category);
        builder.Property(t => t.OfficialWebsite);
        builder.Property(t => t.Description);
    }
}
