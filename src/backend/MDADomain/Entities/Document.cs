namespace MDADomain.Entities;

/// <summary>
/// Représente un document dans le système
/// </summary>
public class Document
{
    /// <summary>
    /// Identifiant unique du document
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// URL du document
    /// </summary>
    public required string Url { get; init; }

    /// <summary>
    /// Type de document
    /// </summary>
    public DocumentType Type { get; init; }

    /// <summary>
    /// Statut du document
    /// </summary>
    public DocumentStatus Status { get; set; } = DocumentStatus.PENDING;

    /// <summary>
    /// Raison du rejet (renseigné uniquement si Status = REJECTED)
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Date d'upload du document
    /// </summary>
    public DateTime UploadedAt { get; init; }

    /// <summary>
    /// Identifiant de l'utilisateur propriétaire du document
    /// </summary>
    public long UserId { get; init; }

    /// <summary>
    /// Utilisateur propriétaire du document
    /// </summary>
    public User? User { get; set; }
}
