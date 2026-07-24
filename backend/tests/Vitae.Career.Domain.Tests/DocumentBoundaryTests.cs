namespace Vitae.Career.Domain.Tests;

/// <summary>
/// Requirement: Boundary Enforcement Against AI and Resume &amp; Matching
/// Contexts —
/// openspec/changes/career-context-foundation/specs/career-domain-model/spec.md
/// The "Boundary violation detected" scenario is an assembly-wide structural
/// check already enforced by
/// Vitae.Architecture.Tests.CareerDomainBoundaryTests (task 1.3, re-run in
/// this batch against the real domain types added here). This class covers
/// the entity-level half: <c>EmbeddingStatus</c> is a plain status field with
/// no dependency on any AI-context type.
/// </summary>
public class DocumentBoundaryTests
{
    [Fact]
    public void Create_WithEmbeddingStatus_DoesNotRequireAnAiContextType()
    {
        Document document = Document.Create(
            "resume.pdf",
            type: "pdf",
            path: "/documents/resume.pdf",
            embeddingStatus: DocumentEmbeddingStatus.Pending);

        Assert.Equal(DocumentEmbeddingStatus.Pending, document.EmbeddingStatus);
        Assert.IsType<DocumentEmbeddingStatus>(document.EmbeddingStatus);
    }

    [Fact]
    public void MarkEmbeddingStatus_TransitionsToCompleted()
    {
        Document document = Document.Create("resume.pdf");

        document.MarkEmbeddingStatus(DocumentEmbeddingStatus.Completed);

        Assert.Equal(DocumentEmbeddingStatus.Completed, document.EmbeddingStatus);
    }

    [Fact]
    public void Create_MissingName_IsRejected()
    {
        Assert.Throws<DomainValidationException>(() => Document.Create(string.Empty));
    }
}
