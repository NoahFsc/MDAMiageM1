using MDADomain.Entities;

namespace MDADomain.Dtos;

public class CreateDocumentDto
{
    public required DocumentType Type { get; init; }

    /// <summary>
    /// URL directe du document (utilisée uniquement sans IFileService, ex: JDD)
    /// </summary>
    public string? Url { get; init; }

    /// <summary>
    /// Statut initial du document (défaut : PENDING)
    /// </summary>
    public DocumentStatus? Status { get; init; }

    /// <summary>
    /// Raison du rejet (uniquement si Status = REJECTED)
    /// </summary>
    public string? RejectionReason { get; init; }

    /// <summary>
    /// Date d'upload (défaut : DateTime.UtcNow)
    /// </summary>
    public DateTime? UploadedAt { get; init; }
}
