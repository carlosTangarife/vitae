using System.Reflection;

namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Batch-1 scaffolding sanity checks. Domain model behavior tests (temporal
/// invariants, required fields, orphan/duplicate rejection) are added in
/// Phase 2 of openspec/changes/career-context-foundation/tasks.md.
/// </summary>
public class AssemblyScaffoldingTests
{
    [Fact]
    public void DomainAssembly_HasExpectedAssemblyName()
    {
        Assembly assembly = typeof(AssemblyMarker).Assembly;

        Assert.Equal("Vitae.Career.Domain", assembly.GetName().Name);
    }

    [Fact]
    public void DomainAssembly_DeclaresNoOutwardProjectReferences()
    {
        Assembly assembly = typeof(AssemblyMarker).Assembly;

        AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();

        // "Zero outward deps" (design.md decision #1): the only references
        // allowed on this assembly are the BCL/runtime itself, never another
        // Vitae project.
        Assert.DoesNotContain(referencedAssemblies, a => a.Name is not null && a.Name.StartsWith("Vitae.", StringComparison.Ordinal));
    }
}
