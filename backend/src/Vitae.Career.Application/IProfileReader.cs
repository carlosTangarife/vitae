namespace Vitae.Career.Application;

/// <summary>
/// Query port for reading the single Career profile as a fully-composed
/// <see cref="ProfileResponse"/>. Implemented by the infrastructure layer
/// against the persistence gateway; the application layer depends only on this
/// abstraction, never on EF Core (Dependency Inversion — Clean Architecture
/// boundary).
/// </summary>
public interface IProfileReader
{
    /// <summary>
    /// Loads the single profile and projects it into a render-ready
    /// <see cref="ProfileResponse"/>, or returns <c>null</c> when no profile
    /// has been persisted (the endpoint maps that to a defined 404).
    /// </summary>
    Task<ProfileResponse?> GetProfileAsync(CancellationToken cancellationToken = default);
}
