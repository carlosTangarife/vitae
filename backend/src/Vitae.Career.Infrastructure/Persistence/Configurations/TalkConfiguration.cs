using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Talk"/> — see <see cref="CertificationConfiguration"/> remarks.</summary>
public sealed class TalkConfiguration : IEntityTypeConfiguration<Talk>
{
    public void Configure(EntityTypeBuilder<Talk> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.Title).IsRequired();
        builder.Property(t => t.Conference);
        builder.Property(t => t.Date);
        builder.Property(t => t.Slides);
        builder.Property(t => t.Recording);
    }
}
