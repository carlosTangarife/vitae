using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Certification"/>. A standalone supporting record attached
/// to <see cref="PersonalProfile"/> via a shadow FK (configured from the
/// principal side in <see cref="PersonalProfileConfiguration"/>) — see
/// <see cref="CompanyConfiguration"/> remarks for the read-only-property rule.
/// </summary>
public sealed class CertificationConfiguration : IEntityTypeConfiguration<Certification>
{
    public void Configure(EntityTypeBuilder<Certification> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name).IsRequired();
        builder.Property(c => c.Provider);
        builder.Property(c => c.IssueDate);
        builder.Property(c => c.ExpirationDate);
        builder.Property(c => c.CredentialUrl);
    }
}
