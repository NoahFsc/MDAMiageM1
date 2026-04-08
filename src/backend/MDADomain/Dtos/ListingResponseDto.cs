namespace MDADomain.Dtos;

/// <summary>
/// DTO de réponse pour une annonce
/// </summary>
public class ListingResponseDto
{
    /// <summary>
    /// Identifiant de l'annonce
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Titre de l'annonce
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// Description de l'annonce
    /// </summary>
    public required string Details { get; init; }

    /// <summary>
    /// Propriétaire de l'annonce (informations publiques uniquement)
    /// </summary>
    public required UserPublicDto Owner { get; init; }

    /// <summary>
    /// Catégorie de l'annonce
    /// </summary>
    public required CategoryDto Category { get; init; }

    /// <summary>
    /// Date de création
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Statut de l'annonce
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Type de l'annonce
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// URLs des photos de l'annonce
    /// </summary>
    public List<PhotoDto> Photos { get; init; } = [];

    /// <summary>
    /// Points de dépôt préférés pour l'échange
    /// </summary>
    public required List<string> Depots { get; init; }

    /// <summary>
    /// Créneaux horaires préférés pour l'échange
    /// </summary>
    public required List<string> Timeslots { get; init; }
  
    /// Distance en kilomètres entre l'utilisateur connecté et le propriétaire de l'annonce.
    /// Null si les coordonnées de l'un des deux sont absentes.
    /// </summary>
    public double? DistanceKm { get; set; }
}


