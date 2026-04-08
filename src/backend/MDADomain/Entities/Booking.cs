namespace MDADomain.Entities;

/// <summary>
/// Représente une réservation d'une annonce dans le système
/// </summary>
public class Booking
{
    /// <summary>
    /// Identifiant unique de la réservation
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// Emprunteur associé à la réservation
    /// </summary>
    public required User Borrower { get; set; }

    /// <summary>
    /// Identifiant de l'emprunteur associé à la réservation
    /// </summary>
    public long BorrowerId { get; set; }

    /// <summary>
    /// Annonce associée à la réservation
    /// </summary>
    public required Listing Listing { get; set; }

    /// <summary>
    /// Identifiant de l'annonce associée
    /// </summary>
    public long ListingId { get; set; }

    /// <summary>
    /// Date de création de la réservation
    /// </summary>
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date de début de la réservation
    /// </summary>
    public required DateTime StartDate { get; set; }

    /// <summary>
    /// Date de fin de la réservation
    /// </summary>
    public required DateTime EndDate { get; set; }

    /// <summary>
    /// Note attribuée à la réservation (évaluation)
    /// </summary>
    public int? Note {  get; set; }

    /// <summary>
    /// Date à laquelle l'avis a été donné
    /// </summary>
    public DateTime? ReviewDate { get; set; }

    /// <summary>
    /// Commentaire associé à l'avis de la réservation
    /// </summary>
    public string? Comment { get; set; }

    /// <summary>
    /// Statut de la réservation
    /// </summary>
    public BookingStatus Status { get; set; } = BookingStatus.PENDING;

    /// <summary>
    /// Motif de suppression de l'avis (renseigné par l'administrateur)
    /// </summary>
    public string? ReviewDeletionReason { get; set; }
}
