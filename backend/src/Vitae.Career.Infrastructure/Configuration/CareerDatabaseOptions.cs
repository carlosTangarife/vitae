using System.ComponentModel.DataAnnotations;

namespace Vitae.Career.Infrastructure.Configuration;

/// <summary>
/// Strongly-typed connection settings for the Career database, bound from the
/// <c>ConnectionStrings</c> configuration section via the Options pattern
/// (docs/conventions.md §6). The value is supplied by configuration only — the
/// <c>ConnectionStrings__Career</c> environment variable in production (App
/// Runner), or user-secrets / the git-ignored appsettings.Development.json
/// locally — never hard-coded or committed.
/// </summary>
/// <remarks>
/// Validation is data-annotation based and evaluated LAZILY (there is no
/// <c>ValidateOnStart</c>): the value is only read when a
/// <c>CareerDbContext</c> is first resolved, so a host that never touches the
/// database (e.g. the liveness probe) boots without requiring a connection
/// string.
/// </remarks>
public sealed class CareerDatabaseOptions
{
    /// <summary>
    /// The Career PostgreSQL connection string (<c>ConnectionStrings:Career</c>).
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string Career { get; set; } = string.Empty;
}
