namespace Vitae.Career.Domain;

/// <summary>
/// An education record. See docs/domain-model.md ("Education"). A standalone
/// supporting record attached to <see cref="PersonalProfile"/> — the profile
/// MUST remain valid with zero education records (Requirement: Supporting
/// Profile Records Are Independently Optional).
/// </summary>
public sealed class Education
{
    public Guid Id { get; }
    public string Institution { get; }
    public string Degree { get; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public string? Description { get; private set; }

    private Education(
        Guid id,
        string institution,
        string degree,
        DateOnly? startDate,
        DateOnly? endDate,
        string? description)
    {
        Id = id;
        Institution = institution;
        Degree = degree;
        StartDate = startDate;
        EndDate = endDate;
        Description = description;
    }

    public static Education Create(
        string institution,
        string degree,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? description = null)
    {
        Guard.AgainstNullOrWhiteSpace(institution, "Education.Institution");
        Guard.AgainstNullOrWhiteSpace(degree, "Education.Degree");

        return new Education(Guid.NewGuid(), institution, degree, startDate, endDate, description);
    }

    /// <summary>
    /// Updates the mutable fields in place. The natural key
    /// (Institution + Degree, within its profile) is never changed here.
    /// Additive support for idempotent ingestion re-runs.
    /// </summary>
    public void UpdateDetails(DateOnly? startDate, DateOnly? endDate, string? description)
    {
        StartDate = startDate;
        EndDate = endDate;
        Description = description;
    }
}
