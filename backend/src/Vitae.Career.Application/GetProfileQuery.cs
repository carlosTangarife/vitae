namespace Vitae.Career.Application;

/// <summary>
/// Use case for reading the single Career profile. It is a thin application
/// entry point over <see cref="IProfileReader"/>: the seam where read policy
/// (caching, projection shaping, authorization) would live as the context
/// grows, keeping the API endpoint free of any such concern today.
/// </summary>
public sealed class GetProfileQuery(IProfileReader profileReader)
{
    private readonly IProfileReader _profileReader = profileReader;

    /// <summary>
    /// Executes the query, returning the composed <see cref="ProfileResponse"/>
    /// or <c>null</c> when no profile exists.
    /// </summary>
    public Task<ProfileResponse?> ExecuteAsync(CancellationToken cancellationToken = default) =>
        _profileReader.GetProfileAsync(cancellationToken);
}
