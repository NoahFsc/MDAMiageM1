namespace MDADomain.Entities;

/// <summary>
/// Représente une annonce dans le système.
/// </summary>
public class Listing
{
    /// <summary>
    /// Identifiant unique de l'annonce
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
    /// Propriétaire de l'annonce
    /// </summary>
    public required User Owner { get; init; }

    /// <summary>
    /// Identifiant du propriétaire
    /// </summary>
    public long OwnerId { get; init; }

    /// <summary>
    /// Catégorie de l'annonce
    /// </summary>
    public required Category Category { get; init; }

    /// <summary>
    /// Identifiant de la catégorie
    /// </summary>
    public long CategoryId { get; init; }

    /// <summary>
    /// Date de création de l'annonce
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Statut de l'annonce
    /// </summary>
    public ListingStatus Status { get; init; } = ListingStatus.PENDING;

    /// <summary>
    /// Type de l'annonce
    /// </summary>
    public required ListingType Type { get; init; }

    /// <summary>
    /// Photos associées à l'annonce
    /// </summary>
    public ICollection<Photo>? Photos { get; init; }

    /// <summary>
    /// Points de dépôt préférés pour l'échange
    /// </summary>
    public required ICollection<DepotType> Depots { get; init; }

    /// <summary>
    /// Créneaux horaires préférés pour l'échange
    /// </summary>
    public required ICollection<TimeslotType> Timeslots { get; init; }
}
