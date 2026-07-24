namespace Vitae.Career.Application;

/// <summary>
/// Non-functional anchor type for reflection-based checks (assembly
/// identity, reference-wiring) against this assembly. Query use cases,
/// repository ports, and response DTOs are added starting in Phase 2/4 of
/// openspec/changes/career-context-foundation/tasks.md.
/// </summary>
/// <remarks>
/// <see cref="DomainAnchor"/> forces a genuine assembly-level reference to
/// <c>Vitae.Career.Domain</c>. An unused project reference (present only in
/// the .csproj, never actually compiled against) is trimmed from the
/// assembly's emitted reference metadata by Roslyn — so without this anchor,
/// <c>AssemblyScaffoldingTests.ApplicationAssembly_ReferencesDomainAssembly</c>
/// would report no dependency on Domain even though the project reference
/// exists, which is exactly the false-negative this anchor prevents.
/// </remarks>
public sealed class AssemblyMarker
{
    internal static readonly Type DomainAnchor = typeof(Vitae.Career.Domain.AssemblyMarker);
}
