namespace MDADomain.Entities;

/// <summary>
/// Statut d'une annonce
/// </summary>
public enum ListingStatus
{
    /// <summary>
    /// Annonce active et visible
    /// </summary>
    ACTIVE,

    /// <summary>
    /// Annonce bloquée
    /// </summary>
    BLOCKED,

    /// <summary>
    /// Annonce en attente de validation
    /// </summary>
    PENDING
}

