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
    public string? Provider { get; }
    public DateOnly? IssueDate { get; }
    public DateOnly? ExpirationDate { get; }
    public string? CredentialUrl { get; }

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
}
