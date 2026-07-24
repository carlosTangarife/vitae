namespace Vitae.Career.Domain;

/// <summary>
/// Non-functional anchor type for reflection-based checks (assembly identity,
/// architecture tests) against this assembly. The Career domain model itself
/// (entities, value objects, invariants) is added in Phase 2 of
/// openspec/changes/career-context-foundation/tasks.md.
/// </summary>
/// <remarks>
/// This project MUST declare zero outward project or package references — see
/// the boundary rule enforced by <c>Vitae.Architecture.Tests</c>.
/// </remarks>
public sealed class AssemblyMarker;
