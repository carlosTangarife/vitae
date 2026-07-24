using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Vitae.Career.Application;
using Vitae.Career.Infrastructure.Configuration;
using Vitae.Career.Infrastructure.Persistence;
using Vitae.Career.Infrastructure.Profile;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Composition-root wiring for the Career infrastructure layer: the read-only
/// persistence gateway plus the query port/use case that back
/// <c>GET /api/profile</c>.
/// </summary>
public static class CareerInfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="CareerDbContext"/> and the profile read stack.
    /// </summary>
    /// <remarks>
    /// The connection string is consumed through the Options pattern
    /// (<see cref="IOptions{TOptions}"/> of <see cref="CareerDatabaseOptions"/>),
    /// bound from the <c>ConnectionStrings</c> section and validated by data
    /// annotations. Validation is LAZY — there is deliberately no
    /// <c>ValidateOnStart</c>: coupling startup to the database would break the
    /// liveness probe, which boots with no connection string. The value is read
    /// (and, if missing, fails fast with an actionable message) only when a
    /// <see cref="CareerDbContext"/> is first resolved. This layer NEVER applies
    /// migrations — that is the ingestion tool's sole responsibility.
    /// </remarks>
    public static IServiceCollection AddCareerInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CareerDatabaseOptions>()
            .Bind(configuration.GetSection("ConnectionStrings"))
            .ValidateDataAnnotations();

        services.AddDbContext<CareerDbContext>((serviceProvider, options) =>
        {
            string connectionString = serviceProvider
                .GetRequiredService<IOptions<CareerDatabaseOptions>>().Value.Career;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'Career' is not configured. Provide it via the " +
                    "ConnectionStrings__Career environment variable, user-secrets, or appsettings.Development.json.");
            }

            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IProfileReader, ProfileReader>();
        services.AddScoped<GetProfileQuery>();

        return services;
    }
}
