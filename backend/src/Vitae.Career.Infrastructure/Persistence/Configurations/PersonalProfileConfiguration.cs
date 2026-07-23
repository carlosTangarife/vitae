using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PersonalProfile"/>, the Career aggregate root. Its five
/// supporting-record collections (Certifications/Educations/Languages/
/// Articles/Talks) and its Experiences collection are all unidirectional —
/// none of those dependent types hold a navigation back to the profile — so
/// each relationship is configured with a shadow "PersonalProfileId" FK from
/// this (principal) side via <c>WithOne()</c>.
/// </summary>
public sealed class PersonalProfileConfiguration : IEntityTypeConfiguration<PersonalProfile>
{
    private const string ShadowForeignKeyName = "PersonalProfileId";

    public void Configure(EntityTypeBuilder<PersonalProfile> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.FirstName).IsRequired();
        builder.Property(p => p.LastName).IsRequired();
        builder.Property(p => p.Headline).IsRequired();
        builder.Property(p => p.Summary).IsRequired();
        builder.Property(p => p.Email).IsRequired();
        builder.Property(p => p.Location);
        builder.Property(p => p.LinkedIn);
        builder.Property(p => p.GitHub);
        builder.Property(p => p.Website);
        builder.Property(p => p.YearsOfExperience);
        builder.Property(p => p.CurrentRole);
        builder.Property(p => p.ProfilePicture);
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.UpdatedAt);

        // Experience has no life independent of a profile — cascade delete.
        builder.HasMany(p => p.Experiences)
            .WithOne()
            .HasForeignKey(ShadowForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Certifications)
            .WithOne()
            .HasForeignKey(ShadowForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Educations)
            .WithOne()
            .HasForeignKey(ShadowForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Languages)
            .WithOne()
            .HasForeignKey(ShadowForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Articles)
            .WithOne()
            .HasForeignKey(ShadowForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Talks)
            .WithOne()
            .HasForeignKey(ShadowForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
