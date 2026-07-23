namespace Vitae.Career.Domain;

/// <summary>
/// Shared invariant guards for Career domain entities. Centralizes the
/// "fail fast on invalid state" pattern so each entity's constructor/factory
/// does not repeat the same null/whitespace/negative checks.
/// </summary>
internal static class Guard
{
    public static void AgainstNullOrWhiteSpace(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{fieldName} is required.");
        }
    }

    public static void AgainstNull<T>(T? value, string fieldName)
        where T : class
    {
        if (value is null)
        {
            throw new DomainValidationException($"{fieldName} is required.");
        }
    }

    public static void AgainstNegative(int value, string fieldName)
    {
        if (value < 0)
        {
            throw new DomainValidationException($"{fieldName} must not be negative.");
        }
    }
}
