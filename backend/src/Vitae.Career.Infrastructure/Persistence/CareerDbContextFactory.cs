using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Vitae.Career.Infrastructure.Persistence;

/// <summary>
/// Design-time factory so `dotnet ef migrations add` / `dotnet ef database
/// update` can construct <see cref="CareerDbContext"/> without a running
/// application host. The connection string here is only used to pick the
/// Npgsql provider and generate SQL for migrations — it never needs to
/// successfully connect for `migrations add`. Override with
/// <c>VITAE_CAREER_DB_CONNECTION</c> for `database update` against a real
/// instance (e.g. local Docker Postgres).
/// </summary>
public sealed class CareerDbContextFactory : IDesignTimeDbContextFactory<CareerDbContext>
{
    public CareerDbContext CreateDbContext(string[] args)
    {
        string connectionString = Environment.GetEnvironmentVariable("VITAE_CAREER_DB_CONNECTION")
            ?? "Host=localhost;Database=vitae_career_design;Username=postgres;Password=postgres";

        DbContextOptionsBuilder<CareerDbContext> optionsBuilder = new();
        optionsBuilder.UseNpgsql(connectionString);

        return new CareerDbContext(optionsBuilder.Options);
    }
}
