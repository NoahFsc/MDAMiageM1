namespace MDADomain.Dtos;

public class AdminReviewDto
{
    public long BookingId { get; init; }
    public int Note { get; init; }
    public string? Comment { get; init; }
    public DateTime? ReviewDate { get; init; }

    // Auteur concerné (propriétaire de l'annonce)
    public long OwnerId { get; init; }
    public required string OwnerFirstName { get; init; }
    public required string OwnerLastName { get; init; }

    // Auteur de l'avis (emprunteur)
    public long BorrowerId { get; init; }
    public required string BorrowerFirstName { get; init; }
    public required string BorrowerLastName { get; init; }
}
