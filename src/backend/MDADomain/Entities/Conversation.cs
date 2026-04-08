namespace MDADomain.Entities;

/// <summary>
/// Représente une conversation entre un acheteur et un vendeur pour une annonce
/// </summary>
public class Conversation
{
    /// <summary>
    /// Identifiant unique de la conversation
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Annonce associée à la conversation
    /// </summary>
    public required Listing Listing { get; set; }

    /// <summary>
    /// Identifiant de l'annonce associée à la conversation
    /// </summary>
    public long ListingId { get; set; }

    /// <summary>
    /// Emprunteur participant à la conversation
    /// </summary>
    public required User Borrower { get; set; }

    /// <summary>
    /// Identifiant de l'emprunteur participant à la conversation
    /// </summary>
    public long BorrowerId { get; set; }

    /// <summary>
    /// Date de création de la conversation
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date de la dernière mise à jour de la conversation
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
