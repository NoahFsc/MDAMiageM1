using MDADomain.Entities;

namespace MDADomain.Dtos;

public class CreateBookingDto
{
    public required long ConversationId { get; init; }
    public long? BorrowerId { get; init; }
    public DateTime? CreatedAt { get; init; }
    public required DateTime StartDate { get; init; }
    public required DateTime EndDate { get; init; }
    public BookingStatus? Status { get; init; }
}
