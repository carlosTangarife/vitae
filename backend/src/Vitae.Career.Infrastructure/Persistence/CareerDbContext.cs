using Microsoft.EntityFrameworkCore;
using Vitae.Career.Domain;

namespace Vitae.Career.Infrastructure.Persistence;

/// <summary>
/// EF Core persistence gateway for the Career bounded context. See
/// openspec/changes/career-context-foundation/specs/career-persistence-schema/spec.md
/// and design.md decision #5 (boundary enforcement): this context maps ONLY
/// Career entities — no pgvector, no Embedding/Conversation/KnowledgeNode/
/// Resume &amp; Matching table is ever registered here.
/// </summary>
public sealed class CareerDbContext(DbContextOptions<CareerDbContext> options) : DbContext(options)
{
    public DbSet<PersonalProfile> PersonalProfiles => Set<PersonalProfile>();

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Experience> Experiences => Set<Experience>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Responsibility> Responsibilities => Set<Responsibility>();

    public DbSet<Achievement> Achievements => Set<Achievement>();

    public DbSet<Technology> Technologies => Set<Technology>();

    public DbSet<Skill> Skills => Set<Skill>();

    public DbSet<ProjectTechnology> ProjectTechnologies => Set<ProjectTechnology>();

    public DbSet<ExperienceSkill> ExperienceSkills => Set<ExperienceSkill>();

    public DbSet<Certification> Certifications => Set<Certification>();

    public DbSet<Education> Educations => Set<Education>();

    public DbSet<Language> Languages => Set<Language>();

    public DbSet<Article> Articles => Set<Article>();

    public DbSet<Talk> Talks => Set<Talk>();

    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyMarker).Assembly);
    }
}
