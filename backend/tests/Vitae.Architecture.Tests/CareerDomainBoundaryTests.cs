using System.Reflection;
using NetArchTest.Rules;

namespace Vitae.Architecture.Tests;

/// <summary>
/// Enforces the Career/AI-infrastructure boundary rule from
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// ("Boundary Enforcement Against AI and Resume &amp; Matching Contexts") and
/// design.md decision #5: <c>Vitae.Career.Domain</c> must never depend on
/// Embedding/Vector/KnowledgeNode/Conversation/Resume &amp; Matching
/// concepts, or on pgvector, no matter how the domain model grows in later
/// phases.
/// </summary>
/// <remarks>
/// No AI/Resume projects exist in the solution yet, so both checks below
/// currently pass against an (almost) empty Domain assembly — that is the
/// intended GREEN baseline (design.md decision #5). Each check was proven to
/// actually fail (RED) during development by staging a real violation and
/// running `dotnet test` before this file reached its current form:
///
/// 1. <see cref="Pgvector_And_Npgsql_Namespace_Check"/>: NetArchTest's
///    dependency matching is root-anchored per-namespace-segment (verified
///    against the installed NetArchTest.Rules 1.3.2 by staging both a
///    nested-namespace false case and a root-namespace true case) — so it
///    only reliably catches dependencies whose namespace ROOT is the
///    forbidden fragment. That is exactly true for the two real packages
///    named here (<c>Pgvector</c>, <c>Npgsql</c>), which is why they are
///    checked this way.
/// 2. <see cref="Forbidden_Concept_Type_Names_Check"/>: the AI-context
///    concepts named in the spec (Embedding/Vector/KnowledgeNode/
///    Conversation) do not have a fixed future namespace yet (no AI project
///    exists in this solution), so a namespace-root check cannot reliably
///    catch them. A type-NAME check does: it catches the realistic
///    violation shape of someone defining e.g. `Vitae.Career.Domain.
///    Embedding` directly inside this project, regardless of namespace.
///
/// "Resume &amp; Matching" as a whole bounded context has neither a fixed
/// namespace nor a fixed type-name vocabulary yet (deferred per
/// docs/vision.md); the structural backstop for it today is Domain's "zero
/// outward project references" invariant (see
/// Vitae.Career.Domain.Tests.AssemblyScaffoldingTests.
/// DomainAssembly_DeclaresNoOutwardProjectReferences), which fails the
/// moment Domain references ANY other project, regardless of its name.
/// </remarks>
public class CareerDomainBoundaryTests
{
    private static readonly string[] ForbiddenNamespaceRoots = ["Pgvector", "Npgsql"];

    private static readonly string[] ForbiddenConceptTypeNamePrefixes =
        ["Embedding", "Vector", "KnowledgeNode", "Conversation"];

    private static Assembly CareerDomainAssembly => typeof(Vitae.Career.Domain.AssemblyMarker).Assembly;

    [Fact]
    public void Pgvector_And_Npgsql_Namespace_Check()
    {
        TestResult result = Types.InAssembly(CareerDomainAssembly)
            .Should()
            .NotHaveDependencyOnAny(ForbiddenNamespaceRoots)
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Career.Domain must not depend on pgvector/Npgsql. Offending types: " +
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Forbidden_Concept_Type_Names_Check()
    {
        List<string> violatingTypeNames = [];

        foreach (string prefix in ForbiddenConceptTypeNamePrefixes)
        {
            IEnumerable<Type> matches = Types.InAssembly(CareerDomainAssembly)
                .That()
                .HaveNameStartingWith(prefix)
                .GetTypes();

            violatingTypeNames.AddRange(matches.Select(t => t.FullName ?? t.Name));
        }

        Assert.True(
            violatingTypeNames.Count == 0,
            $"Career.Domain must not declare Embedding/Vector/KnowledgeNode/Conversation types. " +
            $"Found: {string.Join(", ", violatingTypeNames)}");
    }
}
