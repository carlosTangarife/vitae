using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Company"/>. Every property here is a get-only auto-property
/// with no setter, so each one MUST be added explicitly via <c>Property(...)</c>
/// — EF Core does not map setter-less properties by convention (confirmed via
/// Microsoft Learn MCP: "Entity types with constructors" / "Read-only
/// properties"). Once explicitly added, EF's constructor-binding convention
/// matches them to <c>Company</c>'s private constructor by name.
/// </summary>
public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name).IsRequired();
        builder.Property(c => c.Industry);
        builder.Property(c => c.Country);
        builder.Property(c => c.Website);
        builder.Property(c => c.Logo);
        builder.Property(c => c.Description);
    }
}
