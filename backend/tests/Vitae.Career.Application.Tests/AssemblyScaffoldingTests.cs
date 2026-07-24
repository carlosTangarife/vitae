using System.Reflection;

namespace Vitae.Career.Application.Tests;

/// <summary>
/// Batch-1 scaffolding sanity checks. Use-case/DTO-mapping/`Order`-sorting
/// behavior tests are added starting in Phase 2/4 of
/// openspec/changes/career-context-foundation/tasks.md.
/// </summary>
public class AssemblyScaffoldingTests
{
    [Fact]
    public void ApplicationAssembly_HasExpectedAssemblyName()
    {
        Assembly assembly = typeof(AssemblyMarker).Assembly;

        Assert.Equal("Vitae.Career.Application", assembly.GetName().Name);
    }

    [Fact]
    public void ApplicationAssembly_ReferencesDomainAssembly()
    {
        Assembly assembly = typeof(AssemblyMarker).Assembly;

        AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();

        // Proves the `dotnet add reference` wiring (design.md decision #1:
        // Domain <- Application) actually took effect, not just that both
        // projects compile independently.
        Assert.Contains(referencedAssemblies, a => a.Name == "Vitae.Career.Domain");
    }
}
