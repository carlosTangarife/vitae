namespace Vitae.Career.Domain;

/// <summary>
/// A conference talk or presentation. See docs/domain-model.md ("Talk"). A
/// standalone supporting record attached to <see cref="PersonalProfile"/> —
/// the profile MUST remain valid with zero talks (Requirement: Supporting
/// Profile Records Are Independently Optional).
/// </summary>
public sealed class Talk
{
    public Guid Id { get; }
    public string Title { get; }
    public string? Conference { get; private set; }
    public DateOnly? Date { get; private set; }
    public string? Slides { get; private set; }
    public string? Recording { get; private set; }

    private Talk(
        Guid id,
        string title,
        string? conference,
        DateOnly? date,
        string? slides,
        string? recording)
    {
        Id = id;
        Title = title;
        Conference = conference;
        Date = date;
        Slides = slides;
        Recording = recording;
    }

    public static Talk Create(
        string title,
        string? conference = null,
        DateOnly? date = null,
        string? slides = null,
        string? recording = null)
    {
        Guard.AgainstNullOrWhiteSpace(title, "Talk.Title");

        return new Talk(Guid.NewGuid(), title, conference, date, slides, recording);
    }

    /// <summary>
    /// Updates the mutable fields in place. <see cref="Title"/> is the natural
    /// key (within its profile) and is never changed here. Additive support
    /// for idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(string? conference, DateOnly? date, string? slides, string? recording)
    {
        Conference = conference;
        Date = date;
        Slides = slides;
        Recording = recording;
    }
}
