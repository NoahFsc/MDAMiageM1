using MDADomain.Entities;

namespace MDADomain.Dtos;

public class BookingResponseDto
{
    public long Id { get; init; }
    public long BorrowerId { get; init; }
    public long ListingId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public BookingStatus Status { get; init; }
    public int? Note { get; init; }
    public DateTime? ReviewDate { get; init; }
    public string? Comment { get; init; }
}
