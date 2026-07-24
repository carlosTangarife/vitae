namespace Vitae.Career.Domain;

/// <summary>
/// A written article or publication. See docs/domain-model.md ("Article"). A
/// standalone supporting record attached to <see cref="PersonalProfile"/> —
/// the profile MUST remain valid with zero articles (Requirement: Supporting
/// Profile Records Are Independently Optional).
/// </summary>
public sealed class Article
{
    public Guid Id { get; }
    public string Title { get; }
    public string? Summary { get; private set; }
    public string? Url { get; private set; }
    public DateOnly? PublishedDate { get; private set; }
    public string? Topics { get; private set; }

    private Article(
        Guid id,
        string title,
        string? summary,
        string? url,
        DateOnly? publishedDate,
        string? topics)
    {
        Id = id;
        Title = title;
        Summary = summary;
        Url = url;
        PublishedDate = publishedDate;
        Topics = topics;
    }

    public static Article Create(
        string title,
        string? summary = null,
        string? url = null,
        DateOnly? publishedDate = null,
        string? topics = null)
    {
        Guard.AgainstNullOrWhiteSpace(title, "Article.Title");

        return new Article(Guid.NewGuid(), title, summary, url, publishedDate, topics);
    }

    /// <summary>
    /// Updates the mutable fields in place. <see cref="Title"/> is the natural
    /// key (within its profile) and is never changed here. Additive support
    /// for idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(string? summary, string? url, DateOnly? publishedDate, string? topics)
    {
        Summary = summary;
        Url = url;
        PublishedDate = publishedDate;
        Topics = topics;
    }
}
