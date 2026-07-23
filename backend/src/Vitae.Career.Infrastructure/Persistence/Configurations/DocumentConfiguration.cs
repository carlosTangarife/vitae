using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Document"/>. <see cref="Document.EmbeddingStatus"/> is a
/// plain enum column (mapped to <c>integer</c> by the Npgsql provider's
/// default enum conversion) — no pgvector extension, vector column, or
/// AI-context table is introduced by this configuration (Requirement: No
/// AI-Context Schema Objects).
/// </summary>
public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.Name).IsRequired();
        builder.Property(d => d.Type);
        builder.Property(d => d.Path);
        builder.Property(d => d.EmbeddingStatus).IsRequired();
    }
}
