namespace MDADomain.Entities;

/// <summary>
/// Représente une période d'indisponibilité d'une annonce dans le système
/// </summary>
public class Unavailability
{
    /// <summary>
    /// Identifiant unique de l'indisponibilité
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Date de début de l'indisponibilité
    /// </summary>
    public required DateTime StartDate { get; set; }

    /// <summary>
    /// Date de fin de l'indisponibilité
    /// </summary>
    public required DateTime EndDate { get; set; }

    /// <summary>
    /// Annonce associée à l'indisponibilité
    /// </summary>
    public required Listing Listing { get; set; }

    /// <summary>
    /// Identifiant de l'annonce associée
    /// </summary>
    public long ListingId { get; set; }
}

