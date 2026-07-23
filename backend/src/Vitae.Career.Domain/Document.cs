namespace Vitae.Career.Domain;

/// <summary>
/// Plain status for a source <see cref="Document"/>'s embedding lifecycle.
/// This is a bridge field toward the (deferred) AI / Conversation context —
/// see docs/domain-model.md boundary rule #3 and design.md decision #5. The
/// Career domain only ever stores and exposes this status; it never
/// references an Embedding, Vector, KnowledgeNode, or Conversation type
/// (Requirement: Boundary Enforcement Against AI and Resume &amp; Matching
/// Contexts).
/// </summary>
public enum DocumentEmbeddingStatus
{
    Pending,
    Completed,
    Failed,
}

/// <summary>
/// A source document backing the profile (e.g. a resume PDF, a project
/// write-up). See docs/domain-model.md ("Document").
/// </summary>
public sealed class Document
{
    public Guid Id { get; }
    public string Name { get; }
    public string? Type { get; }
    public string? Path { get; }
    public DocumentEmbeddingStatus EmbeddingStatus { get; private set; }

    private Document(Guid id, string name, string? type, string? path, DocumentEmbeddingStatus embeddingStatus)
    {
        Id = id;
        Name = name;
        Type = type;
        Path = path;
        EmbeddingStatus = embeddingStatus;
    }

    public static Document Create(
        string name,
        string? type = null,
        string? path = null,
        DocumentEmbeddingStatus embeddingStatus = DocumentEmbeddingStatus.Pending)
    {
        Guard.AgainstNullOrWhiteSpace(name, "Document.Name");

        return new Document(Guid.NewGuid(), name, type, path, embeddingStatus);
    }

    public void MarkEmbeddingStatus(DocumentEmbeddingStatus status)
    {
        EmbeddingStatus = status;
    }
}
