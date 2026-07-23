namespace Vitae.Career.Domain;

/// <summary>
/// Thrown when an entity or value object invariant from
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// is violated at construction time. The Career domain fails fast on invalid
/// state rather than allowing an invalid entity to be constructed.
/// </summary>
public sealed class DomainValidationException(string message) : Exception(message);
