namespace MDADomain.Entities;

/// <summary>
/// Statut d'un document
/// </summary>
public enum DocumentStatus
{
    /// <summary>
    /// Document en attente de validation
    /// </summary>
    PENDING,

    /// <summary>
    /// Document validé
    /// </summary>
    APPROVED,

    /// <summary>
    /// Document rejeté
    /// </summary>
    REJECTED
}
