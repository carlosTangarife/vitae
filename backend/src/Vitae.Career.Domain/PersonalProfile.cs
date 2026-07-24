namespace Vitae.Career.Domain;

/// <summary>
/// The root aggregate of the Career context — the person Vitae represents.
/// See docs/domain-model.md ("PersonalProfile").
/// </summary>
public sealed class PersonalProfile
{
    private readonly List<Experience> _experiences = [];
    private readonly List<Certification> _certifications = [];
    private readonly List<Education> _educations = [];
    private readonly List<Language> _languages = [];
    private readonly List<Article> _articles = [];
    private readonly List<Talk> _talks = [];

    public Guid Id { get; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Headline { get; private set; }
    public string Summary { get; private set; }
    public string Email { get; }
    public string? Location { get; private set; }
    public string? LinkedIn { get; private set; }
    public string? GitHub { get; private set; }
    public string? Website { get; private set; }
    public int? YearsOfExperience { get; private set; }
    public string? CurrentRole { get; private set; }
    public string? ProfilePicture { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public IReadOnlyList<Experience> Experiences => _experiences;
    public IReadOnlyList<Certification> Certifications => _certifications;
    public IReadOnlyList<Education> Educations => _educations;
    public IReadOnlyList<Language> Languages => _languages;
    public IReadOnlyList<Article> Articles => _articles;
    public IReadOnlyList<Talk> Talks => _talks;

    private PersonalProfile(
        Guid id,
        string firstName,
        string lastName,
        string headline,
        string summary,
        string email,
        string? location,
        string? linkedIn,
        string? gitHub,
        string? website,
        int? yearsOfExperience,
        string? currentRole,
        string? profilePicture,
        DateTimeOffset createdAt)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Headline = headline;
        Summary = summary;
        Email = email;
        Location = location;
        LinkedIn = linkedIn;
        GitHub = gitHub;
        Website = website;
        YearsOfExperience = yearsOfExperience;
        CurrentRole = currentRole;
        ProfilePicture = profilePicture;
        CreatedAt = createdAt;
    }

    public static PersonalProfile Create(
        string firstName,
        string lastName,
        string headline,
        string summary,
        string email,
        string? location = null,
        string? linkedIn = null,
        string? gitHub = null,
        string? website = null,
        int? yearsOfExperience = null,
        string? currentRole = null,
        string? profilePicture = null,
        DateTimeOffset? createdAt = null)
    {
        Guard.AgainstNullOrWhiteSpace(firstName, "PersonalProfile.FirstName");
        Guard.AgainstNullOrWhiteSpace(lastName, "PersonalProfile.LastName");
        Guard.AgainstNullOrWhiteSpace(headline, "PersonalProfile.Headline");
        Guard.AgainstNullOrWhiteSpace(summary, "PersonalProfile.Summary");
        Guard.AgainstNullOrWhiteSpace(email, "PersonalProfile.Email");

        return new PersonalProfile(
            Guid.NewGuid(),
            firstName,
            lastName,
            headline,
            summary,
            email,
            location,
            linkedIn,
            gitHub,
            website,
            yearsOfExperience,
            currentRole,
            profilePicture,
            createdAt ?? DateTimeOffset.UtcNow);
    }

    /// <summary>
    /// Updates the mutable profile fields in place, re-validating the required
    /// invariants exactly as <see cref="Create"/> does. <see cref="Email"/> is
    /// the natural key and is never changed here. Additive support for
    /// idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(
        string firstName,
        string lastName,
        string headline,
        string summary,
        string? location,
        string? linkedIn,
        string? gitHub,
        string? website,
        int? yearsOfExperience,
        string? currentRole,
        string? profilePicture)
    {
        Guard.AgainstNullOrWhiteSpace(firstName, "PersonalProfile.FirstName");
        Guard.AgainstNullOrWhiteSpace(lastName, "PersonalProfile.LastName");
        Guard.AgainstNullOrWhiteSpace(headline, "PersonalProfile.Headline");
        Guard.AgainstNullOrWhiteSpace(summary, "PersonalProfile.Summary");

        FirstName = firstName;
        LastName = lastName;
        Headline = headline;
        Summary = summary;
        Location = location;
        LinkedIn = linkedIn;
        GitHub = gitHub;
        Website = website;
        YearsOfExperience = yearsOfExperience;
        CurrentRole = currentRole;
        ProfilePicture = profilePicture;
    }

    public void AddExperience(Experience experience)
    {
        Guard.AgainstNull(experience, nameof(experience));
        _experiences.Add(experience);
    }

    public void AddCertification(Certification certification)
    {
        Guard.AgainstNull(certification, nameof(certification));
        _certifications.Add(certification);
    }

    public void AddEducation(Education education)
    {
        Guard.AgainstNull(education, nameof(education));
        _educations.Add(education);
    }

    public void AddLanguage(Language language)
    {
        Guard.AgainstNull(language, nameof(language));
        _languages.Add(language);
    }

    public void AddArticle(Article article)
    {
        Guard.AgainstNull(article, nameof(article));
        _articles.Add(article);
    }

    public void AddTalk(Talk talk)
    {
        Guard.AgainstNull(talk, nameof(talk));
        _talks.Add(talk);
    }

    public void Touch(DateTimeOffset? updatedAt = null)
    {
        UpdatedAt = updatedAt ?? DateTimeOffset.UtcNow;
    }
}
