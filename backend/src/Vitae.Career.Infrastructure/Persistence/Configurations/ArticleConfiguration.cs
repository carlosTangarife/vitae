using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Article"/> — see <see cref="CertificationConfiguration"/> remarks.</summary>
public sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Title).IsRequired();
        builder.Property(a => a.Summary);
        builder.Property(a => a.Url);
        builder.Property(a => a.PublishedDate);
        builder.Property(a => a.Topics);
    }
}
