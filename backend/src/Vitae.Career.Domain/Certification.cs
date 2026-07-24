namespace Vitae.Career.Domain;

/// <summary>
/// A professional certification. See docs/domain-model.md ("Certification").
/// A standalone supporting record attached to <see cref="PersonalProfile"/> —
/// the profile MUST remain valid with zero certifications (Requirement:
/// Supporting Profile Records Are Independently Optional).
/// </summary>
public sealed class Certification
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Provider { get; private set; }
    public DateOnly? IssueDate { get; private set; }
    public DateOnly? ExpirationDate { get; private set; }
    public string? CredentialUrl { get; private set; }

    private Certification(
        Guid id,
        string name,
        string? provider,
        DateOnly? issueDate,
        DateOnly? expirationDate,
        string? credentialUrl)
    {
        Id = id;
        Name = name;
        Provider = provider;
        IssueDate = issueDate;
        ExpirationDate = expirationDate;
        CredentialUrl = credentialUrl;
    }

    public static Certification Create(
        string name,
        string? provider = null,
        DateOnly? issueDate = null,
        DateOnly? expirationDate = null,
        string? credentialUrl = null)
    {
        Guard.AgainstNullOrWhiteSpace(name, "Certification.Name");

        return new Certification(Guid.NewGuid(), name, provider, issueDate, expirationDate, credentialUrl);
    }

    /// <summary>
    /// Updates the mutable fields in place. <see cref="Name"/> is the natural
    /// key (within its profile) and is never changed here. Additive support
    /// for idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(
        string? provider, DateOnly? issueDate, DateOnly? expirationDate, string? credentialUrl)
    {
        Provider = provider;
        IssueDate = issueDate;
        ExpirationDate = expirationDate;
        CredentialUrl = credentialUrl;
    }
}
